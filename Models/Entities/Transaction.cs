using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.Entities;

public class Transaction
{
    public Guid TransactionId { get; set; } = Guid.NewGuid();

    public Guid BankAccountId { get; set; } // Foreign key to BankAccount

    public TransactionType TransactionType { get; set; } // Debit or Credit

    public TransactionStatus TransactionStatus { get; set; } = TransactionStatus.Pending; // Pending, Completed, Failed

    public decimal Amount { get; set; }

    public decimal NewBalance { get; set; }

    public string? Description { get; set; }

    public string? ReferenceNumber { get; set; }

    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    public BankAccount? BankAccount { get; set; } // Navigation property
}
