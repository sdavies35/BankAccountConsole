namespace BankAccountConsole;

public interface IAccountAuditLogger
{
	void MarkForReview(string accountNumber);
}

public class AuditLogger : IAccountAuditLogger
{
	public void MarkForReview(string accountNumber)
	{
		Console.WriteLine($"{accountNumber} marked for review.");
	}
}
