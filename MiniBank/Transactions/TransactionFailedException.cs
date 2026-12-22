namespace MiniBank;

public class TransactionFailedException : BankException
{
    public TransactionFailedException(string message) : base(message) { }
}
