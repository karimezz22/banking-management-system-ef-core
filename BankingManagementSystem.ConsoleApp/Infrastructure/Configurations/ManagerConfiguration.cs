using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingManagementSystem.ConsoleApp.Data.Configurations
{
    public sealed class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(m => m.Email)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .IsRequired();

            builder.HasIndex(m => m.Email)
                   .IsUnique()
                   .HasDatabaseName("UX_Managers_Email");

            builder.Property(m => m.PhoneNumber)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .IsRequired();

            builder.Property(m => m.HiringDate)
                   .IsRequired();

            builder.HasOne(m => m.Branch)
                   .WithOne(b => b.Manager)
                   .HasForeignKey<Branch>(b => b.ManagerId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
