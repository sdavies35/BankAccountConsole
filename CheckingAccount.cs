
namespace BankAccountConsole;

public class CheckingAccount : BankAccount, IMonthlyAdjustableAccount
{
    public override string AccountType => "Checking Account";

    public CheckingAccount(string accountNumber, string ownerName, string pin, decimal openingBalance)
        : base(accountNumber, ownerName, pin, openingBalance)
    {
    }

    public void ApplyMonthlyAdjustment()
    {
        ApplyFee(10);
    }

    public override decimal CalculateMonthlyBenefitOrCost()
    {
        return -10;
    }
}