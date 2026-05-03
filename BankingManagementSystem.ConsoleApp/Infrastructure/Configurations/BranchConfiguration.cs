using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingManagementSystem.ConsoleApp.Data.Configurations
{
    public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches", b =>
            {
                b.HasCheckConstraint(
                    "CK_Branches_Code_NotEmpty",
                    "LEN([Code]) > 0");

                b.HasCheckConstraint(
                    "CK_Branches_PhoneNumber_NotEmpty",
                    "LEN([PhoneNumber]) > 0");
            });

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Name)
                   .HasColumnName("BranchName")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(b => b.Code)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .IsRequired();

            builder.HasIndex(b => b.Code)
                   .IsUnique()
                   .HasDatabaseName("UX_Branches_Code");

            builder.Property(b => b.Address)
                   .HasMaxLength(250)
                   .IsRequired();

            builder.Property(b => b.PhoneNumber)
                   .HasMaxLength(20)
                   .IsUnicode(false)
                   .IsRequired();

            builder.Property(b => b.ManagerId)
                   .IsRequired();

            builder.HasOne(b => b.Manager)
                   .WithOne(m => m.Branch)
                   .HasForeignKey<Branch>(b => b.ManagerId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.Accounts)
                   .WithOne(a => a.Branch)
                   .HasForeignKey(a => a.BranchId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
