using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Transactions
{
    public class CreateTransactionRequest
    {
        public string TransactionNumber { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; } = null!;
        public int AccountId { get; set; }
    }
}
