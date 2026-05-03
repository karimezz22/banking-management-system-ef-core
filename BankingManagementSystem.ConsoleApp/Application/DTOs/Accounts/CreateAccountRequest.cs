using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Accounts
{
    public class CreateAccountRequest
    {
        public string AccountNumber { get; set; } = null!;
        public AccountType Type { get; set; }
        public DateOnly OpeningDate { get; set; }
        public decimal InitialBalance { get; set; }
        public int BranchId { get; set; }
        public AccountStatus Status { get; set; }
        public List<CreateAccountOwnerRequest> Owners { get; set; } = new List<CreateAccountOwnerRequest>();
    }
}
