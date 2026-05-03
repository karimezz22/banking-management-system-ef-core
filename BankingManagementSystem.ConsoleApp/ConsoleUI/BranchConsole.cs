using BankingManagementSystem.ConsoleApp.Application.DTOs.Branches;
using BankingManagementSystem.ConsoleApp.Application.Helpers;
using BankingManagementSystem.ConsoleApp.Application.Services;
using System;
using Console = System.Console;

namespace BankingManagementSystem.ConsoleApp.ConsoleUI
{
    public class BranchConsole
    {
        private readonly BranchService _branchService;

        public BranchConsole(BranchService branchService)
        {
            _branchService = branchService;
        }

        public void Run()
        {
            while (true)
            {
                PrintHeader("Branches");
                Console.WriteLine("1. Create branch");
                Console.WriteLine("2. List branches");
                Console.WriteLine("3. View branch by Id");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateBranch();
                        break;
                    case "2":
                        ListBranches();
                        break;
                    case "3":
                        ViewBranchById();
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

        private void CreateBranch()
        {
            PrintHeader("Create Branch");

            try
            {
                var request = new CreateBranchRequest
                {
                    Name = InputHelper.ReadRequiredString("Name"),
                    Code = InputHelper.ReadRequiredString("Code"),
                    Address = InputHelper.ReadRequiredString("Address"),
                    PhoneNumber = InputHelper.ReadRequiredString("Phone number"),
                    ManagerId = InputHelper.ReadInt("Manager ID")
                };

                var branch = _branchService.Create(request);
                Console.WriteLine($"Branch created successfully. Id: {branch.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ListBranches()
        {
            PrintHeader("Branches");

            try
            {
                foreach (var branch in _branchService.GetAll())
                {
                    Console.WriteLine($"{branch.Id} - {branch.Code} - {branch.Name} - Manager: {branch.ManagerName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ViewBranchById()
        {
            PrintHeader("View Branch");

            try
            {
                int id = InputHelper.ReadInt("Branch ID");
                var branch = _branchService.GetById(id);

                Console.WriteLine($"Id: {branch.Id}");
                Console.WriteLine($"Code: {branch.Code}");
                Console.WriteLine($"Name: {branch.Name}");
                Console.WriteLine($"Address: {branch.Address}");
                Console.WriteLine($"Phone: {branch.PhoneNumber}");
                Console.WriteLine($"Manager: {branch.ManagerName} ({branch.ManagerId})");
                Console.WriteLine($"Accounts: {branch.AccountsCount}");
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
