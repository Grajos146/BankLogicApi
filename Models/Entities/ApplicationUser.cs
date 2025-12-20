using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public required string LastName { get; set; }

    public required string FirstName { get; set; }

    public string? MiddleName { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateOnly DateOfBirth { get; set; } = DateOnly.MinValue;

    public required string Address { get; set; }

    public required Gender Gender { get; set; }

    public required string Country { get; set; }

    public required string MotherMaidenName { get; set; }

    [JsonIgnore]
    public ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();

    [JsonIgnore]
    public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();

    [JsonIgnore]
    public ICollection<Beneficiary> Beneficiaries { get; set; } = new List<Beneficiary>();
}
