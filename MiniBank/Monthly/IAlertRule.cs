namespace MiniBank;

public interface IAlertRule
{
    string? Check(Transaction transaction);
}
