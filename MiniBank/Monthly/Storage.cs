using System.Text.Json;

namespace MiniBank;

public static class Storage
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static void Save(BankService service, string path)
    {
        var data = new BankData();

        foreach (var customer in service.Customers)
        {
            var customerData = new CustomerData { Id = customer.Id, Name = customer.Name };

            foreach (var account in customer.Accounts)
            {
                var accountData = new AccountData
                {
                    Type = account.TypeName,
                    Number = account.Number,
                    Balance = account.Balance
                };

                if (account is FixedDeposit deposit)
                {
                    accountData.OpenedOn = deposit.OpenedOn;
                    accountData.TermMonths = deposit.TermMonths;
                }

                customerData.Accounts.Add(accountData);
            }

            data.Customers.Add(customerData);
        }

        foreach (var t in service.Log.Entries)
        {
            data.Transactions.Add(new TransactionData
            {
                Id = t.Id,
                Type = t.Type.ToString(),
                Amount = t.Amount,
                AccountNumber = t.AccountNumber,
                BalanceBefore = t.BalanceBefore,
                BalanceAfter = t.BalanceAfter,
                Timestamp = t.Timestamp,
                Description = t.Description
            });
        }

        File.WriteAllText(path, JsonSerializer.Serialize(data, Options));
    }

    public static BankService Load(string path)
    {
        var service = new BankService();

        if (!File.Exists(path))
            return service;

        BankData? data;
        try
        {
            data = JsonSerializer.Deserialize<BankData>(File.ReadAllText(path));
        }
        catch (JsonException)
        {
            throw new BankException("The data file is corrupted.");
        }

        if (data == null)
            throw new BankException("The data file is empty or invalid.");

        foreach (var customerData in data.Customers)
        {
            var customer = new Customer(customerData.Name);
            customer.RestoreId(customerData.Id);

            foreach (var accountData in customerData.Accounts)
            {
                Account account = accountData.Type switch
                {
                    "Current" => new CurrentAccount(customer),
                    "Student" => new StudentAccount(customer),
                    "Savings" => new SavingsAccount(customer),
                    "Fixed" => new FixedDeposit(customer,
                        accountData.OpenedOn ?? throw new BankException("Fixed deposit is missing its open date."),
                        accountData.TermMonths ?? throw new BankException("Fixed deposit is missing its term.")),
                    _ => throw new BankException($"Unknown account type: {accountData.Type}")
                };

                account.Restore(accountData.Number, accountData.Balance);
            }

            service.AddCustomer(customer);
        }

        var transactions = new List<Transaction>();
        foreach (var t in data.Transactions)
        {
            if (!Enum.TryParse<TransactionType>(t.Type, out var type))
                throw new BankException($"Unknown transaction type: {t.Type}");

            transactions.Add(Transaction.Restore(t.Id, type, t.Amount, t.AccountNumber,
                t.BalanceBefore, t.BalanceAfter, t.Timestamp, t.Description));
        }

        service.Log.Restore(transactions);
        return service;
    }
}
