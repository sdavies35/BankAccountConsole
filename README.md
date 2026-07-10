# How This App Uses SOLID

This bank account console application applies several SOLID ideas in its model and service design.

- 5 SOLID principles reviewed
- 3 principles applied clearly
- 2 principles applied partially

## Single Responsibility Principle (Strong)

Each main type has a focused responsibility.

- `BankAccount` manages account state and core rules (deposit, withdraw, freeze, balance).
- `AuditLogger` handles audit output.
- `BankEmployee` coordinates freezing and audit logging.
- `Program` remains the console UI/orchestration layer.

## Open/Closed Principle (Strong)

The app is open to extension through account types and contracts.

- `BankAccount` provides shared abstraction (`AccountType`, `CalculateMonthlyBenefitOrCost`).
- `CheckingAccount` and `SavingsAccount` extend behavior without changing base logic.
- Monthly adjustments depend on `IMonthlyAdjustableAccount` instead of a concrete type.

## Liskov Substitution Principle (Strong)

Derived account types are used through `BankAccount` references.

- Checking and savings are stored as `BankAccount`.
- Shared workflows (summary, withdraw, deposit, monthly benefit/cost) operate on the base type.

## Interface Segregation Principle (Partial)

Some narrow interfaces are used, but not everywhere.

- `IAccountAuditLogger` gives `BankEmployee` only what it needs.
- `IMonthlyAdjustableAccount` avoids forcing all accounts to support monthly adjustments.
- Most operations still depend directly on `BankAccount` rather than smaller role-specific interfaces.

## Dependency Inversion Principle (Partial)

Dependency inversion is applied in parts of the app.

- `BankEmployee` depends on `IAccountAuditLogger` (abstraction), not directly on `AuditLogger`.
- `Program` still creates concrete classes directly (`CheckingAccount`, `SavingsAccount`, `AuditLogger`, `BankEmployee`).

## Overall Summary

The clearest SOLID wins are abstraction, polymorphism, and decoupled audit collaboration. The next improvement would be moving object construction/orchestration out of `Program` (for example, via a composition root or DI container).
