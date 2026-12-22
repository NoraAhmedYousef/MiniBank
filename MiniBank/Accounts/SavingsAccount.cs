namespace MiniBank;

public class SavingsAccount : Account, IInterestBearing
{
    public SavingsAccount(Customer owner) : base(owner) { }

    public override string TypeName => "Savings";

    public decimal AnnualRate => BankPolicy.SavingsAnnualRate;

    public override decimal GetWithdrawLimit(DateTime when) =>
        Math.Max(0m, Math.Min(Balance, BankPolicy.SavingsMaxSingleWithdrawal));

    public override decimal CalculateMonthlyFee() => BankPolicy.SavingsMonthlyFee;

    public decimal CalculateMonthlyInterest() =>
        Balance > 0 ? Math.Round(Balance * AnnualRate / 12m, 2) : 0m;
}
