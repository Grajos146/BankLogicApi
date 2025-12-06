namespace BankApp.WebApi.Models.Entities;

public class Enum
{
    public enum AccountType
    {
        Savings = 1,
        Current = 2,
        FixedDeposit = 3,
    }
    
    public enum Gender
    {
        NotSpecified = 0,
        Male = 1,
        Female = 2,
        Other = 3,
    }
    
    public enum TransactionType
    {
        Deposit = 1,
        Withdrawal = 2,
        Transfer = 3,
    }

    public enum TransactionStatus
    {
        Pending = 1,
        Completed = 2,
        Failed = 3,
    }
}
