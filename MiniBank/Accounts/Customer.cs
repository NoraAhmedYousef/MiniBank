namespace MiniBank;

public class Customer
{
    private static int _nextId = 1;

    private string _name = string.Empty;
    private readonly List<Account> _accounts = new();

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidAccountDataException("Customer name cannot be empty.");
            _name = value.Trim();
        }
    }

    public IReadOnlyList<Account> Accounts => _accounts;

    public Customer(string name)
    {
        Id = _nextId++;
        Name = name;
    }

    public decimal TotalBalance => _accounts.Sum(a => a.Balance);

    public Account FindAccount(int number)
    {
        return _accounts.FirstOrDefault(a => a.Number == number)
            ?? throw new InvalidAccountDataException($"Customer {Name} has no account #{number}.");
    }

    
    internal void AttachAccount(Account account) => _accounts.Add(account);

    internal void DetachAccount(Account account) => _accounts.Remove(account);

        internal void RestoreId(int id)
    {
        Id = id;
        if (id >= _nextId) _nextId = id + 1;
    }

    public override string ToString() =>
        $"Customer #{Id}: {Name} ({_accounts.Count} accounts, total {TotalBalance:F2})";
}
