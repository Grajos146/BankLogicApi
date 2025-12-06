using static BankApp.WebApi.Models.Entities.Enum;

namespace BankApp.WebApi.Models.DTOs;

public class CreateAccountDto
{
    public AccountType AccountType { get; set; }
}
