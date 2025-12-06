using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.Entities;

public class Transfer
{
    public Guid TransferId { get; set; } = Guid.NewGuid();

    public Guid SenderBankAccountId { get; set; } // Foreign key to BankAccount

    public Guid ReceiverBankAccountId { get; set; } // Foreign key to BankAccount

    public decimal Amount { get; set; }

    public string? Narration { get; set; }

    public string? Reference { get; set; } // Unique reference for the transfer

    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    public TransactionStatus TransferStatus { get; set; } = TransactionStatus.Pending; // Pending, Completed, Failed

    public BankAccount? SenderBankAccount { get; set; } // Navigation property

    public BankAccount? ReceiverBankAccount { get; set; } // Navigation property
}
