namespace BankApp.WebApi.Models.Entities;

public class TransactionPin
{
    public int TransactionPinId { get; set; }
    public required string UserId { get; set; } // Foreign key to ApplicationUser

    public string? PinHash { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool IsLocked { get; set; } = false;

    public Guid TransactionId { get; set; } // Foreign key to Transaction
    public Transaction? Transaction { get; set; } // Navigation property

    public ApplicationUser? User { get; set; } // Navigation property
}
