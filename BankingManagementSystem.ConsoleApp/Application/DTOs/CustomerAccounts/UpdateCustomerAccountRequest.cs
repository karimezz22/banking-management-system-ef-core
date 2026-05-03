using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.CustomerAccounts
{
    public class UpdateCustomerAccountRequest
    {
        public int Id { get; set; }
        public DateOnly OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus Status { get; set; }
    }
}
