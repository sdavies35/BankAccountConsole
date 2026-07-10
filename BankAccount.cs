namespace BankAccountConsole;

public abstract class BankAccount
{
    private decimal _balance;
    private readonly string _pin;

    public string AccountNumber { get; }
    public string OwnerName { get; }
    public abstract string AccountType { get; }

    protected decimal Balance => _balance;

    internal bool IsFrozen { get; private set; }

    protected BankAccount(string accountNumber, string ownerName, string pin, decimal openingBalance)
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        _pin = pin;
        _balance = openingBalance;
    }

    public decimal GetBalance()
    {
        return _balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be greater than zero.");

        _balance += amount;
    }

    public bool Withdraw(decimal amount, string pin)
    {
        if (IsFrozen)
            return false;

        if (!ValidatePin(pin))
            return false;

        if (amount <= 0 || amount > _balance)
            return false;

        _balance -= amount;
        return true;
    }

    private bool ValidatePin(string pin)
    {
        return _pin == pin;
    }

    protected void ApplyFee(decimal amount)
    {
        if (amount > 0 && amount <= _balance)
            _balance -= amount;
    }

    internal void FreezeAccount()
    {
        IsFrozen = true;
    }

    public abstract decimal CalculateMonthlyBenefitOrCost();
}