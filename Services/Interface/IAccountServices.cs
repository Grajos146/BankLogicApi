using BankApp.WebApi.Models.DTOs;

namespace BankApp.WebApi.Services.Interface;

public interface IAccountServices
{
    Task<BankAccountResponseDto> CreateAccountAsync(Guid userId, CreateAccountDto createAccountDto);

    Task<BankAccountResponseDto> GetUserByAccountIdAsync(Guid accountId);

    Task<IEnumerable<BankAccountResponseDto>> GetAccountsByUserIdAsync(Guid userId);
}
