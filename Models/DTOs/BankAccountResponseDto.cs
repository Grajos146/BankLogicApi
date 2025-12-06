using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.DTOs;

public class BankAccountResponseDto
{
    public Guid AccountId { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public AccountType AccountType { get; set; }

    public decimal Balance { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation property to UserAccountResponseDto
    public required UserAccountResponseDto UserInfo { get; set; }
}
