using System.Globalization;

namespace MiniBank;

public class Menu
{
    private readonly BankService _service;
    private readonly AlertManager _alerts;
    private readonly MonthEndProcessor _monthEnd;
    private readonly FixedDepositManager _deposits;
    private readonly string _path;

 private static readonly string[] MenuOptions =
    {
        "1) Add customer",
        "2) Open account",
        "3) Deposit",
        "4) Withdraw",
        "5) Transfer",
        "6) List customers and accounts",
        "7) Print audit log",
        "8) Print audit log for one account",
        "9) Break fixed deposit",
        "10) Run month-end",
        "11) Show all alerts",
        "12) Close account",
        "0) Exit",
    };

  
    private static string ReadMenuChoice()
    {
        
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
            return Prompt("Choose");

        int top = Console.CursorTop - MenuOptions.Length;

        ConsoleColor bg = Console.BackgroundColor;
        ConsoleColor fg = Console.ForegroundColor;
        Console.CursorVisible = false;

        int width = Math.Max(1, Console.WindowWidth - 1);
        int sel = 0;

        void Paint(int index, bool selected)
        {
            Console.SetCursorPosition(0, top + index);
            Console.BackgroundColor = selected ? fg : bg;
            Console.ForegroundColor = selected ? bg : fg;
            Console.Write(MenuOptions[index].PadRight(width));
        }

        string Finish()
        {
            string choice = sel == MenuOptions.Length - 1 ? "0" : (sel + 1).ToString();

            
            Console.BackgroundColor = bg;
            Console.ForegroundColor = fg;
            Console.SetCursorPosition("Choose: ".Length, top + MenuOptions.Length);
            Console.Write(choice);
            Console.WriteLine();
            Console.CursorVisible = true;
            return choice;
        }

        for (int i = 0; i < MenuOptions.Length; i++)
            Paint(i, i == sel);
        Console.SetCursorPosition(0, top + sel);

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            int next = sel;

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:   next = (sel + MenuOptions.Length - 1) % MenuOptions.Length; break;
                case ConsoleKey.DownArrow: next = (sel + 1) % MenuOptions.Length; break;
                case ConsoleKey.Home:      next = 0; break;
                case ConsoleKey.End:       next = MenuOptions.Length - 1; break;
                case ConsoleKey.Enter:     return Finish();
                case ConsoleKey.Escape:    sel = MenuOptions.Length - 1; return Finish(); 
            }

            if (next == sel) continue;

