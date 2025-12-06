using BankApp.WebApi.Data;
using BankApp.WebApi.Models.DTOs;
using BankApp.WebApi.Models.Mappings;
using BankApp.WebApi.Services.Interface;
using Microsoft.EntityFrameworkCore;
using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Services;

public class AccountServices : IAccountServices
{
    private readonly ApplicationDbContext _context;

    public AccountServices(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task<bool> AccountExistsAsync(Guid userId, AccountType accountType)
    {
        return await _context.BankAccounts.AnyAsync(a =>
            a.UserId == userId && a.AccountType == accountType
        );
    }

    public async Task<BankAccountResponseDto> CreateAccountAsync(
        Guid userId,
        CreateAccountDto createAccountDto
    )
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);

        if (!userExists)
            throw new InvalidOperationException($"User with ID {userId} does not exist.");

        if (string.IsNullOrEmpty(userId.ToString()))
            throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

        var accountType = createAccountDto.AccountType;

        if (await AccountExistsAsync(userId, accountType))
            throw new InvalidOperationException(
                $"An account of type {accountType} already exists for this user."
            );

        var newAccount = createAccountDto.ToEntity(userId);

        string accountNumber;

        do
        {
            accountNumber = Mapping.CreateAccountNumber();
        } while (await _context.BankAccounts.AnyAsync(a => a.AccountNumber == accountNumber));

        newAccount.AccountNumber = accountNumber;

        _context.BankAccounts.Add(newAccount);
        await _context.SaveChangesAsync();

        var createdAccountProfile = await _context
            .BankAccounts.Include(a => a.User)
            // .ThenInclude(u => u!.UserProfile)
            .SingleOrDefaultAsync(a => a.AccountId == newAccount.AccountId);

        if (createdAccountProfile == null)
        {
            throw new InvalidOperationException("Failed to retrieve the created account.");
        }

        return createdAccountProfile.ToBankAccountDto();
    }

    public async Task<BankAccountResponseDto> GetUserByAccountIdAsync(Guid accountId)
    {
        var account = await _context
            .BankAccounts.Include(a => a.User)
            // .ThenInclude(u => u!.UserProfile)
            .SingleOrDefaultAsync(a => a.AccountId == accountId);

        if (account == null)
        {
            throw new InvalidOperationException($"No account found with ID {accountId}.");
        }

        return account.ToBankAccountDto();
    }

    public async Task<IEnumerable<BankAccountResponseDto>> GetAccountsByUserIdAsync(Guid userId)
    {
        var accounts = await _context
            .BankAccounts.Where(a => a.UserId == userId)
            .Include(a => a.User)
            // .ThenInclude(u => u!.UserProfile)
            .ToListAsync();

        if (!accounts.Any())
        {
            return Enumerable.Empty<BankAccountResponseDto>();
        }

        return accounts.Select(a => a.ToBankAccountDto()).ToList();
    }
}
