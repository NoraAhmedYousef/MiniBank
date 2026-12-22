namespace MiniBank;

public class LargeTransferAlert : IAlertRule
{
    public string? Check(Transaction transaction)
    {
        if (transaction.Type == TransactionType.TransferOut && transaction.Amount >= BankPolicy.LargeTransferLimit)
            return $"LARGE TRANSFER: {transaction.Amount:F2} from account #{transaction.AccountNumber}";
        return null;
    }
}