            Paint(sel, false);
            Paint(next, true);
            sel = next;
            Console.SetCursorPosition(0, top + sel);
        }
    }
    public Menu(BankService service, string path)
    {
        _service = service;
        _path = path;
        _alerts = new AlertManager(service, new List<IAlertRule> { new LowBalanceAlert(), new LargeTransferAlert() });
        _monthEnd = new MonthEndProcessor(service);
        _deposits = new FixedDepositManager(service);
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            PrintMenu();
            string choice = ReadMenuChoice();

            try
            {
                running = Handle(choice);
                Storage.Save(_service, _path);
            }
            catch (BankException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            foreach (var alert in _alerts.TakeNew())
                Console.WriteLine($"!! {alert}");
        }

        Console.WriteLine("Goodbye.");
    }

    private bool Handle(string choice)
    {
        switch (choice)
        {
            case "1": AddCustomer(); break;
            case "2": OpenAccount(); break;
            case "3": Deposit(); break;
            case "4": Withdraw(); break;
            case "5": Transfer(); break;
            case "6": ListCustomers(); break;
            case "7": _service.Log.Print(); break;
            case "8": _service.Log.PrintForAccount(ReadInt("Account number")); break;
            case "9": BreakFixedDeposit(); break;
            case "10": RunMonthEnd(); break;
            case "11": ShowAllAlerts(); break;
            case "12": CloseAccount(); break;
            case "0": return false;
            default: throw new InvalidAccountDataException("Unknown menu option.");
        }

        return true;
    }

    private void AddCustomer()
    {
        var customer = _service.AddCustomer(new Customer(Prompt("Customer name")));
        Console.WriteLine($"Created: {customer}");
    }

    private void OpenAccount()
    {
        var customer = _service.FindCustomer(ReadInt("Customer id"));

        Console.WriteLine("1) Current  2) Student  3) Savings  4) Fixed deposit");
        string type = Prompt("Account type");

        Account account = type switch
        {
            "1" => new CurrentAccount(customer),
            "2" => new StudentAccount(customer),
            "3" => new SavingsAccount(customer),
            "4" => new FixedDeposit(customer, DateTime.Now, ReadInt("Term in months")),
            _ => throw new InvalidAccountDataException("Unknown account type.")
        };

        decimal initial = ReadDecimal("Initial deposit (0 to skip)");
        if (initial > 0)
            _service.Deposit(account.Number, initial, DateTime.Now);

        Console.WriteLine($"Opened: {account}");
    }

    private void Deposit()
    {
        var transaction = _service.Deposit(ReadInt("Account number"), ReadDecimal("Amount"), DateTime.Now);
        Console.WriteLine(transaction);
    }

    private void Withdraw()
    {
        var transaction = _service.Withdraw(ReadInt("Account number"), ReadDecimal("Amount"), DateTime.Now);
        Console.WriteLine(transaction);
    }

    private void Transfer()
    {
        int from = ReadInt("From account");
        int to = ReadInt("To account");
        decimal amount = ReadDecimal("Amount");
        _service.Transfer(from, to, amount, DateTime.Now);
        Console.WriteLine("Transfer completed.");
    }

    private void ListCustomers()
    {
        if (_service.Customers.Count == 0)
        {
            Console.WriteLine("No customers yet.");
            return;
        }

        foreach (var customer in _service.Customers)
        {
            Console.WriteLine(customer);
            foreach (var account in customer.Accounts)
                Console.WriteLine($"   {account}");
        }
    }

    private void BreakFixedDeposit()
    {
        decimal payout = _deposits.BreakEarly(ReadInt("Fixed deposit number"), DateTime.Now);
        Console.WriteLine($"Deposit closed. Paid out: {payout:F2}");
    }

    private void CloseAccount()
    {
        int number = ReadInt("Account number");
        _service.CloseAccount(number);
        Console.WriteLine($"Account #{number} closed.");
    }

    private void RunMonthEnd()
    {
        int year = ReadInt("Year");
        int month = ReadInt("Month (1-12)");

        foreach (var statement in _monthEnd.Run(year, month))
            statement.Print();
    }

    private void ShowAllAlerts()
    {
        if (_alerts.All.Count == 0)
        {
            Console.WriteLine("No alerts.");
            return;
        }

        foreach (var alert in _alerts.All)
            Console.WriteLine(alert);
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== Mini Bank =====");
        Console.WriteLine("1) Add customer");
        Console.WriteLine("2) Open account");
        Console.WriteLine("3) Deposit");
        Console.WriteLine("4) Withdraw");
        Console.WriteLine("5) Transfer");
        Console.WriteLine("6) List customers and accounts");
        Console.WriteLine("7) Print audit log");
        Console.WriteLine("8) Print audit log for one account");
        Console.WriteLine("9) Break fixed deposit");
        Console.WriteLine("10) Run month-end");
        Console.WriteLine("11) Show all alerts");
        Console.WriteLine("12) Close account");
        Console.WriteLine("0) Exit");
    }

    private static string Prompt(string text)
    {
        Console.Write($"{text}: ");
        return Console.ReadLine() ?? string.Empty;
    }

    private static int ReadInt(string text)
    {
        if (!int.TryParse(Prompt(text), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            throw new InvalidAccountDataException("Please enter a valid whole number.");
        return value;
    }

    private static decimal ReadDecimal(string text)
    {
        if (!decimal.TryParse(Prompt(text), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
            throw new InvalidAmountException("Please enter a valid amount.");
        return value;
    }
}
