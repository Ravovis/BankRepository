using BankingRepository.Domain.Entities;
using BankingRepository.Domain.Interfaces;
using BankingRepository.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankingRepository.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly BankingDbContext _context;

    public TransactionRepository(BankingDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetByIdAsync(int id)
    {
        return await _context.Transactions
            .Include(t => t.Account)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId)
    {
        return await _context.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        var result = await _context.Transactions.AddAsync(transaction);
        return result.Entity;
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return await _context.Transactions
            .Include(t => t.Account)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }
}