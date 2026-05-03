using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System.Collections.Generic;

namespace BankingManagementSystem.ConsoleApp.Domain.Entities
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public decimal CurrentBalance { get; set; }
        public DateOnly OpeningDate { get; set; }
        public AccountType Type { get; set; }
        public AccountStatus Status { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();

        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
    }
}
