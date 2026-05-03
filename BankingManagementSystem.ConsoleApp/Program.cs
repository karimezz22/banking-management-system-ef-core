using BankingManagementSystem.ConsoleApp.Application.Services;
using BankingManagementSystem.ConsoleApp.ConsoleUI;
using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Infrastructure.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementSystem.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BankDbContext();

            context.Database.Migrate();

            BankDbSeeder.Seed(context);

            var customerService = new CustomerService(context);
            var branchService = new BranchService(context);
            var managerService = new ManagerService(context);
            var accountService = new AccountService(context);
            var customerAccountService = new CustomerAccountService(context);
            var transactionService = new TransactionService(context);

            var customerConsole = new CustomerConsole(customerService);
            var branchConsole = new BranchConsole(branchService);
            var managerConsole = new ManagerConsole(managerService);
            var accountConsole = new AccountConsole(accountService, customerAccountService);
            var transactionConsole = new TransactionConsole(transactionService);

            var consoleMenu = new ConsoleMenu(
                customerConsole,
                branchConsole,
                managerConsole,
                accountConsole,
                transactionConsole);

            consoleMenu.Run();
        }
    }
}
