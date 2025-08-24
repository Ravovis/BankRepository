using BankingRepository.Domain.Entities;

namespace BankingRepository.Domain.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(int id);
    Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId);
    Task<Transaction> CreateAsync(Transaction transaction);
    Task<IEnumerable<Transaction>> GetAllAsync();
}