using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Domain.ValueObjects;
using BankingRepository.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankingRepository.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly BankingDbContext _context;

    public AccountRepository(BankingDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(int id)
    {
        return await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Account?> GetByAccountNumberAsync(string accountNumber)
    {
        return await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.AccountNumber == new AccountNumber(accountNumber));
    }

    public async Task<Account?> GetByAccountNumberForUpdateAsync(string accountNumber)
    {
        var accountNumberValue = new AccountNumber(accountNumber).Value;
        var accounts = await _context.Accounts
            .FromSqlRaw("SELECT * FROM Accounts WITH (UPDLOCK, ROWLOCK) WHERE AccountNumber = {0}", accountNumberValue)
            .Include(a => a.Transactions)
            .ToListAsync();
        
        return accounts.FirstOrDefault();
    }

    public async Task<IEnumerable<Account>> GetAllAsync()
    {
        return await _context.Accounts
            .Include(a => a.Transactions)
            .Where(a => a.IsActive)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Account> CreateAsync(Account account)
    {
        var result = await _context.Accounts.AddAsync(account);
        return result.Entity;
    }

    public async Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account != null)
        {
            account.Deactivate();
            _context.Accounts.Update(account);
        }
    }

    public async Task<bool> ExistsAsync(string accountNumber)
    {
        return await _context.Accounts
            .AnyAsync(a => a.AccountNumber == new AccountNumber(accountNumber));
    }
}