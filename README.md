# Banking Management System Console App

A C# Console Application that uses Entity Framework Core Code-First to model core banking operations with clean architecture-style separation. The project focuses on backend fundamentals: domain modeling, Fluent API configuration, validation boundaries, service-layer business rules, deterministic seeding, and financial consistency.

## Project Context

This project is primarily a learning and practice project, not a production-grade banking system or a real business application.

The goal is to apply and demonstrate the concepts I learned in Entity Framework Core, layered architecture, validation, seeding, and service-layer design. Some architectural decisions may look more structured than what a small console app strictly needs, but they are intentional for learning, practice, and showcasing backend fundamentals.

The project is not meant to over-engineer a simple console application. It is meant to show that the code is organized, maintainable, and built with clear separation of responsibilities.

This is not a Web API and not a UI-heavy project. It is an EF Core practice project designed to demonstrate maintainable data modeling and application workflow design in a console environment.

## Project Goals

This project demonstrates:

- EF Core Code-First
- Fluent API configuration
- One-to-one relationships
- One-to-many relationships
- Many-to-many relationship with payload
- Unique indexes
- Delete behavior control
- Decimal precision for money
- Idempotent database seeding
- DTOs and validators
- Service-layer business rules
- Console interaction layer

## Tech Stack

- C#
- .NET
- Entity Framework Core
- SQL Server
- LINQ
- Console Application

## Architecture Overview

The project follows a simple layered structure suitable for a Console App:

- **Domain** contains entities and enums that represent banking concepts.
- **Application** contains DTOs, validators, helpers, and services for application workflows.
- **Infrastructure** contains the EF Core `DbContext`, entity configurations, migrations, and database seeding.
- **ConsoleUI / Presentation** reads user input, calls application services, and displays output.

ConsoleUI is responsible only for console interaction. Application services handle business workflows and database-dependent rules. Validators validate request shape before services persist changes. Infrastructure owns database mapping and seeding. Domain stays focused on business entities and enums.

## Main Features

- Customer management
- Branch management
- Manager management
- Account creation
- Customer-account ownership links
- Deposit transactions
- Withdrawal transactions
- Payment transactions
- Account balance tracking
- Transaction history
- Idempotent seeding

## Business Rules

- Customer email must be unique.
- Customer national ID must be unique.
- Branch code must be unique.
- Manager email must be unique.
- Account number must be unique.
- Transaction number must be unique.
- Transaction amount must be positive.
- Withdrawal and payment transactions cannot make the account balance negative.
- Account balance changes must be recorded through transactions.
- Financial history is protected from cascade delete.

## EF Core Highlights

- Dedicated configuration classes using `IEntityTypeConfiguration<T>`.
- Fluent API configuration instead of relying on data annotations.
- Explicit decimal precision for money values.
- Restrictive delete behavior for financial history.
- Composite unique index for `CustomerAccount`.
- Many-to-many relationship with payload through `CustomerAccount`.
- Deterministic and idempotent `BankDbSeeder`.

## How to Run

1. Clone the repository.

   ```bash
   git clone <repository-url>
   cd BankingManagementSystem
   ```

2. Open the solution or project in Visual Studio, Rider, or another .NET-compatible editor.

3. Update the SQL Server connection string in `BankDbContext` if your local SQL Server setup is different.

4. Restore and build the project.

   ```bash
   dotnet restore
   dotnet build
   ```

5. Apply migrations if needed.

   ```bash
   dotnet ef database update --project BankingManagementSystem.ConsoleApp
   ```

6. Run the console app.

   ```bash
   dotnet run --project BankingManagementSystem.ConsoleApp
   ```

## Migration / Database Notes

- The app uses EF Core migrations.
- `Program.cs` runs database migrations on startup.
- `Program.cs` also runs `BankDbSeeder.Seed(context)` on startup.
- `BankDbSeeder` is deterministic and idempotent, so it can be run repeatedly without creating duplicate seed records.

## Learning Outcomes

This project proves the ability to:

- Model real business rules with EF Core.
- Configure relationships correctly using Fluent API.
- Separate input, validation, business logic, and persistence.
- Preserve financial consistency when recording account transactions.
- Build a clean, maintainable Console App around a realistic database model.

## Future Improvements

- Add unit tests.
- Add better reporting.
- Add a configuration file for the connection string.
- Add a Web API layer later if needed.