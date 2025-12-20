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

    public async Task<IEnumerable<ProfilesDto>> GetProfilesAsync()
    {
        var profiles = await _context
            .UserProfiles.Include(p => p.User)
            .Select(p => p.ToProfilesDto())
            .ToListAsync();

        return profiles;
    }

    public async Task<UpdateProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto updateDto)
    {
        var profile = await _context.UserProfiles
            .Include(u => u.User)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (profile?.User == null)
        {
            throw new InvalidOperationException($"Profile for user ID {userId} not found.");
        }

        var user = profile.User;

        user.FirstName = updateDto.FirstName ?? user.FirstName;
        user.LastName = updateDto.LastName ?? user.LastName;
        user.MiddleName = updateDto.MiddleName ?? user.MiddleName;
        
        if (!string.IsNullOrEmpty(updateDto.UserName))
        {
            user.UserName = updateDto.UserName;
            user.NormalizedUserName = updateDto.UserName.ToUpperInvariant();
        }
        if (!string.IsNullOrEmpty(updateDto.UserEmail))
        {
            user.Email = updateDto.UserEmail;
            user.NormalizedEmail = updateDto.UserEmail.ToUpperInvariant();
        }

        user.PhoneNumber = updateDto.PhoneNumber ?? user.PhoneNumber;
        user.DateOfBirth = updateDto.DateOfBirth ?? user.DateOfBirth;
        user.Address = updateDto.Address ?? user.Address;
        user.Gender = updateDto.Gender ?? user.Gender;
        user.Country = updateDto.Country ?? user.Country;
        user.MotherMaidenName = updateDto.MotherMaidenName ?? user.MotherMaidenName;
        user.UpdatedAt = DateTime.UtcNow;

        profile.FirstName = updateDto.FirstName ?? profile.FirstName;
        profile.LastName = updateDto.LastName ?? profile.LastName;
        profile.MiddleName = updateDto.MiddleName ?? profile.MiddleName;
        profile.UserName = updateDto.UserName ?? profile.UserName;
        profile.UserEmail = updateDto.UserEmail ?? profile.UserEmail;
        profile.PhoneNumber = updateDto.PhoneNumber ?? profile.PhoneNumber;
        profile.DateOfBirth = updateDto.DateOfBirth ?? profile.DateOfBirth;
        profile.Address = updateDto.Address ?? profile.Address;
        profile.Gender = updateDto.Gender ?? profile.Gender;
        profile.Country = updateDto.Country ?? profile.Country;
        profile.MotherMaidenName = updateDto.MotherMaidenName ?? profile.MotherMaidenName;

        profile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return profile.ToUpdateProfileDto();
    }
}