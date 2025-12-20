using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BankApp.WebApi.Models.DTOs;
using BankApp.WebApi.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace BankApp.WebApi.Services;

public class JwtService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public JwtService(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> Authenticate(LoginRequest request)
    {
        if (
            string.IsNullOrWhiteSpace(request.UserNameorEmail)
            || string.IsNullOrWhiteSpace(request.Password)
        )
            return null;

        var userAccount =
            await _userManager.FindByNameAsync(request.UserNameorEmail)
            ?? await _userManager.FindByEmailAsync(request.UserNameorEmail);

        if (
            userAccount == null
            || !await _userManager.CheckPasswordAsync(userAccount, request.Password)
        )
            return null;

        var issuer = _configuration["JwtConfig:Issuer"];
        var audience = _configuration["JwtConfig:Audience"];
        var key = _configuration["JwtConfig:Key"];

        if (string.IsNullOrEmpty(key))
            throw new InvalidOperationException("JwtConfig:Key is not configured.");

        var tokenValidityMins = _configuration.GetValue<int>("JwtConfig:TokenValidityMins");
        var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidityMins);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
                new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, userAccount.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, userAccount.Email ?? ""),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                }
            ),
            Expires = tokenExpiryTimeStamp,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Convert.FromBase64String(key)),
                SecurityAlgorithms.HmacSha512
            ),
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var accessToken = tokenHandler.WriteToken(securityToken);

        return new LoginResponseDto
        {
            AccessToken = accessToken,
            UserNameorEmail = request.UserNameorEmail,
            ExpiresIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.UtcNow).TotalSeconds,
        };
    }
}
