namespace MiniBank;

public class MonthAlreadyProcessedException : BankException
{
    public MonthAlreadyProcessedException(string message) : base(message) { }
}
