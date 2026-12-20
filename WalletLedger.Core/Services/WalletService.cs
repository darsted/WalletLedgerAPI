using WalletLedger.Core.Entities;
using WalletLedger.Core.Exceptions;
using WalletLedger.Core.Interfaces;

namespace WalletLedger.Core.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    public WalletService(
        IWalletRepository walletRepository,
        IUserRepository userRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _userRepository = userRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    // Создаю новый кошелeк для существующего пользователя
    public async Task<Wallet> CreateAsync(
        Guid userId,
        string currency,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(
            userId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Пользователь не найден");
        }
        currency = currency.Trim().ToUpperInvariant();

        if (currency.Length != 3 ||
            !currency.All(char.IsLetter))
        {
            throw new ValidationException("Код валюты должен содержать три буквы");
        }
        var wallet = new Wallet
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Balance = 0m,
            Currency = currency
        };
        await _walletRepository.AddAsync(wallet, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return wallet;
    }

    // Получаю кошелeк только при совпадении его владельца
    public async Task<Wallet?> GetByIdAsync(
        Guid walletId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByIdAsync(
            walletId, cancellationToken);
        if (wallet is null)
        {
            return null;
        }
        if (wallet.UserId != userId)
        {
            throw new UnauthorizedException("Нет доступа к этому кошельку");
        }
        return wallet;
    }
    public async Task<IReadOnlyList<Wallet>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(
            userId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Пользователь не найден");
        }
        return await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    // Разрешаю менять валюту только у пустого кошелька без истории
    public async Task UpdateCurrencyAsync(
        Guid walletId,
        Guid userId,
        string currency,
        CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByIdAsync(walletId, cancellationToken);
        if (wallet is null)
        {
            throw new NotFoundException("Кошелёк не найден");
        }
        if (wallet.UserId != userId)
        {
            throw new UnauthorizedException("Нет доступа к этому кошельку");
        }
        currency = currency.Trim().ToUpperInvariant();
        if (currency.Length != 3 ||
            !currency.All(char.IsLetter))
        {
            throw new ValidationException("Код валюты должен содержать три буквы");
        }
        var history = await _transactionRepository.GetByWalletIdAsync(
            walletId, cancellationToken);
        if (wallet.Balance != 0m || history.Count > 0)
        {
            throw new ValidationException("Нельзя изменить валюту кошелька с балансом или историей операций");
        }
        wallet.Currency = currency;
        _walletRepository.Update(wallet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Удаляю только пустой кошелeк без финансовой истории
    public async Task DeleteAsync(
        Guid walletId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByIdAsync(
            walletId, cancellationToken);
        if (wallet is null)
        {
            throw new NotFoundException("Кошелёк не найден");
        }
        if (wallet.UserId != userId)
        {
            throw new UnauthorizedException("Нет доступа к этому кошельку");
        }
        var history = await _transactionRepository.GetByWalletIdAsync(walletId, cancellationToken);
        if (wallet.Balance != 0m || history.Count > 0)
        {
            throw new ValidationException("Нельзя удалить кошелёк с балансом или историей операций");
        }
        _walletRepository.Delete(wallet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}