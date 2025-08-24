using BankingRepository.Domain.Entities;
using BankingRepository.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BankingRepository.Infrastructure.Data;

public class BankingDbContext : DbContext
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionConfiguration());

        //SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {

    }
}