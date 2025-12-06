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
        var userEntity = account.User;

        return new UserAccountResponseDto
        {
            UserId = userEntity!.Id,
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
        var profile = profileEntity.User;
        
        return new UserProfileDto
        {
            ProfileId = profileEntity.ProfileId,
            UserId = profileEntity.UserId,
            Created = profileEntity.CreatedAt,
          
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            MiddleName = profile.MiddleName,
            UserName = profile.UserName,
            UserEmail = profile.Email,
            PhoneNumber = profile.PhoneNumber,
            DateOfBirth = profile.DateOfBirth,
            Address = profile.Address,
            Gender = profile.Gender,
            Country = profile.Country,
            MotherMaidenName = profile.MotherMaidenName,
        };
    }

    private static readonly Random _random = new Random();

    public static string CreateAccountNumber()
    {
        var accountNumber = string.Empty;

        for (int i = 0; i < 10; i++)
        {
            accountNumber += _random.Next(0, 10).ToString();
        }

        return accountNumber;
    }
    
}
