using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingManagementSystem.ConsoleApp.Data.Configurations
{
    public sealed class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.ToTable("CustomerAccounts");

            builder.HasKey(ca => ca.Id);

            builder.Property(ca => ca.CustomerId)
                   .IsRequired();

            builder.Property(ca => ca.AccountId)
                   .IsRequired();

            builder.HasIndex(ca => new { ca.CustomerId, ca.AccountId })
                   .IsUnique()
                   .HasDatabaseName("UX_CustomerAccounts_CustomerId_AccountId");

            builder.HasIndex(ca => ca.AccountId)
                   .IsUnique()
                   .HasFilter("[OwnershipType] = 'PrimaryHolder' AND [Status] <> 'Closed'")
                   .HasDatabaseName("UX_CustomerAccounts_OnePrimaryHolderPerAccount");

            builder.Property(ca => ca.OwnershipType)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            builder.Property(ca => ca.OwnershipStartDate)
                   .IsRequired()
                   .HasDefaultValueSql("CAST(GETDATE() AS date)");

            builder.Property(ca => ca.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            builder.HasOne(ca => ca.Customer)
                   .WithMany(c => c.CustomerAccounts)
                   .HasForeignKey(ca => ca.CustomerId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(ca => ca.Account)
                   .WithMany(a => a.CustomerAccounts)
                   .HasForeignKey(ca => ca.AccountId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
