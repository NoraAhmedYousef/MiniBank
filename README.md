# MiniBank

A console banking application in C# on .NET 11 — customers, four account products, transactions with a full audit trail, month-end batch processing, alert rules and JSON persistence. Built as an object-oriented design exercise.

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4) ![Language](https://img.shields.io/badge/C%23-console-239120)

## Contents

- [Features](#features)
- [Account types](#account-types)
- [Architecture](#architecture)
- [Project structure](#project-structure)
- [Getting started](#getting-started)
- [Usage](#usage)
- [Persistence](#persistence)
- [Object-oriented design](#object-oriented-design)
- [Known limitations](#known-limitations)
- [Documentation](#documentation)

## Features

- Four account products, each with its own withdrawal rules, fees and interest
- Deposits, withdrawals and two-sided transfers with validation before any balance changes
- Immutable audit log — every money movement is recorded, including interest, fees and penalties
- Month-end batch: interest crediting, monthly fees and a per-account statement
- Alert rules triggered by transactions (low balance, large transfer) via an event
- JSON persistence, saved automatically after every successful action
- Custom exception hierarchy — a single catch handles the entire error surface

## Account types

Every account is defined by two policies: a withdrawal limit and a monthly fee.

| Type | Withdrawal rule | Monthly fee | Annual interest |
| --- | --- | --- | --- |
| Current | Balance + 1,000 overdraft, max 5,000 per withdrawal | 10 | — |
| Student | No overdraft, max 500 per withdrawal | 0 | — |
| Savings | Max 2,000 per withdrawal | 0 | 4% |
| Fixed deposit | Locked until maturity, then the full balance (5% penalty for early closure) | 0 | 7% |

All limits and rates live in one place: [`MiniBank/Accounts/BankPolicy.cs`](MiniBank/Accounts/BankPolicy.cs). Account numbers are assigned automatically from 1000.

## Architecture

`Menu` is the composition root: it owns the three managers, drives `BankService` and persists after every action. The managers all act on the same `BankService` — `AlertManager` through the `TransactionPosted` event rather than direct calls, which is what keeps it decoupled.

```mermaid
classDiagram
    direction TB
    class Menu {
        -BankService _service
        -AlertManager _alerts
        -MonthEndProcessor _monthEnd
        -FixedDepositManager _deposits
        +Run() void
        -Handle(string choice) bool
    }
    class BankService {
        +AuditLog Log
        +IReadOnlyList~Customer~ Customers
        +event TransactionPosted
        +Deposit(int accountNumber, decimal amount, DateTime when) Transaction
        +Withdraw(int accountNumber, decimal amount, DateTime when) Transaction
        +Transfer(int fromNumber, int toNumber, decimal amount, DateTime when) void
    }
    class AlertManager {
        -List~IAlertRule~ _rules
        +IReadOnlyList~string~ All
        +TakeNew() IReadOnlyList~string~
    }
    class MonthEndProcessor {
        -BankService _service
        +Run(int year, int month) List~Statement~
    }
    class FixedDepositManager {
        -BankService _service
        +BreakEarly(int accountNumber, DateTime when) decimal
    }
    class Storage {
        <<static>>
        +Save(BankService service, string path) void$
        +Load(string path) BankService$
    }
    Menu *-- AlertManager
    Menu *-- MonthEndProcessor
    Menu *-- FixedDepositManager
    Menu --> BankService
    Menu ..> Storage : saves after every action
    AlertManager --> BankService : subscribes to TransactionPosted
    MonthEndProcessor --> BankService : posts interest and fees
    FixedDepositManager --> BankService : posts penalty and payout
    Storage ..> BankService : saves and loads
```

The account hierarchy is where the inheritance story lives. `Account` is abstract and forces every concrete account to define its two policies; `StudentAccount` inherits `CurrentAccount` and only tightens its limits. `SavingsAccount` and `FixedDeposit` both realize `IInterestBearing`, so month-end pays interest through one interface without knowing which type it holds.

```mermaid
classDiagram
    direction LR
    class Account {
        <<abstract>>
        -int _nextNumber$
        -decimal _balance
        +int Number
        +Customer Owner
        +decimal Balance
        +string TypeName*
        +GetWithdrawLimit(DateTime when)* decimal
        +CalculateMonthlyFee()* decimal
        +ValidateDeposit(decimal amount)
        +ValidateWithdrawal(decimal amount, DateTime when)
        ~ApplyChange(decimal amount)
        ~Restore(int number, decimal balance)
        +ToString() string
    }
    class Customer {
        -int _nextId$
        -string _name
        -List~Account~ _accounts
        +int Id
        +string Name
        +IReadOnlyList~Account~ Accounts
        +decimal TotalBalance
        +FindAccount(int number) Account
        ~AttachAccount(Account account)
        ~RestoreId(int id)
        +ToString() string
    }
    class CurrentAccount {
        #decimal OverdraftLimit
        #decimal MaxSingleWithdrawal
        +string TypeName
        +GetWithdrawLimit(DateTime when) decimal
        +CalculateMonthlyFee() decimal
    }
    class StudentAccount {
        #decimal OverdraftLimit
        #decimal MaxSingleWithdrawal
        +string TypeName
        +CalculateMonthlyFee() decimal
    }
    class SavingsAccount {
        +string TypeName
        +decimal AnnualRate
        +GetWithdrawLimit(DateTime when) decimal
        +CalculateMonthlyFee() decimal
        +CalculateMonthlyInterest() decimal
    }
    class FixedDeposit {
        -int _termMonths
        +DateTime OpenedOn
        +int TermMonths
        +DateTime MaturityDate
        +string TypeName
        +decimal AnnualRate
        +IsMatured(DateTime when) bool
        +GetWithdrawLimit(DateTime when) decimal
        +ValidateWithdrawal(decimal amount, DateTime when)
        +CalculateEarlyBreakPenalty() decimal
        +CalculateMonthlyFee() decimal
        +CalculateMonthlyInterest() decimal
        +ToString() string
    }
    class IInterestBearing {
        <<interface>>
        +decimal AnnualRate
        +CalculateMonthlyInterest() decimal
    }
    class BankPolicy {
        <<static>>
        +decimal CurrentOverdraftLimit$
        +decimal CurrentMaxSingleWithdrawal$
        +decimal CurrentMonthlyFee$
        +decimal StudentMaxSingleWithdrawal$
        +decimal SavingsAnnualRate$
        +decimal SavingsMaxSingleWithdrawal$
        +decimal SavingsMonthlyFee$
        +decimal FixedAnnualRate$
        +decimal FixedEarlyBreakPenaltyRate$
        +decimal LowBalanceLimit$
        +decimal LargeTransferLimit$
    }
    CurrentAccount --|> Account
    StudentAccount --|> CurrentAccount
    SavingsAccount --|> Account
    FixedDeposit --|> Account
    SavingsAccount ..|> IInterestBearing
    FixedDeposit ..|> IInterestBearing
    Customer "1" *-- "0..*" Account : owns
    Account "0..*" --> "1" Customer : Owner
    CurrentAccount ..> BankPolicy : reads limits and fee
    StudentAccount ..> BankPolicy : reads limits
    SavingsAccount ..> BankPolicy : reads rate and limits
    FixedDeposit ..> BankPolicy : reads rate and penalty
```

The complete set — transactions and audit, month-end and statements, alerts, exceptions, persistence and a transfer sequence diagram — is in [`MiniBank-UML.md`](MiniBank-UML.md).

## Project structure

```
MiniBank/
├── Accounts/       Account hierarchy, Customer, BankPolicy, exception types
├── Transactions/   BankService, Transaction, AuditLog, TransactionType
├── Monthly/        Menu, month-end processor, statements, alerts, persistence
└── Program.cs      Entry point: load data, run the menu
```

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project MiniBank
```

The bank state is created in `bank_data.json` in the working directory on first save.

## Usage

| # | Command |
| --- | --- |
| 1 | Add customer |
| 2 | Open account (Current / Student / Savings / Fixed deposit) |
| 3 | Deposit |
| 4 | Withdraw |
| 5 | Transfer between accounts |
| 6 | List customers and accounts |
| 7 | Print audit log |
| 8 | Print audit log for one account |
| 9 | Break fixed deposit (penalty applies before maturity) |
| 10 | Run month-end (interest, fees, statements for a given month) |
| 11 | Show all alerts |
| 0 | Exit |

## Persistence

State is saved to `bank_data.json` after every successful action and reloaded on startup. A missing file starts a fresh bank. A corrupted file is reported at startup; rename or repair it and restart.

## Object-oriented design

| Concept | Where |
| --- | --- |
| Encapsulation | Private fields, `IReadOnlyList` exposure, `internal ApplyChange` (balances can only change through the bank) |
| Inheritance | `StudentAccount` → `CurrentAccount` → `Account` (two levels) |
| Polymorphism | Abstract `GetWithdrawLimit` / `CalculateMonthlyFee`, overridden `ToString`, `FixedDeposit.ValidateWithdrawal` |
| Template method | `ValidateWithdrawal` delegates the limit to the abstract `GetWithdrawLimit` |
| Interfaces | `IInterestBearing`, `IPrintable`, `IAlertRule` (pluggable alert rules) |
| Composition | `Customer` owns accounts, `BankService` owns the audit log |
| Observer pattern | `TransactionPosted` event → `AlertManager` |
| Custom exceptions | `BankException` hierarchy, one catch in the menu loop |
| Immutability | `Transaction` is created once and never mutated |

## Known limitations

- The transfer rollback branch can never run: `ApplyChange` cannot currently throw.
- The menu catches only `BankException`; any other exception terminates the app.
- The month-end guard is bank-wide: processing one account's month blocks the whole month for everyone.
- The `bank_data.json` path is relative to the working directory and differs between Visual Studio and `dotnet run`.
- Alerts are not persisted and are lost on restart.

## Documentation

- [`MiniBank-UML.md`](MiniBank-UML.md) — the full UML class and sequence diagrams
- `MiniBank-Project-Documentation-v2.0.docx` — requirements, use cases, class design, test cases and traceability
