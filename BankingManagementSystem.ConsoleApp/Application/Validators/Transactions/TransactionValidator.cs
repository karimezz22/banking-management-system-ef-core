using BankingManagementSystem.ConsoleApp.Application.DTOs.Transactions;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.Validators.Transactions
{
    public static class TransactionValidator
    {
        public static void Validate(CreateTransactionRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            ValidateTransactionNumber(request.TransactionNumber);
            ValidateTransactionDate(request.TransactionDate);
            ValidateAmount(request.Amount);
            ValidateTransactionType(request.Type);
            ValidateDescription(request.Description);
            ValidateAccountId(request.AccountId);
        }

        public static void ValidateId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Transaction ID must be greater than zero.");
        }

        public static void ValidateAccountId(int accountId)
        {
            if (accountId <= 0)
                throw new ArgumentException("Account ID must be greater than zero.");
        }

        private static void ValidateTransactionNumber(string transactionNumber)
        {
            if (string.IsNullOrWhiteSpace(transactionNumber))
                throw new ArgumentException("Transaction number is required.");

            if (transactionNumber.Trim().Length > 50)
                throw new ArgumentException("Transaction number cannot exceed 50 characters.");
        }

        private static void ValidateTransactionDate(DateTime transactionDate)
        {
            if (transactionDate == default)
                throw new ArgumentException("Transaction date is required.");
        }

        private static void ValidateAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Transaction amount must be positive.");
        }

        private static void ValidateTransactionType(TransactionType type)
        {
            if (!Enum.IsDefined(typeof(TransactionType), type))
                throw new ArgumentException("Transaction type is invalid.");
        }

        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Transaction description is required.");

            if (description.Trim().Length > 500)
                throw new ArgumentException("Transaction description cannot exceed 500 characters.");
        }
    }
}
