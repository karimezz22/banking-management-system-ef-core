using Console = System.Console;

namespace BankingManagementSystem.ConsoleApp.ConsoleUI
{
    public class ConsoleMenu
    {
        private readonly CustomerConsole _customerConsole;
        private readonly BranchConsole _branchConsole;
        private readonly ManagerConsole _managerConsole;
        private readonly AccountConsole _accountConsole;
        private readonly TransactionConsole _transactionConsole;

        public ConsoleMenu(
            CustomerConsole customerConsole,
            BranchConsole branchConsole,
            ManagerConsole managerConsole,
            AccountConsole accountConsole,
            TransactionConsole transactionConsole)
        {
            _customerConsole = customerConsole;
            _branchConsole = branchConsole;
            _managerConsole = managerConsole;
            _accountConsole = accountConsole;
            _transactionConsole = transactionConsole;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Banking Management System");
                Console.WriteLine("-------------------------");
                Console.WriteLine("1. Customers");
                Console.WriteLine("2. Branches");
                Console.WriteLine("3. Managers");
                Console.WriteLine("4. Accounts");
                Console.WriteLine("5. Transactions");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _customerConsole.Run();
                        break;
                    case "2":
                        _branchConsole.Run();
                        break;
                    case "3":
                        _managerConsole.Run();
                        break;
                    case "4":
                        _accountConsole.Run();
                        break;
                    case "5":
                        _transactionConsole.Run();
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

        private static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
