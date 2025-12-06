using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.DTOs;

public class UserAccountResponseDto
{
    public Guid UserId { get; set; }

    //Properties from ApplicationUser
    public required string FirstName { get; set; }
    public required string MiddleName { get; set; }
    public required string LastName { get; set; }

    //Properties from UserProfile
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public required string Address { get; set; }
    public required string Country { get; set; }
    public required string MotherMaidenName { get; set; }
}
