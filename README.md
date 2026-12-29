# Cars inventory

A Windows Forms application for managing a SQL Server car inventory. It uses
.NET Framework 4.8 and the existing Entity Framework 6 database-first model.

## Prerequisites

- Windows, Visual Studio 2022 with the .NET desktop development workload, and
  the .NET Framework 4.8 targeting pack.
- SQL Server Express LocalDB (or another SQL Server instance), SQL Server
  command-line tools (`sqlcmd`), and permission to create a database.
- NuGet package restore enabled. The project uses Entity Framework 6.2.0; its
  generated EDMX and project references are retained.
- .NET 8 SDK to run the independent validation checks.

## Database and configuration

For a new local database, run the following in a Windows command prompt from
the repository root. The table script is for a **new, empty** database; do not
run it against an existing table.

```bat
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE Cars"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d Cars -i database\CreateCarsTable.sql
copy Connections.config.example Connections.config
```

`Connections.config` is ignored by Git and copied to the build output when
present at build time. Keep it private and do not commit credentials. The
example uses local Windows authentication and has no password. For another
server, edit the provider connection string in that file and use an account
with only the permissions needed on `dbo.Cars`. For remote connections, enable
encryption (`Encrypt=True`) and validate the server certificate (do not set
`TrustServerCertificate=True`); use an approved secret-management mechanism
instead of storing passwords in source control. The local example relies on
LocalDB's local connection and does not configure remote transport encryption.

## Build and run

Open `Assignment 10.3.sln`, restore NuGet packages, build, and run in Visual
Studio. Alternatively, in a Visual Studio Developer Command Prompt:

```bat
nuget restore "Assignment 10.3.sln"
msbuild "Assignment 10.3.sln" /m /p:Configuration=Release
"bin\Release\Assignment 10.3.exe"
```

If the database cannot be reached, check that `Connections.config` exists
beside the executable and that the server, database, permissions, and
certificate settings are correct. The application does not expose database
exception details in dialogs.

## Using the application

Select **Add New**, enter a VIN, make, model, year, and price, then select
**Submit**. Select a row to edit its non-key fields and choose **Update
Records**, or choose **Delete** and confirm. VINs are text keys, not numbers;
they cannot be changed after creation. This educational database limits VIN,
make, and model to 10 characters (not a standard 17-character vehicle VIN).
Year must be 1–9999, and price must be non-negative with at most two decimal
places and 16 digits before the decimal separator. Numeric input uses the
current Windows culture. The model has no quantity field.

## Checks

```bat
dotnet run --project tests\CarInputChecks\CarInputChecks.csproj --configuration Release
```

The checks cover input validation without a database. GitHub Actions also
restores and builds the Windows application. Database CRUD and the Windows UI
require a configured SQL Server and should additionally be exercised manually.
