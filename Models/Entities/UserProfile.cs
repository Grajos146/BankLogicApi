using System.Text.Json.Serialization;
using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.Entities;

public class UserProfile
{
    public Guid ProfileId { get; set; } = Guid.NewGuid(); // Primary key

    public Guid UserId { get; set; } // Foreign key to ApplicationUser

    public required string UserName { get; set;}

    public required string UserEmail { get; set;}

    public required string LastName { get; set; }

    public string? MiddleName { get; set; }

    public required string FirstName { get; set; }

    public required string PhoneNumber { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public required string Address { get; set; } = string.Empty;

    public Gender Gender { get; set; }

    public required string Country { get; set; }

    public required string MotherMaidenName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    

    [JsonIgnore]
    public ApplicationUser? User { get; set; } // Navigation property
}
