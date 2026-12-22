# DocAtHome

[![Build](https://github.com/abedinm/DocAtHome/actions/workflows/build.yml/badge.svg)](https://github.com/abedinm/DocAtHome/actions/workflows/build.yml)

A role-based home healthcare management system - book doctors and nurses for at-home visits, with dedicated dashboards per role and a full booking and payment flow. Built as a Windows desktop application in C# WinForms with a SQL Server backend.

## Features

- Role-based access for Admin, Doctor, Nurse, and Patient, each with its own dashboard
- Book home visits from doctors or nurses
- Admin management of doctors, nurses, and bookings
- Login with failed-attempt tracking and a forgot-password flow
- Booking status tracking and a payment flow
- 18 Windows Forms covering the end-to-end workflow

## Tech stack

C# (.NET Framework, WinForms), SQL Server.

## Getting started

Requirements: Visual Studio with the ".NET desktop development" workload, and SQL Server (Express edition is fine).

1. Clone the repo and open `DocAtHome.csproj` in Visual Studio.
2. Create the database and its tables, then load the demo data (`DocAtHome_Seed_Data.pdf` describes it):

   ```powershell
   sqlcmd -S . -E -Q "CREATE DATABASE DocAtHome"
   sqlcmd -S . -E -d DocAtHome -i schema.sql
   sqlcmd -S . -E -d DocAtHome -i SEED_DATA.sql
   ```

   `-S .` is the default local instance; use `-S .\SQLEXPRESS` for SQL Server Express. In SSMS, create the database, select it, then open and execute each file in the same order.
3. `App.config` connects to the default local instance (`Data Source=.`) with Windows authentication. For SQL Server Express change it to `Data Source=.\SQLEXPRESS`; for another server, put its name there.
4. Build and run (F5).

## Tests

`DocAtHome.Tests` is an xUnit project for the logic that does not need a database or a window: email and password validation, the Luhn card check, the login lockout tracker and the one-time reset codes.

```powershell
msbuild DocAtHome.Tests/DocAtHome.Tests.csproj -restore -p:Configuration=Release
dotnet test DocAtHome.Tests/DocAtHome.Tests.csproj --no-build -c Release
```

In Visual Studio, add `DocAtHome.Tests.csproj` to your solution and use Test Explorer. CI builds the app and runs these tests on every pull request.

## Passwords

Passwords are stored as PBKDF2-HMAC-SHA256 hashes (`v1$100000$<salt>$<hash>`, 79 characters, so the `VARCHAR(100)` columns are enough). The demo accounts in `SEED_DATA.sql` start as plain text on purpose; each one is converted to a hash the first time it logs in. A plain-text row is still accepted, so existing databases keep working.

## Documentation

- `DIAGRAMS.md` - system and data diagrams
- `DEFENSE_DEMO_SCRIPT.md` and `DocAtHome_Defense_Demo_Script.pdf` - guided walkthrough
- `DocAtHome_QA_Prep_Sheet.pdf` - Q&A preparation

## License

See the repository for license details.
