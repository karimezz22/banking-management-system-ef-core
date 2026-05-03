using BankingManagementSystem.ConsoleApp.Application.DTOs.Transactions;
using BankingManagementSystem.ConsoleApp.Application.Helpers;
using BankingManagementSystem.ConsoleApp.Application.Services;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;
using Console = System.Console;

namespace BankingManagementSystem.ConsoleApp.ConsoleUI
{
    public class TransactionConsole
    {
        private readonly TransactionService _transactionService;

        public TransactionConsole(TransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        public void Run()
        {
            while (true)
            {
                PrintHeader("Transactions");
                Console.WriteLine("1. Create deposit");
                Console.WriteLine("2. Create withdrawal");
                Console.WriteLine("3. Create payment");
                Console.WriteLine("4. View transactions by account");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateDeposit();
                        break;
                    case "2":
                        CreateWithdrawal();
                        break;
                    case "3":
                        CreatePayment();
                        break;
                    case "4":
                        ViewTransactionsByAccount();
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

        private void CreateDeposit()
        {
            CreateTransaction(TransactionType.Deposit);
        }

        private void CreateWithdrawal()
        {
            CreateTransaction(TransactionType.Withdrawal);
        }

        private void CreatePayment()
        {
            CreateTransaction(TransactionType.Payment);
        }

        private void CreateTransaction(TransactionType type)
        {
            PrintHeader($"Create {type}");

            try
            {
                var request = new CreateTransactionRequest
                {
                    TransactionNumber = InputHelper.ReadRequiredString("Transaction number"),
                    TransactionDate = InputHelper.ReadDateTime("Transaction date"),
                    Amount = InputHelper.ReadDecimal("Amount"),
                    Type = type,
                    Description = InputHelper.ReadRequiredString("Description"),
                    AccountId = InputHelper.ReadInt("Account ID")
                };

                var transaction = _transactionService.CreateTransaction(request);
                Console.WriteLine($"{type} created successfully. Id: {transaction.Id}");
                Console.WriteLine($"Balance after transaction: {transaction.AccountBalanceAfterTransaction:0.00}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ViewTransactionsByAccount()
        {
            PrintHeader("View Account Transactions");

            try
            {
                int accountId = InputHelper.ReadInt("Account ID");

                foreach (var transaction in _transactionService.GetByAccountId(accountId))
                {
                    Console.WriteLine($"{transaction.Id} - {transaction.TransactionNumber} - {transaction.TransactionDate:yyyy-MM-dd HH:mm} - {transaction.Type} - {transaction.Amount:0.00}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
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
