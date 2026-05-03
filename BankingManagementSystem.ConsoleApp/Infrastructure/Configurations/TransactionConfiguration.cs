using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingManagementSystem.ConsoleApp.Data.Configurations
{
    public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions", t =>
            {
                t.HasCheckConstraint(
                    "CK_Transactions_Amount_Positive",
                    "[Amount] > 0");
            });

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TransactionNumber)
                   .HasMaxLength(50)
                   .IsUnicode(false)
                   .IsRequired();

            builder.HasIndex(t => t.TransactionNumber)
                   .IsUnique()
                   .HasDatabaseName("UX_Transactions_TransactionNumber");

            builder.Property(t => t.TransactionDate)
                   .ValueGeneratedOnAdd()
                   .IsRequired()
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.Amount)
                   .HasPrecision(18, 2)
                   .IsRequired();

            builder.Property(t => t.Type)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            builder.Property(t => t.Description)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.HasIndex(t => new { t.AccountId, t.TransactionDate });

            builder.Property(t => t.AccountId)
                   .IsRequired();

            builder.HasOne(t => t.Account)
                   .WithMany(a => a.Transactions)
                   .HasForeignKey(t => t.AccountId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
