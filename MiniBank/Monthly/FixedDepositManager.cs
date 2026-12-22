namespace MiniBank;

public class FixedDepositManager
{
    private readonly BankService _service;

    public FixedDepositManager(BankService service)
    {
        _service = service;
    }

    public decimal BreakEarly(int accountNumber, DateTime when)
    {
        var account = _service.FindAccount(accountNumber);

        if (account is not FixedDeposit deposit)
            throw new InvalidAccountDataException($"Account #{accountNumber} is not a fixed deposit.");
        if (deposit.Balance <= 0)
            throw new InvalidAmountException("Fixed deposit is empty.");

        decimal penalty = deposit.IsMatured(when) ? 0m : deposit.CalculateEarlyBreakPenalty();
        if (penalty > 0)
            _service.Post(deposit, -penalty, TransactionType.Penalty, "Early break penalty", when);

        decimal payout = deposit.Balance;
        if (payout > 0)
            _service.Post(deposit, -payout, TransactionType.Withdrawal, "Fixed deposit closed", when);

        return payout;
    }
}
