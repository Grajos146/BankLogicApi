using BankApp.WebApi.Models.DTOs;

namespace BankApp.WebApi.Services.Interface;

public interface IProfileServices
{
    Task<UserProfileDto> GetProfileAsync(Guid userId);
};
