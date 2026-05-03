using System;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Managers
{
    public class ManagerResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateOnly HiringDate { get; set; }
        public int? BranchId { get; set; }
        public string? BranchName { get; set; }
    }
}
