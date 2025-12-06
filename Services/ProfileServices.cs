using BankApp.WebApi.Data;
using BankApp.WebApi.Models.DTOs;
using BankApp.WebApi.Models.Mappings;
using BankApp.WebApi.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace BankApp.WebApi.Services;

public class ProfileServices : IProfileServices
{
    private readonly ApplicationDbContext _context;

    public ProfileServices(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> UserExistsAsync(Guid userId)
    {
        return await _context.UserProfiles.AnyAsync(p => p.UserId == userId);
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId)
    {
        var userProfile = await _context
            .UserProfiles.Where(u => u.UserId == userId)
            .Include(u => u.User)
            .SingleOrDefaultAsync();

        if (userProfile == null)
        {
            throw new InvalidOperationException($"User with ID {userId} not found.");
        }

        return userProfile.ToUserProfileDto();
    }
}
