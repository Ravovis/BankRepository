using BankingRepository.Domain.Entities;
using BankingRepository.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingRepository.Infrastructure.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        builder.Property(t => t.AccountId)
            .IsRequired();

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(t => t.Amount)
            .HasConversion(
                money => money.Amount,
                amount => new Money(amount, "USD")
            )
            .HasColumnName("Amount")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.Property(t => t.Reference)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(t => t.Reference)
            .IsUnique()
            .HasDatabaseName("IX_Transaction_Reference");

        builder.HasIndex(t => new { t.AccountId, t.CreatedAt })
            .HasDatabaseName("IX_Transaction_AccountId_CreatedAt");

        builder.ToTable("Transactions");
    }
}