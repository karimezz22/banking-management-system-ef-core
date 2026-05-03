using System;
using System.Net.Mail;

namespace BankingManagementSystem.ConsoleApp.Application.Helpers
{
    public class InputHelper
    {
        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                string trimmedEmail = email.Trim();
                var mailAddress = new MailAddress(trimmedEmail);

                return mailAddress.Address == trimmedEmail;
            }
            catch
            {
                return false;
            }
        }

        public static string ReadEmail(string label)
        {
            System.Console.Write($"{label}: ");
            string input = System.Console.ReadLine()!.Trim();

            while (!IsValidEmail(input))
            {
                System.Console.WriteLine($"Invalid! Please enter a valid Email.");
                System.Console.Write($"{label}: ");
                input = System.Console.ReadLine()!.Trim();
            }

            return input;
        }

        public static string ReadString(string label)
        {
            System.Console.Write($"{label}: ");
            string input = System.Console.ReadLine()!.Trim();

            while (string.IsNullOrWhiteSpace(input))
            {
                System.Console.WriteLine($"Invalid! input cannot be empty.");

                System.Console.Write($"{label}: ");
                input = System.Console.ReadLine()!.Trim();
            }

            return input;
        }

        public static string ReadRequiredString(string label)
        {
            return ReadString(label);
        }

        public static DateOnly ReadDateOnly(string label)
        {
            System.Console.Write($"{label} (YYYY-MM-DD): ");
            string input = System.Console.ReadLine()!.Trim();
            DateOnly date;

            while (!DateOnly.TryParse(input, out date))
            {
                System.Console.WriteLine($"Invalid! Please enter a valid date in the format YYYY-MM-DD.");
                System.Console.Write($"{label} (YYYY-MM-DD): ");
                input = System.Console.ReadLine()!.Trim();
            }

            return date;
        }

        public static T ReadEnum<T>(string label) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();
            foreach (var val in values)
            {
                System.Console.WriteLine($"{(int)(object)val} - {val}");
            }

            T result;
            System.Console.Write("Your choice: ");

            while (!Enum.TryParse(System.Console.ReadLine()?.Trim(), out result) || !Enum.IsDefined(typeof(T), result))
            {
                System.Console.WriteLine("Invalid choice! Please select a valid option.");
                System.Console.Write("Your choice: ");
            }

            return result;
        }

        public static int ReadInt(string label)
        {
            int value;

            System.Console.Write($"{label}: ");
            string input = System.Console.ReadLine()!.Trim();

            while (!int.TryParse(input, out value))
            {
                System.Console.WriteLine("Invalid! Please enter a valid number.");
                System.Console.Write($"{label}: ");
                input = System.Console.ReadLine()!.Trim();
            }

            return value;
        }

        public static decimal ReadDecimal(string label)
        {
            decimal value;

            System.Console.Write($"{label}: ");
            string input = System.Console.ReadLine()!.Trim();

            while (!decimal.TryParse(input, out value))
            {
                System.Console.WriteLine("Invalid! Please enter a valid amount.");
                System.Console.Write($"{label}: ");
                input = System.Console.ReadLine()!.Trim();
            }

            return value;
        }

        public static DateTime ReadDateTime(string label)
        {
            System.Console.Write($"{label} (YYYY-MM-DD HH:mm): ");
            string input = System.Console.ReadLine()!.Trim();
            DateTime dateTime;

            while (!DateTime.TryParse(input, out dateTime))
            {
                System.Console.WriteLine("Invalid! Please enter a valid date and time.");
                System.Console.Write($"{label} (YYYY-MM-DD HH:mm): ");
                input = System.Console.ReadLine()!.Trim();
            }

            return dateTime;
        }
    }
}

