using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.Entities;

public class BankAccount
{
    public Guid AccountId { get; set; } = Guid.NewGuid(); // Primary key

    public Guid UserId { get; set; } // Foreign key to ApplicationUser

    public AccountType AccountType { get; set; } // Savings, Checking, etc.

    public required string AccountNumber { get; set; } = string.Empty;

    public decimal Balance { get; set; } = 0.0m;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>(); // Navigation property

    public ICollection<Transfer> TransferSent { get; set; } = new List<Transfer>(); // Navigation property

    public ICollection<Transfer> TransferReceived { get; set; } = new List<Transfer>(); // Navigation property
}
