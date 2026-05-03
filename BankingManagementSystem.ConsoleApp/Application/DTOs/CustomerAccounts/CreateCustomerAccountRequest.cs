using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.CustomerAccounts
{
    public class CreateCustomerAccountRequest
    {
        public int CustomerId { get; set; }
        public int AccountId { get; set; }
        public DateOnly OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus Status { get; set; }
    }
}
