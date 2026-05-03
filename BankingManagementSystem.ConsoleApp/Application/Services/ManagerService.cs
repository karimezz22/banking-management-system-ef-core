using BankingManagementSystem.ConsoleApp.Application.DTOs.Managers;
using BankingManagementSystem.ConsoleApp.Application.Validators.Managers;
using BankingManagementSystem.ConsoleApp.Data;
using BankingManagementSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingManagementSystem.ConsoleApp.Application.Services
{
    public class ManagerService
    {
        private readonly BankDbContext _context;

        public ManagerService(BankDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public ManagerResponse Create(CreateManagerRequest request)
        {
            ManagerValidator.Validate(request);

            string normalizedEmail = request.Email.Trim();

            if (_context.Managers.Any(m => m.Email == normalizedEmail))
                throw new InvalidOperationException("Manager email already exists.");

            var manager = new Manager
            {
                FullName = request.FullName.Trim(),
                Email = normalizedEmail,
                PhoneNumber = request.PhoneNumber.Trim(),
                HiringDate = request.HiringDate
            };

            using var dbTransaction = _context.Database.BeginTransaction();

            try
            {
                _context.Managers.Add(manager);
                _context.SaveChanges();

                AssignBranchIfRequested(manager.Id, request.BranchId, null);

                _context.SaveChanges();
                dbTransaction.Commit();
            }
            catch
            {
                dbTransaction.Rollback();
                throw;
            }

            return GetById(manager.Id);
        }

        public ManagerResponse Update(UpdateManagerRequest request)
        {
            ManagerValidator.Validate(request);

            var manager = _context.Managers
                                  .Include(m => m.Branch)
                                  .FirstOrDefault(m => m.Id == request.Id);

            if (manager is null)
                throw new InvalidOperationException("Manager was not found.");

            string normalizedEmail = request.Email.Trim();

            bool emailExists = _context.Managers
                                       .Any(m => m.Email == normalizedEmail && m.Id != request.Id);

            if (emailExists)
                throw new InvalidOperationException("Manager email already exists.");

            using var dbTransaction = _context.Database.BeginTransaction();

            try
            {
                manager.FullName = request.FullName.Trim();
                manager.Email = normalizedEmail;
                manager.PhoneNumber = request.PhoneNumber.Trim();
                manager.HiringDate = request.HiringDate;

                AssignBranchIfRequested(manager.Id, request.BranchId, request.Id);

                _context.SaveChanges();
                dbTransaction.Commit();
            }
            catch
            {
                dbTransaction.Rollback();
                throw;
            }

            return GetById(manager.Id);
        }

        public ManagerResponse GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Manager ID must be greater than zero.");

            var manager = _context.Managers
                                  .AsNoTracking()
                                  .Include(m => m.Branch)
                                  .FirstOrDefault(m => m.Id == id);

            if (manager is null)
                throw new InvalidOperationException("Manager was not found.");

            return MapToResponse(manager);
        }

        public IReadOnlyList<ManagerResponse> GetAll()
        {
            return _context.Managers
                           .AsNoTracking()
                           .Include(m => m.Branch)
                           .OrderBy(m => m.FullName)
                           .Select(m => new ManagerResponse
                           {
                               Id = m.Id,
                               FullName = m.FullName,
                               Email = m.Email,
                               PhoneNumber = m.PhoneNumber,
                               HiringDate = m.HiringDate,
                               BranchId = m.Branch == null ? null : m.Branch.Id,
                               BranchName = m.Branch == null ? null : m.Branch.Name
                           })
                           .ToList();
        }

        private void AssignBranchIfRequested(int managerId, int? branchId, int? currentManagerId)
        {
            if (!branchId.HasValue)
                return;

            var branch = _context.Branches
                                 .FirstOrDefault(b => b.Id == branchId.Value);

            if (branch is null)
                throw new InvalidOperationException("Branch was not found.");

            bool branchAssignedToAnotherManager = branch.ManagerId != managerId &&
                                                  (!currentManagerId.HasValue || branch.ManagerId != currentManagerId.Value);

            if (branchAssignedToAnotherManager)
                throw new InvalidOperationException("Branch already has a manager.");

            branch.ManagerId = managerId;
        }

        private static ManagerResponse MapToResponse(Manager manager)
        {
            return new ManagerResponse
            {
                Id = manager.Id,
                FullName = manager.FullName,
                Email = manager.Email,
                PhoneNumber = manager.PhoneNumber,
                HiringDate = manager.HiringDate,
                BranchId = manager.Branch?.Id,
                BranchName = manager.Branch?.Name
            };
        }
    }
}
