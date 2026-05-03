using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.CustomerAccounts
{
    public class CustomerAccountResponse
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;
        public int AccountId { get; set; }
        public string AccountNumber { get; set; } = null!;
        public DateOnly OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus Status { get; set; }
    }
}
