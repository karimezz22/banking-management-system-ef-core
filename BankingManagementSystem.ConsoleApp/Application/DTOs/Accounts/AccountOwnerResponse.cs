using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Accounts
{
    public class AccountOwnerResponse
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;
        public OwnershipType OwnershipType { get; set; }
        public DateOnly OwnershipStartDate { get; set; }
        public AccountStatus Status { get; set; }
    }
}
