namespace BankAccountConsole;

public class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; }
    public override string AccountType => "Savings Account";

    public SavingsAccount(string accountNumber, string ownerName, string pin, decimal openingBalance, decimal interestRate)
        : base(accountNumber, ownerName, pin, openingBalance)
    {
        InterestRate = interestRate;
    }

    public decimal CalculateMonthlyInterest()
    {
        return Balance * InterestRate;
    }

    public override decimal CalculateMonthlyBenefitOrCost()
    {
        return CalculateMonthlyInterest();
    }
}