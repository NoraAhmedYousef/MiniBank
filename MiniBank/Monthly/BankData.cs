namespace MiniBank;

public class BankData
{
    public List<CustomerData> Customers { get; set; } = new();
    public List<TransactionData> Transactions { get; set; } = new();
}

public class CustomerData
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<AccountData> Accounts { get; set; } = new();
}

public class AccountData
{
    public string Type { get; set; } = string.Empty;
    public int Number { get; set; }
    public decimal Balance { get; set; }
    public DateTime? OpenedOn { get; set; }
    public int? TermMonths { get; set; }
}

public class TransactionData
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int AccountNumber { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public DateTime Timestamp { get; set; }
    public string Description { get; set; } = string.Empty;
}
