using BankApp.WebApi.Models.DTOs;
using BankApp.WebApi.Models.Entities;

namespace BankApp.WebApi.Models.Mappings;

public static class Mapping
{
    public static BankAccount ToEntity(this CreateAccountDto dto, Guid userId)
    {
        return new BankAccount
        {
            AccountId = Guid.NewGuid(),
            UserId = userId,
            AccountType = dto.AccountType,
            AccountNumber = string.Empty,
            Balance = 0m,
        };
    }

    public static UserAccountResponseDto ToUserAccountResponseDto(this BankAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        var userEntity =
            account.User
            ?? throw new InvalidOperationException("User navigation property is not loaded.");

        return new UserAccountResponseDto
        {
            UserId = userEntity.Id,
            FirstName = userEntity.FirstName,
            MiddleName = userEntity.MiddleName ?? string.Empty,
            LastName = userEntity.LastName,
            DateOfBirth = userEntity.DateOfBirth,
            Gender = userEntity.Gender,
            Address = userEntity.Address,
            Country = userEntity.Country,
            MotherMaidenName = userEntity.MotherMaidenName,
        };
    }

    public static BankAccountResponseDto ToBankAccountDto(this BankAccount createdAccountProfile)
    {
        var userInfo = createdAccountProfile.ToUserAccountResponseDto();

        return new BankAccountResponseDto
        {
            AccountId = createdAccountProfile.AccountId,
            AccountNumber = createdAccountProfile.AccountNumber,
            AccountType = createdAccountProfile.AccountType,
            Balance = createdAccountProfile.Balance,
            CreatedAt = createdAccountProfile.CreatedAt,
            UserInfo = userInfo,
        };
    }

    public static UserProfileDto ToUserProfileDto(this UserProfile profileEntity)
    {
        ArgumentNullException.ThrowIfNull(profileEntity);
        var user =
            profileEntity.User
            ?? throw new InvalidOperationException("User navigation property is not loaded.");

        return new UserProfileDto
        {
            ProfileId = profileEntity.ProfileId,
            UserId = profileEntity.UserId,
            Created = profileEntity.CreatedAt,
            FirstName = user.FirstName,
            LastName = user.LastName,
            MiddleName = user.MiddleName,
            UserName = user.UserName,
            UserEmail = user.Email,
            PhoneNumber = user.PhoneNumber,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address,
            Gender = user.Gender,
            Country = user.Country,
            MotherMaidenName = user.MotherMaidenName,
        };
    }

    public static ProfilesDto ToProfilesDto(this UserProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var user =
            profile.User
            ?? throw new InvalidOperationException("User navigation property is not loaded.");

        return new ProfilesDto
        {
            UserId = profile.UserId,
            UserName = user.UserName,
            UserEmail = user.Email,
        };
    }

    public static UpdateProfileDto ToUpdateProfileDto(this UserProfile profileEntity)
    {
        ArgumentNullException.ThrowIfNull(profileEntity);
        var user =
            profileEntity.User
            ?? throw new InvalidOperationException("User navigation property is not loaded.");

        return new UpdateProfileDto
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            MiddleName = user.MiddleName,
            UserName = user.UserName,
            UserEmail = user.Email,
            PhoneNumber = user.PhoneNumber,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address,
            Gender = user.Gender,
            Country = user.Country,
            MotherMaidenName = user.MotherMaidenName,
            Updated = profileEntity.UpdatedAt,
        };
    }

    private static readonly Random _random = new();

    public static string CreateAccountNumber()
    {
        const int length = 10;
        System.Text.StringBuilder accountNumberBuilder = new(length);

        for (int i = 0; i < length; i++)
        {
            accountNumberBuilder.Append(_random.Next(0, 10));
        }

        return accountNumberBuilder.ToString();
    }
}
