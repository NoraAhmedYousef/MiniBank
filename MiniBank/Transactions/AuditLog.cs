namespace MiniBank;

public class AuditLog
{
    private readonly List<Transaction> _entries = new();

    public IReadOnlyList<Transaction> Entries => _entries;

    internal void Add(Transaction transaction) => _entries.Add(transaction);

    internal void Restore(IEnumerable<Transaction> entries) => _entries.AddRange(entries);

    public IEnumerable<Transaction> ForAccount(int accountNumber) =>
        _entries.Where(t => t.AccountNumber == accountNumber);

    public void Print()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("No transactions yet.");
            return;
        }

        foreach (var transaction in _entries)
            transaction.Print();
    }

    public void PrintForAccount(int accountNumber)
    {
        var list = ForAccount(accountNumber).ToList();
        if (list.Count == 0)
        {
            Console.WriteLine($"No transactions for account #{accountNumber}.");
            return;
        }

        foreach (var transaction in list)
            transaction.Print();
    }
}
