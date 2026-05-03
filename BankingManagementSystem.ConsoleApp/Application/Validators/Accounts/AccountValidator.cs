using BankingManagementSystem.ConsoleApp.Application.DTOs.Accounts;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Application.Validators.Accounts
{
    public static class AccountValidator
    {
        public static void Validate(CreateAccountRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            ValidateAccountNumber(request.AccountNumber);
            ValidateAccountType(request.Type);
            ValidateOpeningDate(request.OpeningDate);
            ValidateInitialBalance(request.InitialBalance);
            ValidateBranchId(request.BranchId);
            ValidateAccountStatus(request.Status);
            ValidateOwners(request);
        }

        private static void ValidateAccountNumber(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number is required.");

            if (accountNumber.Trim().Length > 50)
                throw new ArgumentException("Account number cannot exceed 50 characters.");
        }

        private static void ValidateAccountType(AccountType type)
        {
            if (!Enum.IsDefined(typeof(AccountType), type))
                throw new ArgumentException("Account type is invalid.");
        }

        private static void ValidateOpeningDate(DateOnly openingDate)
        {
            if (openingDate == default)
                throw new ArgumentException("Opening date is required.");
        }

        private static void ValidateInitialBalance(decimal initialBalance)
        {
            if (initialBalance < 0)
                throw new ArgumentException("Initial balance cannot be negative.");
        }

        private static void ValidateBranchId(int branchId)
        {
            if (branchId <= 0)
                throw new ArgumentException("Branch ID must be greater than zero.");
        }

        private static void ValidateAccountStatus(AccountStatus status)
        {
            if (!Enum.IsDefined(typeof(AccountStatus), status))
                throw new ArgumentException("Account status is invalid.");
        }

        private static void ValidateOwners(CreateAccountRequest request)
        {
            if (request.Owners.Count == 0)
                throw new ArgumentException("Account must have at least one owner.");

            if (request.Owners.Any(o => o.CustomerId <= 0))
                throw new ArgumentException("Owner customer IDs must be greater than zero.");

            bool hasDuplicateOwners = request.Owners
                                             .GroupBy(o => o.CustomerId)
                                             .Any(g => g.Count() > 1);

            if (hasDuplicateOwners)
                throw new ArgumentException("A customer cannot be linked to the same account more than once.");

            int primaryHoldersCount = request.Owners.Count(o => o.OwnershipType == OwnershipType.PrimaryHolder);

            if (primaryHoldersCount != 1)
                throw new ArgumentException("Account must have exactly one primary holder.");

            if (request.Owners.Any(o => !Enum.IsDefined(typeof(OwnershipType), o.OwnershipType)))
                throw new ArgumentException("Owner type is invalid.");

            bool hasCoHolder = request.Owners.Any(o => o.OwnershipType == OwnershipType.CoHolder);

            if (hasCoHolder && request.Owners.Count < 2)
                throw new ArgumentException("Joint account must have more than one owner.");
        }
    }
}
