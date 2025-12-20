using BankApp.WebApi.Models.Entities;
using FluentValidation;

namespace BankApp.WebApi.Validators;

public sealed class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.UserNameorEmail)
            .NotEmpty().WithMessage("Username or Email is required.");
        RuleFor(x => x.Password).NotEmpty();
    }
}
