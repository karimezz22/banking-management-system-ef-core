using BankingManagementSystem.ConsoleApp.Domain.Entities;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingManagementSystem.ConsoleApp.Data.Configurations
{
    public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.AccountNumber)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .IsRequired();

            builder.HasIndex(a => a.AccountNumber)
                   .IsUnique()
                   .HasDatabaseName("UX_Accounts_AccountNumber");

            builder.Property(a => a.CurrentBalance)
                   .HasPrecision(18, 2)
                   .IsRequired()
                   .HasDefaultValue(0m);

            builder.Property(a => a.OpeningDate)
                   .ValueGeneratedOnAdd()
                   .IsRequired()
                   .HasDefaultValueSql("CAST(GETDATE() AS date)");

            builder.Property(a => a.Type)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            builder.Property(a => a.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired()
                   .HasDefaultValue(AccountStatus.Active);

            builder.Property(a => a.BranchId)
                   .IsRequired();

            builder.HasOne(a => a.Branch)
                   .WithMany(b => b.Accounts)
                   .HasForeignKey(a => a.BranchId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(a => a.CustomerAccounts)
                   .WithOne(ca => ca.Account)
                   .HasForeignKey(ca => ca.AccountId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(a => a.Transactions)
                   .WithOne(t => t.Account)
                   .HasForeignKey(t => t.AccountId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
