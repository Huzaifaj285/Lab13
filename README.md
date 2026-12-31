# Lab 13 — Facade and Singleton Design Patterns (C#)

C# console application demonstrating two design patterns from the SMT course:

| # | Pattern | Type | Example |
|---|---------|------|---------|
| 1 | **Singleton** | Creational | `DatabaseConnection` — only one instance is created and shared (global access point) |
| 2 | **Facade** | Structural | `ATMFacade` — one simple `WithdrawMoney()` call hides the complexity of `Account`, `Bank` and `ATM` subsystems |

## Video lecture

- Lab 13: https://www.youtube.com/watch?v=Y7K1rG7WkW4

## Project structure

```
Lab13/
├── Lab13.slnx
├── Lab13.csproj
├── Program.cs      # Singleton + Facade examples
├── README.md
└── .gitignore
```

## How to run

```bash
dotnet run
```

Or open `Lab13.sln` in **Visual Studio Community** and press **F5**.

## Expected output

```
=== Singleton Design Pattern ===
Database Connected!
Using Database Connection
Both references are same: True

=== Facade Design Pattern ===
Account verified.
Balance checked.
Cash dispensed.
```

## Key points

**Singleton**
- Private constructor prevents `new` from outside the class.
- A `static` field holds the single instance.
- `GetInstance()` lazily creates and returns that instance.
- Use cases: Logger, Configuration Manager, Database Connection Manager.

**Facade**
- The client (`Main`) does not know how the internal ATM operations work — it only calls `WithdrawMoney()`.
- Benefits: simplicity, loose coupling, maintainability, reusability, encapsulation.
- Use cases: banking ATM operations, e-commerce order flow, authentication, API integration.
