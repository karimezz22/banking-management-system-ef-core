using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Transactions
{
    public class TransactionResponse
    {
        public int Id { get; set; }
        public string TransactionNumber { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; } = null!;
        public int AccountId { get; set; }
        public string AccountNumber { get; set; } = null!;
        public decimal AccountBalanceAfterTransaction { get; set; }
    }
}
