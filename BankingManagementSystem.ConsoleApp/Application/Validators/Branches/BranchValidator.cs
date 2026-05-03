using BankingManagementSystem.ConsoleApp.Application.DTOs.Branches;
using System;

namespace BankingManagementSystem.ConsoleApp.Application.Validators.Branches
{
    public static class BranchValidator
    {
        public static void Validate(CreateBranchRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            ValidateName(request.Name);
            ValidateCode(request.Code);
            ValidateAddress(request.Address);
            ValidatePhoneNumber(request.PhoneNumber);
            ValidateManagerId(request.ManagerId);
        }

        public static void Validate(UpdateBranchRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.Id <= 0)
                throw new ArgumentException("Branch ID must be greater than zero.");

            ValidateName(request.Name);
            ValidateCode(request.Code);
            ValidateAddress(request.Address);
            ValidatePhoneNumber(request.PhoneNumber);
            ValidateManagerId(request.ManagerId);
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Branch name is required.");

            if (name.Trim().Length > 100)
                throw new ArgumentException("Branch name cannot exceed 100 characters.");
        }

        private static void ValidateCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Branch code is required.");

            if (code.Trim().Length > 20)
                throw new ArgumentException("Branch code cannot exceed 20 characters.");
        }

        private static void ValidateAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Branch address is required.");

            if (address.Trim().Length > 250)
                throw new ArgumentException("Branch address cannot exceed 250 characters.");
        }

        private static void ValidatePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Branch phone number is required.");

            string trimmedPhoneNumber = phoneNumber.Trim();

            if (trimmedPhoneNumber.Length > 20)
                throw new ArgumentException("Branch phone number cannot exceed 20 characters.");

        }

        private static void ValidateManagerId(int managerId)
        {
            if (managerId <= 0)
                throw new ArgumentException("Manager ID must be greater than zero.");
        }
    }
}
