using BankingManagementSystem.ConsoleApp.Application.DTOs.CustomerAccounts;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.Validators.CustomerAccounts
{
    public static class CustomerAccountValidator
    {
        public static void Validate(CreateCustomerAccountRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            ValidateCustomerId(request.CustomerId);
            ValidateAccountId(request.AccountId);
            ValidateOwnershipStartDate(request.OwnershipStartDate);
            ValidateOwnershipType(request.OwnershipType);
            ValidateStatus(request.Status);
        }

        public static void Validate(UpdateCustomerAccountRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.Id <= 0)
                throw new ArgumentException("Customer account link ID must be greater than zero.");

            ValidateOwnershipStartDate(request.OwnershipStartDate);
            ValidateOwnershipType(request.OwnershipType);
            ValidateStatus(request.Status);
        }

        public static void ValidateId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Customer account link ID must be greater than zero.");
        }

        public static void ValidateCustomerId(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Customer ID must be greater than zero.");
        }

        public static void ValidateAccountId(int accountId)
        {
            if (accountId <= 0)
                throw new ArgumentException("Account ID must be greater than zero.");
        }

        private static void ValidateOwnershipStartDate(DateOnly ownershipStartDate)
        {
            if (ownershipStartDate == default)
                throw new ArgumentException("Ownership start date is required.");
        }

        private static void ValidateOwnershipType(OwnershipType ownershipType)
        {
            if (!Enum.IsDefined(typeof(OwnershipType), ownershipType))
                throw new ArgumentException("Ownership type is invalid.");
        }

        private static void ValidateStatus(AccountStatus status)
        {
            if (!Enum.IsDefined(typeof(AccountStatus), status))
                throw new ArgumentException("Ownership status is invalid.");
        }
    }
}
