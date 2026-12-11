# Clients & Contacts

A small web app for managing clients and contacts, and the many-to-many links between them.

- Create and rename clients. Each client gets a unique code such as `FNB001`, generated from its name.
- Create and edit contacts, each with a unique email address.
- Link any contact to any number of clients, and unlink them, from either side.
- Lists show how many contacts each client has, and how many clients each contact has.

**Stack:** ASP.NET Core MVC (.NET 11) · SQL Server · Dapper · Bootstrap 5 · `fetch` for AJAX · jQuery Validation for checks in the browser · xUnit

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 11.0 | `dotnet --list-sdks` should list an 11.x SDK |
| SQL Server | 2019 or later | Developer, Express or LocalDB all work |
| [sqlcmd](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility) | any | Or run the script in SQL Server Management Studio instead |
| Visual Studio (optional) | 2026, 18.11 or later | The .NET 11 SDK needs MSBuild 18.11+. Visual Studio 2022 can't build this project; use the command line or VS Code instead. |

Tested on Windows 11 with SQL Server 2019 Developer Edition and Windows authentication.

## Getting started

### 1. Create the database

From the repository root, run:

```powershell
sqlcmd -S . -E -C -b -i database/schema.sql
```

This creates the `ClientContactsChallenge` database and its tables. You can run it again safely: it only creates objects that don't exist yet, so your existing data is kept.

| Flag | Meaning |
|---|---|
| `-S .` | Server: the default instance on this machine. Use `.\SQLEXPRESS` for Express, or `"(localdb)\MSSQLLocalDB"` for LocalDB. |
| `-E` | Windows authentication |
| `-C` | Trust the server's self-signed certificate |
| `-b` | Stop at the first error |
| `-i` | The script to run |

### 2. Point the app at your server

The app reads the connection string `ConnectionStrings:ClientContacts`. The development default in `src/ClientContacts.Web/appsettings.Development.json` is:

```
Server=.;Database=ClientContactsChallenge;Trusted_Connection=True;TrustServerCertificate=True
```

If your server is different, don't edit the file. Override the setting with an environment variable instead, which also keeps passwords out of source control:

```powershell
$env:ConnectionStrings__ClientContacts = "Server=(localdb)\MSSQLLocalDB;Database=ClientContactsChallenge;Trusted_Connection=True"
```

### 3. Run the app

```powershell
dotnet run --project src/ClientContacts.Web --launch-profile http
```

Open <http://localhost:5086>. The client list is the home page.

### 4. Run the tests

```powershell
dotnet test
```

The unit tests cover the client-code rules and the contact form's validation. They don't need a database.

## Project structure

```
database/
  schema.sql                  Tables, keys, constraints and indexes
docs/
  acceptance-criteria.md      What "done" means, and the assumptions behind the client-code rules
  adr/                        Architecture decision records
src/ClientContacts.Web/
  Controllers/                Thin: check the input, call a service or repository, return a view or JSON
  Services/                   Business rules: client-code generation, email uniqueness, linking
  Data/                       Repositories, one parameterised SQL statement per method
  Models/                     Row records and form view models (validation attributes)
  Views/                      Razor pages, plus the partial views loaded by AJAX
  wwwroot/js/site.js          All AJAX and form behaviour
tests/ClientContacts.Tests/   xUnit tests
```

## How it works

- **Validation runs twice.** The same C# attributes (`[Required]`, `[StringLength]`, the email pattern) are checked in the browser by jQuery Validation and again on the server. The server's check is the one that counts: a request sent around the browser gets a `400` with an error for each field.
- **The database has the final say.** Unique constraints on the client code and the email catch two simultaneous saves that both passed the C# checks. When two saves collide on the same client code, the service tries the next free number.
- **AJAX.** The list pages and the link tabs load partial views with `fetch`. Saves return JSON: the saved record, or errors per field.
- **Security.** Every POST and DELETE needs an antiforgery token. Every query is parameterised. Client codes are issued only by the server; a code sent in the request is ignored.

## Documentation

- [Acceptance criteria, assumptions and definition of done](docs/acceptance-criteria.md)
- [ADR 0001: Dapper with hand-written SQL instead of EF Core](docs/adr/0001-dapper-over-ef-core.md)
