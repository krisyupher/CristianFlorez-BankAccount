using System;

var account = new BankAccount.Core.BankAccount();

Console.WriteLine("Bank Account Console App");
Console.WriteLine("Commands: deposit <amount> | withdraw <amount> | balance | exit");

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string command = parts[0].ToLower();

    try
    {
        switch (command)
        {
            case "deposit":
                decimal depositAmount = decimal.Parse(parts[1]);
                account.Deposit(depositAmount);
                Console.WriteLine($"Deposited {depositAmount:C}. New balance: {account.Balance:C}");
                break;

            case "withdraw":
                decimal withdrawAmount = decimal.Parse(parts[1]);
                account.Withdraw(withdrawAmount);
                Console.WriteLine($"Withdrew {withdrawAmount:C}. New balance: {account.Balance:C}");
                break;

            case "balance":
                Console.WriteLine($"Current balance: {account.Balance:C}");
                break;

            case "exit":
                return;

            default:
                Console.WriteLine("Unknown command. Use: deposit <amount> | withdraw <amount> | balance | exit");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}