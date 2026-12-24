namespace MiniBank;

public class BankService
{
    private readonly List<Customer> _customers = new();

    public AuditLog Log { get; } = new();

    public IReadOnlyList<Customer> Customers => _customers;

    public event Action<Transaction>? TransactionPosted;

    public Customer AddCustomer(Customer customer)
    {
        if (customer == null)
            throw new TransactionFailedException("Customer cannot be null.");
        if (_customers.Any(c => c.Id == customer.Id))
            throw new TransactionFailedException($"Customer #{customer.Id} already exists.");

        _customers.Add(customer);
        return customer;
    }

    public Customer FindCustomer(int id) =>
        _customers.FirstOrDefault(c => c.Id == id)
        ?? throw new TransactionFailedException($"Customer #{id} was not found.");

    public Account FindAccount(int number) =>
        _customers.SelectMany(c => c.Accounts).FirstOrDefault(a => a.Number == number)
        ?? throw new TransactionFailedException($"Account #{number} was not found.");

    public Transaction Deposit(int accountNumber, decimal amount, DateTime when)
    {
        var account = FindAccount(accountNumber);
        account.ValidateDeposit(amount);
        return Post(account, amount, TransactionType.Deposit, "Cash deposit", when);
    }

    public Transaction Withdraw(int accountNumber, decimal amount, DateTime when)
    {
        var account = FindAccount(accountNumber);
        account.ValidateWithdrawal(amount, when);
        return Post(account, -amount, TransactionType.Withdrawal, "Cash withdrawal", when);
    }

    public void Transfer(int fromNumber, int toNumber, decimal amount, DateTime when)
    {
        if (fromNumber == toNumber)
            throw new TransactionFailedException("Cannot transfer to the same account.");

        var from = FindAccount(fromNumber);
        var to = FindAccount(toNumber);

        from.ValidateWithdrawal(amount, when);
        to.ValidateDeposit(amount);

        decimal fromBefore = from.Balance;
        decimal toBefore = to.Balance;

        try
        {
            from.ApplyChange(-amount);
            to.ApplyChange(amount);
        }
        catch (Exception ex)
        {
            from.ApplyChange(fromBefore - from.Balance);
            to.ApplyChange(toBefore - to.Balance);
            throw new TransactionFailedException($"Transfer failed and was rolled back: {ex.Message}");
        }

        Record(from, TransactionType.TransferOut, amount, fromBefore, $"Transfer to #{to.Number}", when);
        Record(to, TransactionType.TransferIn, amount, toBefore, $"Transfer from #{from.Number}", when);
    }

    public void CloseAccount(int accountNumber)
    {
        var account = FindAccount(accountNumber);
        if (account.Balance != 0)
            throw new TransactionFailedException(
                $"Account #{accountNumber} still holds {account.Balance:F2}. Withdraw the balance before closing.");
        account.Owner.DetachAccount(account);
    }

    internal Transaction Post(Account account, decimal signedAmount, TransactionType type, string description, DateTime when)
    {
        decimal before = account.Balance;
        account.ApplyChange(signedAmount);
        return Record(account, type, Math.Abs(signedAmount), before, description, when);
    }

    private Transaction Record(Account account, TransactionType type, decimal amount, decimal before, string description, DateTime when)
    {
        var transaction = new Transaction(type, amount, account.Number, before, account.Balance, when, description);
        Log.Add(transaction);
        TransactionPosted?.Invoke(transaction);
        return transaction;
    }
}
