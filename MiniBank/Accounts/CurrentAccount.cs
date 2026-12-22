namespace MiniBank;

public class CurrentAccount : Account
{
    public CurrentAccount(Customer owner) : base(owner) { }

    public override string TypeName => "Current";

        protected virtual decimal OverdraftLimit => BankPolicy.CurrentOverdraftLimit;
    protected virtual decimal MaxSingleWithdrawal => BankPolicy.CurrentMaxSingleWithdrawal;

    public override decimal GetWithdrawLimit(DateTime when)
    {
        decimal available = Balance + OverdraftLimit;   
        return Math.Max(0m, Math.Min(available, MaxSingleWithdrawal));
    }

    public override decimal CalculateMonthlyFee() => BankPolicy.CurrentMonthlyFee;
}
