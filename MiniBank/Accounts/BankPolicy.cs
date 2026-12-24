namespace MiniBank;


public static class BankPolicy
{
     public const decimal CurrentOverdraftLimit = 1000m;
    public const decimal CurrentMaxSingleWithdrawal = 5000m;
    public const decimal CurrentMonthlyFee = 10m;

   
    public const decimal StudentMaxSingleWithdrawal = 500m;

   
    public const decimal SavingsAnnualRate = 0.04m;
    public const decimal SavingsMaxSingleWithdrawal = 2000m;
    public const decimal SavingsMonthlyFee = 0m;

   
    public const decimal FixedAnnualRate = 0.07m;
    public const decimal FixedEarlyBreakPenaltyRate = 0.05m; 

 
    public const decimal LowBalanceLimit = 100m;
    public const decimal LargeTransferLimit = 10000m;

    public const string StaffUsername = "admin";
    public const string StaffPassword = "bank123";
}
