using BankingManagementSystem.ConsoleApp.Domain.Enums;

namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Accounts
{
    public class CreateAccountOwnerRequest
    {
        public int CustomerId { get; set; }
        public OwnershipType OwnershipType { get; set; }
    }
}
