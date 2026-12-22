namespace MiniBank;

// Account -> CurrentAccount -> StudentAccount
public class StudentAccount : CurrentAccount
{
    public StudentAccount(Customer owner) : base(owner) { }

    public override string TypeName => "Student";

    protected override decimal OverdraftLimit => 0m;       protected override decimal MaxSingleWithdrawal => BankPolicy.StudentMaxSingleWithdrawal;

    public override decimal CalculateMonthlyFee() => 0m;
}
