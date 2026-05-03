using BankingManagementSystem.ConsoleApp.Application.DTOs.Transactions;
using BankingManagementSystem.ConsoleApp.Application.Validators.Transactions;
using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Domain.Entities;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Application.Services
{
    public class TransactionService
    {
        private readonly BankDbContext _context;

        public TransactionService(BankDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public TransactionResponse CreateTransaction(CreateTransactionRequest request)
        {
            TransactionValidator.Validate(request);

            string normalizedTransactionNumber = request.TransactionNumber.Trim();

            if (_context.Transactions.Any(t => t.TransactionNumber == normalizedTransactionNumber))
                throw new InvalidOperationException("Transaction number already exists.");

            var account = _context.Accounts
                                  .FirstOrDefault(a => a.Id == request.AccountId);

            if (account is null)
                throw new InvalidOperationException("Account was not found.");

            decimal balanceChange = GetBalanceChange(request.Type, request.Amount);
            decimal newBalance = account.CurrentBalance + balanceChange;

            if (newBalance < 0)
                throw new InvalidOperationException("Account does not have sufficient balance.");

            account.CurrentBalance = newBalance;

            var transaction = new Transaction
            {
                TransactionNumber = normalizedTransactionNumber,
                TransactionDate = request.TransactionDate,
                Amount = request.Amount,
                Type = request.Type,
                Description = request.Description.Trim(),
                AccountId = account.Id
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            return MapToResponse(transaction, account);
        }

        public TransactionResponse GetById(int id)
        {
            TransactionValidator.ValidateId(id);

            var transaction = QueryTransactions()
                              .FirstOrDefault(t => t.Id == id);

            if (transaction is null)
                throw new InvalidOperationException("Transaction was not found.");

            return MapToResponse(transaction, transaction.Account);
        }

        public IReadOnlyList<TransactionResponse> GetByAccountId(int accountId)
        {
            TransactionValidator.ValidateAccountId(accountId);

            bool accountExists = _context.Accounts.Any(a => a.Id == accountId);

            if (!accountExists)
                throw new InvalidOperationException("Account was not found.");

            return QueryTransactions()
                   .Where(t => t.AccountId == accountId)
                   .OrderByDescending(t => t.TransactionDate)
                   .ThenByDescending(t => t.Id)
                   .ToList()
                   .Select(t => MapToResponse(t, t.Account))
                   .ToList();
        }

        public IReadOnlyList<TransactionResponse> GetAll()
        {
            return QueryTransactions()
                   .OrderByDescending(t => t.TransactionDate)
                   .ThenByDescending(t => t.Id)
                   .ToList()
                   .Select(t => MapToResponse(t, t.Account))
                   .ToList();
        }

        private IQueryable<Transaction> QueryTransactions()
        {
            return _context.Transactions
                           .AsNoTracking()
                           .Include(t => t.Account);
        }

        private static decimal GetBalanceChange(TransactionType type, decimal amount)
        {
            return type switch
            {
                TransactionType.Deposit => amount,
                TransactionType.Withdrawal => -amount,
                TransactionType.Payment => -amount,
                _ => throw new InvalidOperationException("Transaction type is invalid.")
            };
        }

        private static TransactionResponse MapToResponse(Transaction transaction, Account account)
        {
            return new TransactionResponse
            {
                Id = transaction.Id,
                TransactionNumber = transaction.TransactionNumber,
                TransactionDate = transaction.TransactionDate,
                Amount = transaction.Amount,
                Type = transaction.Type,
                Description = transaction.Description,
                AccountId = transaction.AccountId,
                AccountNumber = account.AccountNumber,
                AccountBalanceAfterTransaction = account.CurrentBalance
            };
        }
    }
}
