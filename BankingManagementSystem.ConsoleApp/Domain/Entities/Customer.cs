using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System.Collections.Generic;

namespace BankingManagementSystem.ConsoleApp.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public CustomerType Type { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();
    }
}
