class Program
{
    static void Main(string[] args)
    {
        // Create object
        BankAccount account = new BankAccount("FXCFGFTYTFY123", 8000);

        // Display account number
        Console.WriteLine("Account Number: " + account.AccountNumber);

        // Deposit money
        account.Deposit(98000);

        // Withdraw money
        account.Withdraw(19500);

        // Print remaining balance
        Console.WriteLine("Remaining Balance: " + account.Balance);

        Console.ReadLine();
    }
}