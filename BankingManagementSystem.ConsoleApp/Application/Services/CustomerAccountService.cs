using BankingManagementSystem.ConsoleApp.Application.DTOs.CustomerAccounts;
using BankingManagementSystem.ConsoleApp.Application.Validators.CustomerAccounts;
using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Domain.Entities;
using BankingManagementSystem.ConsoleApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Application.Services
{
    public class CustomerAccountService
    {
        private readonly BankDbContext _context;

        public CustomerAccountService(BankDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public CustomerAccountResponse Create(CreateCustomerAccountRequest request)
        {
            CustomerAccountValidator.Validate(request);

            EnsureCustomerExists(request.CustomerId);
            EnsureAccountExists(request.AccountId);

            bool duplicateLinkExists = _context.CustomerAccounts
                                               .Any(ca => ca.CustomerId == request.CustomerId &&
                                                          ca.AccountId == request.AccountId);

            if (duplicateLinkExists)
                throw new InvalidOperationException("Customer is already linked to this account.");

            EnsurePrimaryHolderRule(request.AccountId, request.OwnershipType, request.Status, null);

            var customerAccount = new CustomerAccount
            {
                CustomerId = request.CustomerId,
                AccountId = request.AccountId,
                OwnershipStartDate = request.OwnershipStartDate,
                OwnershipType = request.OwnershipType,
                Status = request.Status
            };

            _context.CustomerAccounts.Add(customerAccount);
            _context.SaveChanges();

            return GetById(customerAccount.Id);
        }

        public CustomerAccountResponse Update(UpdateCustomerAccountRequest request)
        {
            CustomerAccountValidator.Validate(request);

            var customerAccount = _context.CustomerAccounts
                                          .FirstOrDefault(ca => ca.Id == request.Id);

            if (customerAccount is null)
                throw new InvalidOperationException("Customer account ownership link was not found.");

            EnsurePrimaryHolderRule(customerAccount.AccountId, request.OwnershipType, request.Status, request.Id);

            customerAccount.OwnershipStartDate = request.OwnershipStartDate;
            customerAccount.OwnershipType = request.OwnershipType;
            customerAccount.Status = request.Status;

            _context.SaveChanges();

            return GetById(customerAccount.Id);
        }

        public CustomerAccountResponse CloseOwnership(int id)
        {
            CustomerAccountValidator.ValidateId(id);

            var customerAccount = _context.CustomerAccounts
                                          .FirstOrDefault(ca => ca.Id == id);

            if (customerAccount is null)
                throw new InvalidOperationException("Customer account ownership link was not found.");

            customerAccount.Status = AccountStatus.Closed;
            _context.SaveChanges();

            return GetById(customerAccount.Id);
        }

        public IReadOnlyList<CustomerAccountResponse> GetByAccount(int accountId)
        {
            CustomerAccountValidator.ValidateAccountId(accountId);

            EnsureAccountExists(accountId);

            return QueryCustomerAccounts()
                   .Where(ca => ca.AccountId == accountId)
                   .OrderBy(ca => ca.OwnershipType == OwnershipType.PrimaryHolder ? 0 : 1)
                   .ThenBy(ca => ca.Customer.FullName)
                   .ToList()
                   .Select(ca => MapToResponse(ca))
                   .ToList();
        }

        public IReadOnlyList<CustomerAccountResponse> GetByCustomer(int customerId)
        {
            CustomerAccountValidator.ValidateCustomerId(customerId);

            EnsureCustomerExists(customerId);

            return QueryCustomerAccounts()
                   .Where(ca => ca.CustomerId == customerId)
                   .OrderBy(ca => ca.Account.AccountNumber)
                   .ToList()
                   .Select(ca => MapToResponse(ca))
                   .ToList();
        }

        private CustomerAccountResponse GetById(int id)
        {
            var customerAccount = QueryCustomerAccounts()
                                  .FirstOrDefault(ca => ca.Id == id);

            if (customerAccount is null)
                throw new InvalidOperationException("Customer account ownership link was not found.");

            return MapToResponse(customerAccount);
        }

        private IQueryable<CustomerAccount> QueryCustomerAccounts()
        {
            return _context.CustomerAccounts
                           .AsNoTracking()
                           .Include(ca => ca.Customer)
                           .Include(ca => ca.Account);
        }

        private void EnsureCustomerExists(int customerId)
        {
            if (!_context.Customers.Any(c => c.Id == customerId))
                throw new InvalidOperationException("Customer was not found.");
        }

        private void EnsureAccountExists(int accountId)
        {
            if (!_context.Accounts.Any(a => a.Id == accountId))
                throw new InvalidOperationException("Account was not found.");
        }

        private void EnsurePrimaryHolderRule(
            int accountId,
            OwnershipType ownershipType,
            AccountStatus status,
            int? currentCustomerAccountId)
        {
            if (ownershipType != OwnershipType.PrimaryHolder || status == AccountStatus.Closed)
                return;

            bool primaryHolderExists = _context.CustomerAccounts
                                               .Any(ca => ca.AccountId == accountId &&
                                                          ca.OwnershipType == OwnershipType.PrimaryHolder &&
                                                          ca.Status != AccountStatus.Closed &&
                                                          (!currentCustomerAccountId.HasValue ||
                                                           ca.Id != currentCustomerAccountId.Value));

            if (primaryHolderExists)
                throw new InvalidOperationException("Account already has a primary holder.");
        }

        private static CustomerAccountResponse MapToResponse(CustomerAccount customerAccount)
        {
            return new CustomerAccountResponse
            {
                Id = customerAccount.Id,
                CustomerId = customerAccount.CustomerId,
                CustomerName = customerAccount.Customer.FullName,
                AccountId = customerAccount.AccountId,
                AccountNumber = customerAccount.Account.AccountNumber,
                OwnershipStartDate = customerAccount.OwnershipStartDate,
                OwnershipType = customerAccount.OwnershipType,
                Status = customerAccount.Status
            };
        }
    }
}
