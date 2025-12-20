using System.Globalization;
using BankApp.WebApi.Models.DTOs;
using BankApp.WebApi.Models.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PhoneNumbers;

namespace BankApp.WebApi.Validators;

public sealed class RegisterValidator : AbstractValidator<RegisterDto>
{
    private readonly UserManager<ApplicationUser> _userManager;

    private static readonly PhoneNumberUtil _phoneUtil = PhoneNumberUtil.GetInstance();

    public RegisterValidator(UserManager<ApplicationUser> _userManager)
    {
        this._userManager = _userManager;

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First  Name is required.")
            .Length(2, 50)
            .WithMessage("First Name must be between 2 and 50 characters.");

        RuleFor(x => x.MiddleName)
            .Length(2, 50)
            .WithMessage("Middle Name must be between 2 and 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last Name name is required.")
            .Length(2, 50)
            .WithMessage("Last Name must be between 2 and 50 characters.");

        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("Username is required.")
            .Length(2, 50)
            .WithMessage("Username must be between 2 and 50 characters.")
            .MustAsync(BeUniqueUsername)
            .WithMessage("This username is already taken by another user.");

        RuleFor(x => x.EmailAddress)
            .NotEmpty()
            .WithMessage("Email address is required.")
            .EmailAddress()
            .WithMessage("Email is invalid")
            .MustAsync(BeUniqueEmail)
            .WithMessage("A user with this email address already exists.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters.")
            .Matches(@"[A-Z]")
            .WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]")
            .WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"[0-9]")
            .WithMessage("Password must contain at least one number.")
            .Matches(@"[\!\?\*\.\@\#\$\&\+\=]")
            .WithMessage("Password must contain at least one special character (!?*.).");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required.")
            .MustAsync(BeUniquePhoneNumber)
            .WithMessage("Phone number in use by another user.");

        RuleFor(x => x)
            .Must(HaveValidPhoneForRegion)
            .WithName("PhoneNumber")
            .WithMessage(x => $"This phone number is not valid for {x.Country}");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .WithMessage("Date of Birth is Required")
            .Must(BeAtLeast18)
            .WithMessage("You must be at least 18 years old to open an account.");

        RuleFor(x => x.Gender).IsInEnum().WithMessage("Please select a valid gender option.");

        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("Residential address is required.")
            .MaximumLength(250);

        RuleFor(x => x.Country).NotEmpty().WithMessage("Country is required.");
    }

    private bool HaveValidPhoneForRegion(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PhoneNumber) || string.IsNullOrWhiteSpace(dto.Country))
            return false;

        try
        {
            var regionCode = GetIsoCodeFromCountryName(dto.Country);

            var numberProto = _phoneUtil.Parse(dto.PhoneNumber, dto.Country);
            return _phoneUtil.IsValidNumber(numberProto);
        }
        catch (NumberParseException)
        {
            return false;
        }
    }

    private string GetIsoCodeFromCountryName(string country)
    {
        var region = CultureInfo
            .GetCultures(CultureTypes.SpecificCultures)
            .Select(c => new RegionInfo(c.Name))
            .FirstOrDefault(r => r.EnglishName.Equals(country, StringComparison.OrdinalIgnoreCase));
        return region?.TwoLetterISORegionName ?? "ZZ";
    }

    private bool BeAtLeast18(DateOnly only)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var allowedAge = today.AddYears(-18);

        return only <= allowedAge;
    }

    private async Task<bool> BeUniquePhoneNumber(string phonenumber, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(phonenumber))
            return true;

        var check = !await _userManager.Users.AnyAsync(u => u.PhoneNumber == phonenumber, token);

        return check;
    }

    private async Task<bool> BeUniqueEmail(string email, CancellationToken token)
    {
        return !await _userManager.Users.AnyAsync(
            u => u.NormalizedEmail == _userManager.NormalizeEmail(email),
            token
        );
    }

    private async Task<bool> BeUniqueUsername(string username, CancellationToken token)
    {
        return !await _userManager.Users.AnyAsync(
            u => u.NormalizedUserName == _userManager.NormalizeName(username),
            token
        );
    }
}
