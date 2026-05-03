using BankingManagementSystem.ConsoleApp.Application.DTOs.Accounts;
using BankingManagementSystem.ConsoleApp.Application.Helpers;
using BankingManagementSystem.ConsoleApp.Application.Services;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;
using System.Collections.Generic;
using Console = System.Console;

namespace BankingManagementSystem.ConsoleApp.ConsoleUI
{
    public class AccountConsole
    {
        private readonly AccountService _accountService;
        private readonly CustomerAccountService _customerAccountService;

        public AccountConsole(AccountService accountService, CustomerAccountService customerAccountService)
        {
            _accountService = accountService;
            _customerAccountService = customerAccountService;
        }

        public void Run()
        {
            while (true)
            {
                PrintHeader("Accounts");
                Console.WriteLine("1. Create account");
                Console.WriteLine("2. List accounts");
                Console.WriteLine("3. View account by Id");
                Console.WriteLine("4. View account balance");
                Console.WriteLine("5. View account owners");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateAccount();
                        break;
                    case "2":
                        ListAccounts();
                        break;
                    case "3":
                        ViewAccountById();
                        break;
                    case "4":
                        ViewAccountBalance();
                        break;
                    case "5":
                        ViewAccountOwners();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        private void CreateAccount()
        {
            PrintHeader("Create Account");

            try
            {
                var request = new CreateAccountRequest
                {
                    AccountNumber = InputHelper.ReadRequiredString("Account number"),
                    Type = InputHelper.ReadEnum<AccountType>("Account type"),
                    OpeningDate = InputHelper.ReadDateOnly("Opening date"),
                    InitialBalance = InputHelper.ReadDecimal("Initial balance"),
                    BranchId = InputHelper.ReadInt("Branch ID"),
                    Status = InputHelper.ReadEnum<AccountStatus>("Account status"),
                    Owners = ReadAccountOwners()
                };

                var account = _accountService.Create(request);
                Console.WriteLine($"Account created successfully. Id: {account.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private static List<CreateAccountOwnerRequest> ReadAccountOwners()
        {
            int ownerCount = InputHelper.ReadInt("Owner count");
            var owners = new List<CreateAccountOwnerRequest>();

            for (int i = 1; i <= ownerCount; i++)
            {
                Console.WriteLine($"Owner {i}");
                owners.Add(new CreateAccountOwnerRequest
                {
                    CustomerId = InputHelper.ReadInt("Customer ID"),
                    OwnershipType = InputHelper.ReadEnum<OwnershipType>("Ownership type")
                });
            }

            return owners;
        }

        private void ListAccounts()
        {
            PrintHeader("Accounts");

            try
            {
                foreach (var account in _accountService.GetAll())
                {
                    Console.WriteLine($"{account.Id} - {account.AccountNumber} - {account.Type} - {account.Status} - Balance: {account.CurrentBalance:0.00}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ViewAccountById()
        {
            PrintHeader("View Account");

            try
            {
                int id = InputHelper.ReadInt("Account ID");
                var account = _accountService.GetById(id);
                PrintAccount(account);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ViewAccountBalance()
        {
            PrintHeader("View Account Balance");

            try
            {
                int id = InputHelper.ReadInt("Account ID");
                var account = _accountService.GetById(id);

                Console.WriteLine($"Account: {account.AccountNumber}");
                Console.WriteLine($"Balance: {account.CurrentBalance:0.00}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ViewAccountOwners()
        {
            PrintHeader("View Account Owners");

            try
            {
                int accountId = InputHelper.ReadInt("Account ID");

                foreach (var owner in _customerAccountService.GetByAccount(accountId))
                {
                    Console.WriteLine($"{owner.CustomerId} - {owner.CustomerName} - {owner.OwnershipType} - {owner.Status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private static void PrintAccount(AccountResponse account)
        {
            Console.WriteLine($"Id: {account.Id}");
            Console.WriteLine($"Number: {account.AccountNumber}");
            Console.WriteLine($"Type: {account.Type}");
            Console.WriteLine($"Status: {account.Status}");
            Console.WriteLine($"Opening date: {account.OpeningDate:yyyy-MM-dd}");
            Console.WriteLine($"Branch: {account.BranchName} ({account.BranchId})");
            Console.WriteLine($"Balance: {account.CurrentBalance:0.00}");
            Console.WriteLine($"Transactions: {account.TransactionsCount}");
            Console.WriteLine("Owners:");

            foreach (var owner in account.Owners)
            {
                Console.WriteLine($"{owner.CustomerId} - {owner.CustomerName} - {owner.OwnershipType} - {owner.Status}");
            }
        }

        private static void PrintHeader(string title)
        {
            Console.Clear();
            Console.WriteLine(title);
            Console.WriteLine(new string('-', title.Length));
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
