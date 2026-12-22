namespace MiniBank;

public class FixedDeposit : Account, IInterestBearing
{
    private int _termMonths;

    public DateTime OpenedOn { get; }

    public int TermMonths
    {
        get => _termMonths;
        private set
        {
            if (value <= 0)
                throw new InvalidAccountDataException("Term must be at least 1 month.");
            _termMonths = value;
        }
    }

    public DateTime MaturityDate => OpenedOn.AddMonths(_termMonths);

    public FixedDeposit(Customer owner, DateTime openedOn, int termMonths) : base(owner)
    {
        OpenedOn = openedOn;
        TermMonths = termMonths;
    }

    public override string TypeName => "Fixed";

    public decimal AnnualRate => BankPolicy.FixedAnnualRate;

    public bool IsMatured(DateTime when) => when >= MaturityDate;

    public override decimal GetWithdrawLimit(DateTime when) =>
        IsMatured(when) ? Balance : 0m;

    public override void ValidateWithdrawal(decimal amount, DateTime when)
    {
        if (!IsMatured(when))
            throw new DepositLockedException(
                $"Fixed deposit #{Number} is locked until {MaturityDate:yyyy-MM-dd}.");
        base.ValidateWithdrawal(amount, when);
    }

        public decimal CalculateEarlyBreakPenalty() =>
        Math.Round(Balance * BankPolicy.FixedEarlyBreakPenaltyRate, 2);

    public override decimal CalculateMonthlyFee() => 0m;

    public decimal CalculateMonthlyInterest() =>
        Balance > 0 ? Math.Round(Balance * AnnualRate / 12m, 2) : 0m;

    public override string ToString() =>
        base.ToString() + $" | Matures: {MaturityDate:yyyy-MM-dd}";
}
