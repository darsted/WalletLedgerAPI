using WalletLedger.Core.Entities;
using WalletLedger.Core.Exceptions;
using WalletLedger.Core.Interfaces;

namespace WalletLedger.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }
    // Получаю профиль пользователя по его ID
    public async Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByIdAsync(id, cancellationToken);
    }

    // Обновляю основные данные пользователя
    public async Task UpdateAsync(
        Guid id,
        string username,
        string email,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Пользователь не найден");
        }

        var existingUsername = await _userRepository.GetByUsernameAsync(
            username, cancellationToken);
        if (existingUsername is not null && existingUsername.Id != id)
        {
            throw new ConflictException("Это имя пользователя уже занято");
        }

        var existingEmail = await _userRepository.GetByEmailAsync(
            email, cancellationToken);
        if (existingEmail is not null && existingEmail.Id != id)
        {
            throw new ConflictException("Этот email уже используется");
        }
        user.Username = username;
        user.Email = email;
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Удаляю пользователя только при отсутствии кошельков
    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(
            id, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Пользователь не найден");
        }
        if (user.Wallets.Count > 0)
        {
            throw new ValidationException("Нельзя удалить пользователя, у которого есть кошельки");
        }
        _userRepository.Delete(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}