namespace MiniBank;

public class Transaction : IPrintable
{
    private static int _nextId = 1;

    public int Id { get; }
    public TransactionType Type { get; }
    public decimal Amount { get; }
    public int AccountNumber { get; }
    public decimal BalanceBefore { get; }
    public decimal BalanceAfter { get; }
    public DateTime Timestamp { get; }
    public string Description { get; }

    public Transaction(TransactionType type, decimal amount, int accountNumber,
        decimal balanceBefore, decimal balanceAfter, DateTime timestamp, string description)
        : this(_nextId++, type, amount, accountNumber, balanceBefore, balanceAfter, timestamp, description)
    {
    }

    private Transaction(int id, TransactionType type, decimal amount, int accountNumber,
        decimal balanceBefore, decimal balanceAfter, DateTime timestamp, string description)
    {
        if (amount <= 0)
            throw new InvalidAmountException("Transaction amount must be greater than zero.");
        if (accountNumber <= 0)
            throw new TransactionFailedException("Transaction must refer to a valid account.");

        Id = id;
        Type = type;
        Amount = amount;
        AccountNumber = accountNumber;
        BalanceBefore = balanceBefore;
        BalanceAfter = balanceAfter;
        Timestamp = timestamp;
        Description = description ?? string.Empty;
    }

    internal static Transaction Restore(int id, TransactionType type, decimal amount, int accountNumber,
        decimal balanceBefore, decimal balanceAfter, DateTime timestamp, string description)
    {
        var transaction = new Transaction(id, type, amount, accountNumber, balanceBefore, balanceAfter, timestamp, description);
        if (id >= _nextId) _nextId = id + 1;
        return transaction;
    }

    public void Print() => Console.WriteLine(ToString());

    public override string ToString() =>
        $"#{Id} {Timestamp:yyyy-MM-dd HH:mm} {Type,-11} acct #{AccountNumber} {Amount,10:F2} ({BalanceBefore:F2} -> {BalanceAfter:F2}) {Description}";
}
