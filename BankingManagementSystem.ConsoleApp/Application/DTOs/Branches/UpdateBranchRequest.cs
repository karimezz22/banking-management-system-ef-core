namespace BankingManagementSystem.ConsoleApp.Application.DTOs.Branches
{
    public class UpdateBranchRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public int ManagerId { get; set; }
    }
}
