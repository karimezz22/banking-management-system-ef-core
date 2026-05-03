using BankingManagementSystem.ConsoleApp.Domain.Enums;

namespace BankingManagementSystem.ConsoleApp.Domain.Entities
{
    public class CustomerAccount
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public OwnershipType OwnershipType { get; set; }
        public DateOnly OwnershipStartDate { get; set; }
        public AccountStatus Status { get; set; }
    }
}
