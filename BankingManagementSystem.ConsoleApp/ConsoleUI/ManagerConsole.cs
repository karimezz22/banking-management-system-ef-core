using BankingManagementSystem.ConsoleApp.Application.DTOs.Managers;
using BankingManagementSystem.ConsoleApp.Application.Helpers;
using BankingManagementSystem.ConsoleApp.Application.Services;
using System;
using Console = System.Console;

namespace BankingManagementSystem.ConsoleApp.ConsoleUI
{
    public class ManagerConsole
    {
        private readonly ManagerService _managerService;

        public ManagerConsole(ManagerService managerService)
        {
            _managerService = managerService;
        }

        public void Run()
        {
            while (true)
            {
                PrintHeader("Managers");
                Console.WriteLine("1. Create manager");
                Console.WriteLine("2. List managers");
                Console.WriteLine("3. View manager by Id");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateManager();
                        break;
                    case "2":
                        ListManagers();
                        break;
                    case "3":
                        ViewManagerById();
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

        private void CreateManager()
        {
            PrintHeader("Create Manager");

            try
            {
                int branchId = InputHelper.ReadInt("Branch ID (0 for none)");

                var request = new CreateManagerRequest
                {
                    FullName = InputHelper.ReadRequiredString("Full name"),
                    Email = InputHelper.ReadEmail("Email"),
                    PhoneNumber = InputHelper.ReadRequiredString("Phone number"),
                    HiringDate = InputHelper.ReadDateOnly("Hiring date"),
                    BranchId = branchId == 0 ? null : branchId
                };

                var manager = _managerService.Create(request);
                Console.WriteLine($"Manager created successfully. Id: {manager.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ListManagers()
        {
            PrintHeader("Managers");

            try
            {
                foreach (var manager in _managerService.GetAll())
                {
                    Console.WriteLine($"{manager.Id} - {manager.FullName} - {manager.Email} - Branch: {manager.BranchName ?? "None"}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ViewManagerById()
        {
            PrintHeader("View Manager");

            try
            {
                int id = InputHelper.ReadInt("Manager ID");
                var manager = _managerService.GetById(id);

                Console.WriteLine($"Id: {manager.Id}");
                Console.WriteLine($"Name: {manager.FullName}");
                Console.WriteLine($"Email: {manager.Email}");
                Console.WriteLine($"Phone: {manager.PhoneNumber}");
                Console.WriteLine($"Hiring date: {manager.HiringDate:yyyy-MM-dd}");
                Console.WriteLine($"Branch: {manager.BranchName ?? "None"}");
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
