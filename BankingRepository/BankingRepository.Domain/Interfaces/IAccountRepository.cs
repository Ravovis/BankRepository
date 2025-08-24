using BankingRepository.Domain.Entities;

namespace BankingRepository.Domain.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(int id);
    Task<Account?> GetByAccountNumberAsync(string accountNumber);
    Task<Account?> GetByAccountNumberForUpdateAsync(string accountNumber);
    Task<IEnumerable<Account>> GetAllAsync();
    Task<Account> CreateAsync(Account account);
    Task UpdateAsync(Account account);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(string accountNumber);
}