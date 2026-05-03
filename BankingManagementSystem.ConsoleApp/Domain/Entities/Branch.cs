using System.Collections.Generic;

namespace BankingManagementSystem.ConsoleApp.Domain.Entities
{
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

        public int ManagerId { get; set; }
        public Manager Manager { get; set; } = null!;

        public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
    }
}
