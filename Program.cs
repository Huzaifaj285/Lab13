using System;

// =====================================================
// Lab 13 - Design Patterns: Singleton and Facade (C#)
// =====================================================

// -----------------------------------------------------
// 1) Singleton Design Pattern
// Ensures a class has only one instance throughout the
// application's lifetime and provides a global access
// point to that instance.
// -----------------------------------------------------
class DatabaseConnection
{
    // Static instance
    private static DatabaseConnection? instance;

    // Private constructor
    private DatabaseConnection()
    {
        Console.WriteLine("Database Connected!");
    }

    // Public method to access instance
    public static DatabaseConnection GetInstance()
    {
        if (instance == null)
        {
            instance = new DatabaseConnection();
        }
        return instance;
    }

    public void ShowMessage()
    {
        Console.WriteLine("Using Database Connection");
    }
}

// -----------------------------------------------------
// 2) Facade Design Pattern
// Provides a simple interface to a complex system and
// hides the complexity of multiple classes.
// Scenario: ATM Cash Withdrawal System.
// -----------------------------------------------------

// Subsystem 1
class Account
{
    public void VerifyAccount()
    {
        Console.WriteLine("Account verified.");
    }
}

// Subsystem 2
class Bank
{
    public void CheckBalance()
    {
        Console.WriteLine("Balance checked.");
    }
}

// Subsystem 3
class ATM
{
    public void DispenseCash()
    {
        Console.WriteLine("Cash dispensed.");
    }
}

// Facade Class
class ATMFacade
{
    private Account account = new Account();
    private Bank bank = new Bank();
    private ATM atm = new ATM();

    public void WithdrawMoney()
    {
        account.VerifyAccount();
        bank.CheckBalance();
        atm.DispenseCash();
    }
}

class Program
{
    static void Main()
    {
        // --- Singleton Demo ---
        Console.WriteLine("=== Singleton Design Pattern ===");

        // First object request
        DatabaseConnection db1 = DatabaseConnection.GetInstance();

        // Second object request
        DatabaseConnection db2 = DatabaseConnection.GetInstance();

        db1.ShowMessage();

        // Check whether both references are same
        Console.WriteLine("Both references are same: " + Object.ReferenceEquals(db1, db2));

        // --- Facade Demo ---
        Console.WriteLine();
        Console.WriteLine("=== Facade Design Pattern ===");

        ATMFacade atm = new ATMFacade();

        // One simple method call
        atm.WithdrawMoney();

        Console.ReadLine();
    }
}
