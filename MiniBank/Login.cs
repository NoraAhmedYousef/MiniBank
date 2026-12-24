namespace MiniBank;

// The bank's login gate. A bank employee must authenticate before the
// system is reachable. Three attempts, then the program exits.
public static class Login
{
    private const int MaxAttempts = 3;

    public static bool Prompt()
    {
        for (int attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            string username = Ask("Username");
            string password = Ask("Password");

            if (username == BankPolicy.StaffUsername && password == BankPolicy.StaffPassword)
            {
                Console.WriteLine($"Welcome, {username}. Login successful.");
                return true;
            }

            Console.WriteLine($"Invalid username or password. {MaxAttempts - attempt} attempt(s) left.");
        }

        Console.WriteLine("Too many failed attempts. Access denied.");
        return false;
    }

    private static string Ask(string text)
    {
        Console.Write($"{text}: ");
        return Console.ReadLine() ?? string.Empty;
    }
}
