using BankingManagementSystem.ConsoleApp.Application.DTOs.Accounts;
using BankingManagementSystem.ConsoleApp.Application.Validators.Accounts;
using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Domain.Entities;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Application.Services
{
    public class AccountService
    {
        private readonly BankDbContext _context;

        public AccountService(BankDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public AccountResponse Create(CreateAccountRequest request)
        {
            AccountValidator.Validate(request);

            string normalizedAccountNumber = request.AccountNumber.Trim();

            if (_context.Accounts.Any(a => a.AccountNumber == normalizedAccountNumber))
                throw new InvalidOperationException("Account number already exists.");

            if (!_context.Branches.Any(b => b.Id == request.BranchId))
                throw new InvalidOperationException("Branch was not found.");

            EnsureCustomersExist(request.Owners.Select(o => o.CustomerId).ToList());

            string openingTransactionNumber = BuildOpeningTransactionNumber(normalizedAccountNumber);

            if (request.InitialBalance > 0 &&
                _context.Transactions.Any(t => t.TransactionNumber == openingTransactionNumber))
            {
                throw new InvalidOperationException("Opening balance transaction number already exists.");
            }

            using var dbTransaction = _context.Database.BeginTransaction();

            try
            {
                var account = new Account
                {
                    AccountNumber = normalizedAccountNumber,
                    CurrentBalance = request.InitialBalance,
                    OpeningDate = request.OpeningDate,
                    Type = request.Type,
                    Status = request.Status,
                    BranchId = request.BranchId
                };

                _context.Accounts.Add(account);
                _context.SaveChanges();

                foreach (var owner in request.Owners)
                {
                    _context.CustomerAccounts.Add(new CustomerAccount
                    {
                        AccountId = account.Id,
                        CustomerId = owner.CustomerId,
                        OwnershipType = owner.OwnershipType,
                        OwnershipStartDate = request.OpeningDate,
                        Status = AccountStatus.Active
                    });
                }

                if (request.InitialBalance > 0)
                {
                    _context.Transactions.Add(new Transaction
                    {
                        AccountId = account.Id,
                        TransactionNumber = openingTransactionNumber,
                        TransactionDate = request.OpeningDate.ToDateTime(TimeOnly.MinValue),
                        Amount = request.InitialBalance,
                        Type = TransactionType.Deposit,
                        Description = "Opening deposit"
                    });
                }

                _context.SaveChanges();
                dbTransaction.Commit();

                return GetById(account.Id);
            }
            catch
            {
                dbTransaction.Rollback();
                throw;
            }
        }

        public AccountResponse GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Account ID must be greater than zero.");

            var account = QueryAccounts()
                          .FirstOrDefault(a => a.Id == id);

            if (account is null)
                throw new InvalidOperationException("Account was not found.");

            return MapToResponse(account);
        }

        public IReadOnlyList<AccountResponse> GetAll()
        {
            return QueryAccounts()
                   .OrderBy(a => a.AccountNumber)
                   .Select(a => MapToResponse(a))
                   .ToList();
        }

        private IQueryable<Account> QueryAccounts()
        {
            return _context.Accounts
                           .AsNoTracking()
                           .Include(a => a.Branch)
                           .Include(a => a.Transactions)
                           .Include(a => a.CustomerAccounts)
                               .ThenInclude(ca => ca.Customer);
        }

        private void EnsureCustomersExist(IReadOnlyCollection<int> customerIds)
        {
            int existingCustomersCount = _context.Customers
                                                 .Count(c => customerIds.Contains(c.Id));

            if (existingCustomersCount != customerIds.Count)
                throw new InvalidOperationException("One or more account owners were not found.");
        }

        private static string BuildOpeningTransactionNumber(string accountNumber)
        {
            return $"OPEN-{accountNumber}";
        }

        private static AccountResponse MapToResponse(Account account)
        {
            return new AccountResponse
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                CurrentBalance = account.CurrentBalance,
                OpeningDate = account.OpeningDate,
                Type = account.Type,
                Status = account.Status,
                BranchId = account.BranchId,
                BranchName = account.Branch.Name,
                TransactionsCount = account.Transactions.Count,
                Owners = account.CustomerAccounts
                                .OrderBy(ca => ca.OwnershipType == OwnershipType.PrimaryHolder ? 0 : 1)
                                .ThenBy(ca => ca.Customer.FullName)
                                .Select(ca => new AccountOwnerResponse
                                {
                                    CustomerId = ca.CustomerId,
                                    CustomerName = ca.Customer.FullName,
                                    OwnershipType = ca.OwnershipType,
                                    OwnershipStartDate = ca.OwnershipStartDate,
                                    Status = ca.Status
                                })
                                .ToList()
            };
        }
    }
}
