using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingManagementSystem.ConsoleApp.Data.Configurations
{
    public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.FullName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(c => c.Email)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .IsRequired();

            builder.HasIndex(c => c.Email)
                   .IsUnique()
                   .HasDatabaseName("UX_Customers_Email");

            builder.Property(c => c.PhoneNumber)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .IsRequired();

            builder.Property(c => c.Address)
                   .HasMaxLength(250)
                   .IsRequired();

            builder.Property(c => c.NationalId)
                   .HasMaxLength(14)
                   .IsUnicode(false)
                   .IsFixedLength()
                   .IsRequired();

            builder.HasIndex(c => c.NationalId)
                   .IsUnique()
                   .HasDatabaseName("UX_Customers_NationalId");

            builder.Property(c => c.DateOfBirth)
                   .IsRequired();

            builder.Property(c => c.Type)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            builder.HasMany(c => c.CustomerAccounts)
                   .WithOne(ca => ca.Customer)
                   .HasForeignKey(ca => ca.CustomerId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
