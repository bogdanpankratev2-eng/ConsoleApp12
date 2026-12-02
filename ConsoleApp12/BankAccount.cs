
namespace BankAccountDemo.Models;

public class BankAccount
{
    public decimal Balance { get;private set; }

    public static double InterestRate { get; set; }

    public BankAccount(decimal initialBalance)
    {
        Balance = initialBalance;
    }

    public void ApplyInterest()
    {
        Balance += Balance * (decimal)InterestRate;
    }
    
}

