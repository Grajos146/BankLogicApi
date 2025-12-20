using System.ComponentModel.DataAnnotations;
using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.DTOs;

public class RegisterDto
{
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public required string LastName { get; set; }

    public required string UserName { get; set; }

    public required string EmailAddress { get; set; }

    // [EnumDataType(typeof(AccountType), ErrorMessage = "Invalid account type specified.")]
    // public AccountType AccountType { get; set; }

    public required string Password { get; set; }

    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public required string ConfirmPassword { get; set; }

    public required string PhoneNumber { get; set; }

    public DateOnly DateOfBirth { get; set; }
    public required Gender Gender { get; set; }
    public required string Address { get; set; }
    public required string Country { get; set; }
    public required string MotherMaidenName { get; set; }
}
