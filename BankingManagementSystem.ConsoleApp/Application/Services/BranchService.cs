using BankingManagementSystem.ConsoleApp.Application.DTOs.Branches;
using BankingManagementSystem.ConsoleApp.Application.Validators.Branches;
using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Application.Services
{
    public class BranchService
    {
        private readonly BankDbContext _context;

        public BranchService(BankDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public BranchResponse Create(CreateBranchRequest request)
        {
            BranchValidator.Validate(request);

            string normalizedCode = request.Code.Trim();

            if (_context.Branches.Any(b => b.Code == normalizedCode))
                throw new InvalidOperationException("Branch code already exists.");

            EnsureManagerCanBeAssigned(request.ManagerId, null);

            var branch = new Branch
            {
                Name = request.Name.Trim(),
                Code = normalizedCode,
                Address = request.Address.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                ManagerId = request.ManagerId
            };

            _context.Branches.Add(branch);
            _context.SaveChanges();

            return GetById(branch.Id);
        }

        public BranchResponse Update(UpdateBranchRequest request)
        {
            BranchValidator.Validate(request);

            var branch = _context.Branches
                                 .Include(b => b.Manager)
                                 .Include(b => b.Accounts)
                                 .FirstOrDefault(b => b.Id == request.Id);

            if (branch is null)
                throw new InvalidOperationException("Branch was not found.");

            string code = request.Code.Trim();

            bool codeExists = _context.Branches
                                      .Any(b => b.Code == code && b.Id != request.Id);

            if (codeExists)
                throw new InvalidOperationException("Branch code already exists.");

            EnsureManagerCanBeAssigned(request.ManagerId, request.Id);

            branch.Name = request.Name.Trim();
            branch.Code = code;
            branch.Address = request.Address.Trim();
            branch.PhoneNumber = request.PhoneNumber.Trim();
            branch.ManagerId = request.ManagerId;

            _context.SaveChanges();

            return GetById(branch.Id);
        }

        public BranchResponse GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Branch ID must be greater than zero.");

            var branch = _context.Branches
                                 .AsNoTracking()
                                 .Include(b => b.Manager)
                                 .Include(b => b.Accounts)
                                 .FirstOrDefault(b => b.Id == id);

            if (branch is null)
                throw new InvalidOperationException("Branch was not found.");

            return MapToResponse(branch);
        }

        public IReadOnlyList<BranchResponse> GetAll()
        {
            return _context.Branches
                           .AsNoTracking()
                           .Include(b => b.Manager)
                           .Include(b => b.Accounts)
                           .OrderBy(b => b.Code)
                           .Select(b => new BranchResponse
                           {
                               Id = b.Id,
                               Name = b.Name,
                               Code = b.Code,
                               Address = b.Address,
                               PhoneNumber = b.PhoneNumber,
                               ManagerId = b.ManagerId,
                               ManagerName = b.Manager.FullName,
                               AccountsCount = b.Accounts.Count
                           })
                           .ToList();
        }

        private void EnsureManagerCanBeAssigned(int managerId, int? currentBranchId)
        {
            bool managerExists = _context.Managers.Any(m => m.Id == managerId);

            if (!managerExists)
                throw new InvalidOperationException("Manager was not found.");

            bool managerAssigned = _context.Branches
                                           .Any(b => b.ManagerId == managerId &&
                                                     (!currentBranchId.HasValue || b.Id != currentBranchId.Value));

            if (managerAssigned)
                throw new InvalidOperationException("Manager is already assigned to another branch.");
        }

        private static BranchResponse MapToResponse(Branch branch)
        {
            return new BranchResponse
            {
                Id = branch.Id,
                Name = branch.Name,
                Code = branch.Code,
                Address = branch.Address,
                PhoneNumber = branch.PhoneNumber,
                ManagerId = branch.ManagerId,
                ManagerName = branch.Manager?.FullName ?? string.Empty,
                AccountsCount = branch.Accounts.Count
            };
        }
    }
}
