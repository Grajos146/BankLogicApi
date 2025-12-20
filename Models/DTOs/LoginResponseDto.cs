namespace BankApp.WebApi.Models.DTOs;

public class LoginResponseDto
{
    public string? UserNameorEmail { get; set; }

    public string? AccessToken { get; set; }

    public int ExpiresIn { get; set; }
}
