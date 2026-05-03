using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Accounts
{
    public class AccountResponse
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public decimal CurrentBalance { get; set; }
        public DateOnly OpeningDate { get; set; }
        public AccountType Type { get; set; }
        public AccountStatus Status { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; } = null!;
        public List<AccountOwnerResponse> Owners { get; set; } = new List<AccountOwnerResponse>();
        public int TransactionsCount { get; set; }
    }
}
