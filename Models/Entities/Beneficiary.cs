namespace BankApp.WebApi.Models.Entities;

public class Beneficiary
{
    public Guid BeneficiaryId { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; } // Foreign key to ApplicationUser

    public required string BeneficiaryName { get; set; }

    public required string BeneficiaryAccountNumber { get; set; }

    public required string BeneficiaryBankName { get; set; }

    public string? Nickname { get; set; }

    public ApplicationUser? User { get; set; } // Navigation property
}
