using WalletLedger.Core.Entities;
using WalletLedger.Core.Exceptions;
using WalletLedger.Core.Interfaces;

namespace WalletLedger.Core.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    public AuthService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
    }

    // Регистрирую пользователя после проверки уникальности данных
    public async Task<Guid> RegisterAsync(
        string username,
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationException("Все поля регистрации обязательны");
        }
        if (password.Length < 8)
        {
            throw new ValidationException("Пароль должен содержать минимум 8 символов");
        }
        var existingEmail = await _userRepository.GetByEmailAsync(
            email, cancellationToken);
        if (existingEmail is not null)
        {
            throw new ConflictException("Пользователь с таким email уже существует");
        }
        var existingUsername = await _userRepository.GetByUsernameAsync(
            username, cancellationToken);
        if (existingUsername is not null)
        {
            throw new ConflictException("Это имя пользователя уже занято");
        }
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
    // Проверяю пароль и выдаю JWT после успешной авторизации
    public async Task<string> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(
            email, cancellationToken);
        if (user is null ||
            !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            throw new AuthenticationException("Неверный email или пароль");
        }
        return _jwtTokenService.GenerateToken(user.Id, user.Email);
    }
}