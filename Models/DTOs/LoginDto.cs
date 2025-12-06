namespace BankApp.WebApi.Models.DTOs;

public class LoginDto
{
    public required string UserNameorEmail { get; set; }

    public required string Password { get; set; }
}
