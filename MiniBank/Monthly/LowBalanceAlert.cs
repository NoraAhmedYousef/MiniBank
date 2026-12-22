namespace MiniBank;

public class LowBalanceAlert : IAlertRule
{
    public string? Check(Transaction transaction)
    {
        bool decreased = transaction.BalanceAfter < transaction.BalanceBefore;
        if (decreased && transaction.BalanceAfter < BankPolicy.LowBalanceLimit)
            return $"LOW BALANCE: account #{transaction.AccountNumber} dropped to {transaction.BalanceAfter:F2}";
        return null;
    }
}
