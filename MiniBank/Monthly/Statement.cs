namespace MiniBank;

public class Statement : IPrintable
{
    private readonly List<Transaction> _lines;

    public Account Account { get; }
    public int Year { get; }
    public int Month { get; }
    public decimal OpeningBalance { get; }
    public decimal ClosingBalance { get; }
    public IReadOnlyList<Transaction> Lines => _lines;

    public Statement(Account account, int year, int month, decimal openingBalance,
        decimal closingBalance, IEnumerable<Transaction> lines)
    {
        if (account == null)
            throw new InvalidAccountDataException("Statement needs an account.");
        if (month < 1 || month > 12)
            throw new InvalidAccountDataException("Month must be between 1 and 12.");

        Account = account;
        Year = year;
        Month = month;
        OpeningBalance = openingBalance;
        ClosingBalance = closingBalance;
        _lines = lines.ToList();
    }

    public void Print()
    {
        Console.WriteLine($"===== Statement: account #{Account.Number} ({Account.TypeName}) - {Account.Owner.Name} - {Year}-{Month:D2} =====");
        Console.WriteLine($"Opening balance: {OpeningBalance:F2}");
        foreach (var line in _lines)
            line.Print();
        Console.WriteLine($"Closing balance: {ClosingBalance:F2}");
        Console.WriteLine();
    }

    public override string ToString() =>
        $"Statement #{Account.Number} {Year}-{Month:D2}: {OpeningBalance:F2} -> {ClosingBalance:F2} ({_lines.Count} lines)";
}
