# Where Did My Money Go

A personal finance REST API. Users register, record their income and expenses, organise them into categories, and set monthly budgets, either overall or for a single expense category.

This repository contains the backend only; there is no frontend yet. You can use the API through its built-in Swagger page.

**Built with:** ASP.NET Core (.NET 11), Entity Framework Core, SQL Server 2022, JWT authentication, Serilog.

## What you need

- .NET 11 SDK (check with `dotnet --version`)
- Docker Desktop (runs SQL Server)
- EF Core tools 11: `dotnet tool install --global dotnet-ef --version 11.0.1` (already installed? use `update` instead of `install`)

## Run it locally

Commands are for PowerShell. Start in the repository root, the folder that contains `docker-compose.yaml`.

### 1. Create your settings file

```powershell
Copy-Item .env.example .env
```

Open `.env`, delete the first two lines (the ones with `{braces}`), and set:

| Setting | Value |
| --- | --- |
| `MSSQL_SA_PASSWORD` | SQL Server password. At least 8 characters, with upper case, lower case, digits and symbols. Avoid `;` `$` `#` and quotes. |
| `MSSQL_PORT` | Keep `14333`. If you change it, also change the port in `WhereDidMyMoneyGo.Api/appsettings.Development.json`. |
| `JWT_SECRET` | A random string of at least 32 characters. |
| `ADMIN_EMAIL` | Login for the first admin account. |
| `ADMIN_PASSWORD` | Password for the first admin account. |


### 2. Start SQL Server


docker compose up -d


The first start can take a minute. `docker logs wdmmg-sql` shows "SQL Server is now ready for client connections" when it is ready.

### 3. Create the database tables

```powershell
cd WhereDidMyMoneyGo.Api
dotnet ef database update
```

Do this before starting the API. It is not done automatically, and the API exits at startup if the tables are missing.

### 4. Start the API

```powershell
dotnet run --launch-profile http
```

The admin account is created on the first start. Open <http://localhost:5089/swagger>.

### Stop it

Press Ctrl+C, then run `docker compose down` in the repository root. Your data is kept. `docker compose down -v` also **deletes the database**.

## Try it out

In Swagger:

1. Call `POST /api/auth/register` with an email, password, first name and last name. Passwords need 8+ characters with at least one letter and one digit.
2. Copy `accessToken` from the response, click **Authorize**, and paste it. Tokens last 120 minutes; use `POST /api/auth/login` to get a new one.
3. Create a category with `POST /api/categories` (type `0` = income, `1` = expense). A new database has no categories, so do this before adding transactions.
4. Use the id of that category in `POST /api/transactions` or `POST /api/budgets`.

| Endpoint | Purpose |
| --- | --- |
| `/api/auth/register`, `/api/auth/login` | Create an account, log in |
| `/api/profile` | View and edit your profile |
| `/api/categories` | Manage categories |
| `/api/transactions?from=...&to=...` | Manage transactions (dates: `YYYY-MM-DD`) |
| `/api/budgets?year=...&month=...` | Manage monthly budgets |

The admin account can only use `/api/profile` for now. It gets 403 on categories, transactions and budgets, and admin features have no endpoints yet.


Logs are written to the console and to `WhereDidMyMoneyGo.Api/logs` (or to `logs` in the publish folder on a server).
