namespace MiniBank;

public class MonthEndProcessor
{
    private readonly BankService _service;

    public MonthEndProcessor(BankService service)
    {
        _service = service;
    }

    public List<Statement> Run(int year, int month)
    {
        if (month < 1 || month > 12 || year < 2000)
            throw new InvalidAccountDataException("Invalid year or month.");

        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1).AddTicks(-1);

        bool alreadyProcessed = _service.Log.Entries.Any(t =>
            (t.Type == TransactionType.Interest || t.Type == TransactionType.Fee)
            && t.Timestamp >= start && t.Timestamp <= end);

        if (alreadyProcessed)
            throw new MonthAlreadyProcessedException($"Month {year}-{month:D2} was already processed.");

        foreach (var customer in _service.Customers)
        {
            foreach (var account in customer.Accounts)
            {
                if (account is IInterestBearing interestAccount)
                {
                    decimal interest = interestAccount.CalculateMonthlyInterest();
                    if (interest > 0)
                        _service.Post(account, interest, TransactionType.Interest, "Monthly interest", end);
                }

                decimal fee = account.CalculateMonthlyFee();
                if (fee > 0)
                    _service.Post(account, -fee, TransactionType.Fee, "Monthly fee", end);
            }
        }

        var statements = new List<Statement>();
        foreach (var customer in _service.Customers)
            foreach (var account in customer.Accounts)
                statements.Add(BuildStatement(account, year, month, start, end));

        return statements;
    }

    private Statement BuildStatement(Account account, int year, int month, DateTime start, DateTime end)
    {
        var all = _service.Log.ForAccount(account.Number)
            .OrderBy(t => t.Timestamp)
            .ThenBy(t => t.Id)
            .ToList();

        var before = all.Where(t => t.Timestamp < start).LastOrDefault();
        decimal opening = before?.BalanceAfter ?? 0m;

        var lines = all.Where(t => t.Timestamp >= start && t.Timestamp <= end).ToList();
        decimal closing = lines.Count > 0 ? lines[lines.Count - 1].BalanceAfter : opening;

        return new Statement(account, year, month, opening, closing, lines);
    }
}
