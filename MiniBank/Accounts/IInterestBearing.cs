namespace MiniBank;

public interface IInterestBearing
{
    decimal AnnualRate { get; }
    decimal CalculateMonthlyInterest();
}
