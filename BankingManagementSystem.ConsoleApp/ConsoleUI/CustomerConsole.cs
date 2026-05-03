using BankingManagementSystem.ConsoleApp.Application.DTOs.Customers;
using BankingManagementSystem.ConsoleApp.Application.Helpers;
using BankingManagementSystem.ConsoleApp.Application.Services;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;
using Console = System.Console;

namespace BankingManagementSystem.ConsoleApp.ConsoleUI
{
    public class CustomerConsole
    {
        private readonly CustomerService _customerService;

        public CustomerConsole(CustomerService customerService)
        {
            _customerService = customerService;
        }

        public void Run()
        {
            while (true)
            {
                PrintHeader("Customers");
                Console.WriteLine("1. Create customer");
                Console.WriteLine("2. List customers");
                Console.WriteLine("3. View customer by Id");
                Console.WriteLine("0. Back");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateCustomer();
                        break;
                    case "2":
                        ListCustomers();
                        break;
                    case "3":
                        ViewCustomerById();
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

        private void CreateCustomer()
        {
            PrintHeader("Create Customer");

            try
            {
                var request = new CreateCustomerRequest
                {
                    FullName = InputHelper.ReadRequiredString("Full name"),
                    Email = InputHelper.ReadEmail("Email"),
                    PhoneNumber = InputHelper.ReadRequiredString("Phone number"),
                    Address = InputHelper.ReadRequiredString("Address"),
                    NationalId = InputHelper.ReadRequiredString("National ID"),
                    DateOfBirth = InputHelper.ReadDateOnly("Date of birth"),
                    Type = InputHelper.ReadEnum<CustomerType>("Customer type")
                };

                var customer = _customerService.Create(request);
                Console.WriteLine($"Customer created successfully. Id: {customer.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ListCustomers()
        {
            PrintHeader("Customers");

            try
            {
                foreach (var customer in _customerService.GetAll())
                {
                    Console.WriteLine($"{customer.Id} - {customer.FullName} - {customer.Email} - {customer.Type}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Pause();
        }

        private void ViewCustomerById()
        {
            PrintHeader("View Customer");

            try
            {
                int id = InputHelper.ReadInt("Customer ID");
                var customer = _customerService.GetById(id);

                Console.WriteLine($"Id: {customer.Id}");
                Console.WriteLine($"Name: {customer.FullName}");
                Console.WriteLine($"Email: {customer.Email}");
                Console.WriteLine($"Phone: {customer.PhoneNumber}");
                Console.WriteLine($"National ID: {customer.NationalId}");
                Console.WriteLine($"Date of birth: {customer.DateOfBirth:yyyy-MM-dd}");
                Console.WriteLine($"Address: {customer.Address}");
                Console.WriteLine($"Type: {customer.Type}");
                Console.WriteLine($"Accounts: {customer.AccountsCount}");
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
