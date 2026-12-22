namespace MiniBank;

public class BankException : Exception
{
    public BankException(string message) : base(message) { }
}

public class InvalidAccountDataException : BankException
{
    public InvalidAccountDataException(string message) : base(message) { }
}

public class InvalidAmountException : BankException
{
    public InvalidAmountException(string message) : base(message) { }
}

public class InsufficientFundsException : BankException
{
    public InsufficientFundsException(string message) : base(message) { }
}

public class DepositLockedException : BankException
{
    public DepositLockedException(string message) : base(message) { }
}
