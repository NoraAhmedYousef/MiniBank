using MiniBank;

internal class Program
{
    private static void Main(string[] args)
    {
        const string dataPath = "bank_data.json";

        // Authentication gate: only bank employees reach the system.
        if (!Login.Prompt())
            return;

        BankService service;
        try
        {
            service = Storage.Load(dataPath);
        }
        catch (BankException ex)
        {
            Console.WriteLine($"Could not load data: {ex.Message}");
            return;
        }

        new Menu(service, dataPath).Run();
    }
}
