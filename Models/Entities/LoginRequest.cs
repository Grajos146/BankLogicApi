namespace BankApp.WebApi.Models.Entities;

public class LoginRequest
{
    public string? UserNameorEmail { get; set; }
    public string? Password { get; set; }
}
