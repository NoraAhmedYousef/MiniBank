namespace MiniBank;

public class AlertManager
{
    private readonly List<string> _alerts = new();
    private readonly List<IAlertRule> _rules;
    private int _shown;

    public AlertManager(BankService service, IEnumerable<IAlertRule> rules)
    {
        _rules = rules.ToList();
        service.TransactionPosted += OnTransactionPosted;
    }

    public IReadOnlyList<string> All => _alerts;

    public IReadOnlyList<string> TakeNew()
    {
        var fresh = _alerts.Skip(_shown).ToList();
        _shown = _alerts.Count;
        return fresh;
    }

    private void OnTransactionPosted(Transaction transaction)
    {
        foreach (var rule in _rules)
        {
            string? message = rule.Check(transaction);
            if (message != null)
                _alerts.Add($"[{transaction.Timestamp:yyyy-MM-dd HH:mm}] {message}");
        }
    }
}
