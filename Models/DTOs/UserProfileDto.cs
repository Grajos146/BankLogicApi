using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.DTOs;

public class UserProfileDto
{
    public Guid ProfileId { get; set; }

    public Guid UserId { get; set; }

    public required string LastName { get; set; }

    public string? MiddleName { get; set; }

    public required string FirstName { get; set; }
    public required string UserName { get; set; }

    public required string UserEmail { get; set; }

    public required string PhoneNumber { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public required string Address { get; set; } = string.Empty;

    public required Gender Gender { get; set; }

    public required string Country { get; set; }

    public required string MotherMaidenName { get; set; }

    public DateTime Created { get; set; } = DateTime.Now;
}

public class ProfilesDto
{
    public Guid UserId { get; set; }

    public required string UserName { get; set; }

    public required string UserEmail { get; set; }
}

public class UpdateProfileDto
{
    public string? LastName { get; set; }

    public string? MiddleName { get; set; }

    public string? FirstName { get; set; }
    public string? UserName { get; set; }

    public string? UserEmail { get; set; }

    public string? PhoneNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Address { get; set; }

    public Gender? Gender { get; set; }

    public string? Country { get; set; }

    public string? MotherMaidenName { get; set; }

    public DateTime Updated { get; set; } = DateTime.Now;
}
