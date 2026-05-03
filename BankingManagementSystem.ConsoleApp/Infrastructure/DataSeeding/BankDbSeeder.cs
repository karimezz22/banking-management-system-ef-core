using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Domain.Entities;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Infrastructure.DataSeeding
{
    public class BankDbSeeder
    {
        private const string MainBranchCode = "BR001";
        private const string MainManagerEmail = "ahmed.hassan@bank.com";
        private const string PrimaryCustomerNationalId = "29205021234567";
        private const string PrimaryAccountNumber = "100000000001";
        private const string OpeningDepositTransactionNumber = "TXN-2024-000001";

        public static void Seed(BankDbContext context)
        {
            if (context is null)
                throw new ArgumentNullException(nameof(context));

            using var dbTransaction = context.Database.BeginTransaction();

            try
            {
                var branch = SeedBranchAndManager(context);
                var customer = SeedCustomer(context);
                var account = SeedAccount(context, branch);

                SeedCustomerAccount(context, customer, account);
                SeedTransactions(context, account);

                context.SaveChanges();
                dbTransaction.Commit();
            }
            catch
            {
                dbTransaction.Rollback();
                throw;
            }
        }

        private static Branch SeedBranchAndManager(BankDbContext context)
        {
            var manager = context.Managers
                                 .FirstOrDefault(m => m.Email == MainManagerEmail);

            if (manager is null)
            {
                manager = new Manager
                {
                    FullName = "Ahmed Hassan",
                    Email = MainManagerEmail,
                    PhoneNumber = "01011111111",
                    HiringDate = new DateOnly(2026, 1, 15)
                };

                context.Managers.Add(manager);
                context.SaveChanges();
            }

            var branch = context.Branches
                                .FirstOrDefault(b => b.Code == MainBranchCode);

            if (branch is null)
            {
                branch = new Branch
                {
                    Name = "Main Branch",
                    Code = MainBranchCode,
                    Address = "Cairo, Egypt",
                    PhoneNumber = "01000000001",
                    ManagerId = manager.Id
                };

                context.Branches.Add(branch);
                context.SaveChanges();
            }

            return branch;
        }

        private static Customer SeedCustomer(BankDbContext context)
        {
            var customer = context.Customers
                                  .FirstOrDefault(c => c.NationalId == PrimaryCustomerNationalId);

            if (customer is not null)
                return customer;

            customer = new Customer
            {
                FullName = "Mona Khaled Ibrahim",
                Email = "mona.ibrahim@example.com",
                PhoneNumber = "+201002223344",
                Address = "Maadi, Cairo, Egypt",
                NationalId = PrimaryCustomerNationalId,
                DateOfBirth = new DateOnly(1992, 5, 2),
                Type = CustomerType.Individual
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            return customer;
        }

        private static Account SeedAccount(BankDbContext context, Branch branch)
        {
            var account = context.Accounts
                                 .FirstOrDefault(a => a.AccountNumber == PrimaryAccountNumber);

            if (account is not null)
                return account;

            account = new Account
            {
                AccountNumber = PrimaryAccountNumber,
                CurrentBalance = 0m,
                OpeningDate = new DateOnly(2024, 1, 10),
                Type = AccountType.Savings,
                Status = AccountStatus.Active,
                BranchId = branch.Id
            };

            context.Accounts.Add(account);
            context.SaveChanges();

            return account;
        }

        private static void SeedCustomerAccount(BankDbContext context, Customer customer, Account account)
        {
            bool ownershipExists = context.CustomerAccounts
                                          .Any(ca => ca.CustomerId == customer.Id &&
                                                     ca.AccountId == account.Id);

            if (ownershipExists)
                return;

            var customerAccount = new CustomerAccount
            {
                CustomerId = customer.Id,
                AccountId = account.Id,
                OwnershipType = OwnershipType.PrimaryHolder,
                OwnershipStartDate = new DateOnly(2024, 1, 10),
                Status = AccountStatus.Active
            };

            context.CustomerAccounts.Add(customerAccount);
            context.SaveChanges();
        }

        private static void SeedTransactions(BankDbContext context, Account account)
        {
            SeedTransaction(
                context,
                account,
                OpeningDepositTransactionNumber,
                new DateTime(2024, 1, 10, 9, 0, 0),
                2000m,
                TransactionType.Deposit,
                "Opening deposit");
        }

        private static void SeedTransaction(
            BankDbContext context,
            Account account,
            string transactionNumber,
            DateTime transactionDate,
            decimal amount,
            TransactionType transactionType,
            string description)
        {
            bool transactionExists = context.Transactions
                                            .Any(t => t.TransactionNumber == transactionNumber);

            if (transactionExists)
                return;

            if (amount <= 0)
                throw new InvalidOperationException("Seed transaction amount must be positive.");

            decimal balanceChange = transactionType switch
            {
                TransactionType.Deposit => amount,
                TransactionType.Withdrawal or TransactionType.Payment => -amount,
                _ => throw new InvalidOperationException("Seed transaction type is not supported.")
            };

            decimal newBalance = account.CurrentBalance + balanceChange;

            if (newBalance < 0)
                throw new InvalidOperationException("Seed transaction would make the account balance negative.");

            account.CurrentBalance = newBalance;

            context.Transactions.Add(new Transaction
            {
                AccountId = account.Id,
                TransactionNumber = transactionNumber,
                TransactionDate = transactionDate,
                Amount = amount,
                Type = transactionType,
                Description = description
            });

            context.SaveChanges();
        }
    }
}
