using BankingManagementSystem.ConsoleApp.Application.DTOs.Managers;
using System;
using System.Net.Mail;

namespace BankingManagementSystem.ConsoleApp.Application.Validators.Managers
{
    public static class ManagerValidator
    {
        public static void Validate(CreateManagerRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            ValidateFullName(request.FullName);
            ValidateEmail(request.Email);
            ValidatePhoneNumber(request.PhoneNumber);
            ValidateHiringDate(request.HiringDate);
            ValidateBranchId(request.BranchId);
        }

        public static void Validate(UpdateManagerRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.Id <= 0)
                throw new ArgumentException("Manager ID must be greater than zero.");

            ValidateFullName(request.FullName);
            ValidateEmail(request.Email);
            ValidatePhoneNumber(request.PhoneNumber);
            ValidateHiringDate(request.HiringDate);
            ValidateBranchId(request.BranchId);
        }

        private static void ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Manager full name is required.");

            if (fullName.Trim().Length > 100)
                throw new ArgumentException("Manager full name cannot exceed 100 characters.");
        }

        private static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Manager email is required.");

            string trimmedEmail = email.Trim();

            if (trimmedEmail.Length > 100)
                throw new ArgumentException("Manager email cannot exceed 100 characters.");

            try
            {
                var mailAddress = new MailAddress(trimmedEmail);

                if (mailAddress.Address != trimmedEmail)
                    throw new ArgumentException("Manager email format is invalid.");
            }
            catch
            {
                throw new ArgumentException("Manager email format is invalid.");
            }
        }

        private static void ValidatePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Manager phone number is required.");

            string trimmedPhoneNumber = phoneNumber.Trim();

            if (trimmedPhoneNumber.Length > 20)
                throw new ArgumentException("Manager phone number cannot exceed 20 characters.");

        }

        private static void ValidateHiringDate(DateOnly hiringDate)
        {
            if (hiringDate == default)
                throw new ArgumentException("Manager hiring date is required.");
        }

        private static void ValidateBranchId(int? branchId)
        {
            if (branchId.HasValue && branchId.Value <= 0)
                throw new ArgumentException("Branch ID must be greater than zero.");
        }
    }
}
