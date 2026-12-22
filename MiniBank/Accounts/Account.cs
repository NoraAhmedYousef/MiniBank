namespace MiniBank;

public abstract class Account
{
    private static int _nextNumber = 1000;
    private decimal _balance;

    public int Number { get; private set; }
    public Customer Owner { get; }

    public decimal Balance => _balance;

    public abstract string TypeName { get; }

    protected Account(Customer owner)
    {
        Owner = owner ?? throw new InvalidAccountDataException("Account must have an owner.");
        Number = _nextNumber++;
        owner.AttachAccount(this);
    }

   
    public abstract decimal GetWithdrawLimit(DateTime when);
    public abstract decimal CalculateMonthlyFee();

    public virtual void ValidateDeposit(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidAmountException("Deposit amount must be greater than zero.");
    }

    public virtual void ValidateWithdrawal(decimal amount, DateTime when)
    {
        if (amount <= 0)
            throw new InvalidAmountException("Withdrawal amount must be greater than zero.");

        decimal limit = GetWithdrawLimit(when);
        if (amount > limit)
            throw new InsufficientFundsException(
                $"Cannot withdraw {amount:F2} from account #{Number}. Maximum allowed now: {limit:F2}.");
    }

   
    internal void ApplyChange(decimal amount)
    {
        _balance += amount;
    }

    
    internal void Restore(int number, decimal balance)
    {
        Number = number;
        _balance = balance;
        if (number >= _nextNumber) _nextNumber = number + 1;
    }

    public override string ToString() =>
        $"[{TypeName}] #{Number} | Owner: {Owner.Name} | Balance: {_balance:F2}";
}
