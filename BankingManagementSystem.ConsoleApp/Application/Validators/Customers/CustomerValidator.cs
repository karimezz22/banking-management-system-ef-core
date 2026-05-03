using BankingManagementSystem.ConsoleApp.Application.DTOs.Customers;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using System;
using System.Linq;
using System.Net.Mail;

namespace BankingManagementSystem.ConsoleApp.Application.Validators.Customers
{
    public static class CustomerValidator
    {
        public static void Validate(CreateCustomerRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            ValidateFullName(request.FullName);
            ValidateEmail(request.Email);
            ValidatePhoneNumber(request.PhoneNumber);
            ValidateAddress(request.Address);
            ValidateNationalId(request.NationalId);
            ValidateDateOfBirth(request.DateOfBirth);
            ValidateCustomerType(request.Type);
        }

        public static void Validate(UpdateCustomerRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.Id <= 0)
                throw new ArgumentException("Customer ID must be greater than zero.");

            ValidateFullName(request.FullName);
            ValidateEmail(request.Email);
            ValidatePhoneNumber(request.PhoneNumber);
            ValidateAddress(request.Address);
            ValidateNationalId(request.NationalId);
            ValidateDateOfBirth(request.DateOfBirth);
            ValidateCustomerType(request.Type);
        }

        private static void ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Customer full name is required.");

            if (fullName.Trim().Length > 100)
                throw new ArgumentException("Customer full name cannot exceed 100 characters.");
        }

        private static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Customer email is required.");

            string trimmedEmail = email.Trim();

            if (trimmedEmail.Length > 100)
                throw new ArgumentException("Customer email cannot exceed 100 characters.");

            try
            {
                var mailAddress = new MailAddress(trimmedEmail);

                if (mailAddress.Address != trimmedEmail)
                    throw new ArgumentException("Customer email format is invalid.");
            }
            catch
            {
                throw new ArgumentException("Customer email format is invalid.");
            }
        }

        private static void ValidatePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Customer phone number is required.");

            string trimmedPhoneNumber = phoneNumber.Trim();

            if (trimmedPhoneNumber.Length > 20)
                throw new ArgumentException("Customer phone number cannot exceed 20 characters.");

        }

        private static void ValidateAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Customer address is required.");

            if (address.Trim().Length > 250)
                throw new ArgumentException("Customer address cannot exceed 250 characters.");
        }

        private static void ValidateNationalId(string nationalId)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("Customer national ID is required.");

            string trimmedNationalId = nationalId.Trim();

            if (trimmedNationalId.Length != 14)
                throw new ArgumentException("Customer national ID must be 14 characters.");

            if (trimmedNationalId.Any(c => !char.IsDigit(c)))
                throw new ArgumentException("Customer national ID must contain digits only.");
        }

        private static void ValidateDateOfBirth(DateOnly dateOfBirth)
        {
            if (dateOfBirth == default)
                throw new ArgumentException("Customer date of birth is required.");

            if (dateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Customer date of birth must be in the past.");
        }

        private static void ValidateCustomerType(CustomerType type)
        {
            if (!Enum.IsDefined(typeof(CustomerType), type))
                throw new ArgumentException("Customer type is invalid.");
        }
    }
}
