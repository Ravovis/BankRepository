using BankingRepository.Domain.Entities;
using BankingRepository.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingRepository.Infrastructure.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedOnAdd();

        builder.Property(a => a.AccountNumber)
            .HasConversion(
                accountNumber => accountNumber.Value,
                value => new AccountNumber(value)
            )
            .HasColumnName("AccountNumber")
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(a => a.AccountNumber)
            .IsUnique()
            .HasDatabaseName("IX_Account_AccountNumber");

        builder.Property(a => a.HolderName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Balance)
            .HasConversion(
                money => money.Amount,
                amount => new Money(amount, "USD")
            )
            .HasColumnName("Balance")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .IsRequired();

        builder.Property(a => a.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasMany(a => a.Transactions)
            .WithOne(t => t.Account)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Accounts");
    }
}