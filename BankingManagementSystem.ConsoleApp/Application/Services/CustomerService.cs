using BankingManagementSystem.ConsoleApp.Application.DTOs.Customers;
using BankingManagementSystem.ConsoleApp.Application.Validators.Customers;
using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Application.Services
{
    public class CustomerService
    {
        private readonly BankDbContext _context;

        public CustomerService(BankDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public CustomerResponse Create(CreateCustomerRequest request)
        {
            CustomerValidator.Validate(request);

            string normalizedNationalId = request.NationalId.Trim();
            string normalizedEmail = request.Email.Trim();

            if (_context.Customers.Any(c => c.NationalId == normalizedNationalId))
                throw new InvalidOperationException("Customer with this National ID already exists.");

            if (_context.Customers.Any(c => c.Email == normalizedEmail))
                throw new InvalidOperationException("Customer with this Email already exists.");

            var customer = new Customer
            {
                FullName = request.FullName.Trim(),
                Email = normalizedEmail,
                PhoneNumber = request.PhoneNumber.Trim(),
                Address = request.Address.Trim(),
                NationalId = normalizedNationalId,
                DateOfBirth = request.DateOfBirth,
                Type = request.Type
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();

            return GetById(customer.Id);
        }

        public CustomerResponse Update(UpdateCustomerRequest request)
        {
            CustomerValidator.Validate(request);

            var customer = _context.Customers
                                   .Include(c => c.CustomerAccounts)
                                   .FirstOrDefault(c => c.Id == request.Id);

            if (customer is null)
                throw new InvalidOperationException("Customer was not found.");

            string normalizedNationalId = request.NationalId.Trim();
            string normalizedEmail = request.Email.Trim();

            bool nationalIdExists = _context.Customers
                                            .Any(c => c.NationalId == normalizedNationalId && c.Id != request.Id);

            if (nationalIdExists)
                throw new InvalidOperationException("Customer with this National ID already exists.");

            bool emailExists = _context.Customers
                                       .Any(c => c.Email == normalizedEmail && c.Id != request.Id);

            if (emailExists)
                throw new InvalidOperationException("Customer with this Email already exists.");

            customer.FullName = request.FullName.Trim();
            customer.Email = normalizedEmail;
            customer.PhoneNumber = request.PhoneNumber.Trim();
            customer.Address = request.Address.Trim();
            customer.NationalId = normalizedNationalId;
            customer.DateOfBirth = request.DateOfBirth;
            customer.Type = request.Type;

            _context.SaveChanges();

            return MapToResponse(customer);
        }

        public CustomerResponse GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Customer ID must be greater than zero.");

            var customer = _context.Customers
                                   .AsNoTracking()
                                   .Include(c => c.CustomerAccounts)
                                   .FirstOrDefault(c => c.Id == id);

            if (customer is null)
                throw new InvalidOperationException("Customer was not found.");

            return MapToResponse(customer);
        }

        public IReadOnlyList<CustomerResponse> GetAll()
        {
            return _context.Customers
                           .AsNoTracking()
                           .Include(c => c.CustomerAccounts)
                           .OrderBy(c => c.FullName)
                           .Select(c => new CustomerResponse
                           {
                               Id = c.Id,
                               FullName = c.FullName,
                               Email = c.Email,
                               PhoneNumber = c.PhoneNumber,
                               Address = c.Address,
                               NationalId = c.NationalId,
                               DateOfBirth = c.DateOfBirth,
                               Type = c.Type,
                               AccountsCount = c.CustomerAccounts.Count
                           })
                           .ToList();
        }

        private static CustomerResponse MapToResponse(Customer customer)
        {
            return new CustomerResponse
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                NationalId = customer.NationalId,
                DateOfBirth = customer.DateOfBirth,
                Type = customer.Type,
                AccountsCount = customer.CustomerAccounts.Count
            };
        }
    }
}
