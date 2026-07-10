namespace BankAccountConsole;

public class BankEmployee
{
    private readonly IAccountAuditLogger _auditLogger;

    public BankEmployee(IAccountAuditLogger auditLogger)
    {
        _auditLogger = auditLogger;
    }

    public void FreezeCustomerAccount(BankAccount account)
    {
        account.FreezeAccount();
        _auditLogger.MarkForReview(account.AccountNumber);
    }
}