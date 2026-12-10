# secure-dotnet-api

An incident-reporting API in .NET 10 that shows application security in practice. Every security control is added in its own pull request, described as threat → control → how it was verified.

> [!WARNING]
> **Intentionally insecure baseline — do not deploy.**
> The baseline has no authentication, authorization, input validation or rate limiting on purpose. Security controls are added one by one in later pull requests.


## Running locally

Prerequisites: .NET 10 SDK, Docker, `dotnet-ef` (`dotnet tool install -g dotnet-ef`).

1. Start SQL Server:
   ```powershell
   docker run -d --name sql2025 -p 1433:1433 -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=<password> mcr.microsoft.com/mssql/server:2025-latest
   ```
2. Store the connection string in user secrets (never in `appsettings.json`):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:IncidentsDb" "Server=localhost;Database=IncidentsDb;User Id=sa;Password=<password>;TrustServerCertificate=True" --project src/IncidentApi
   ```
3. Create the database: `dotnet ef database update --project src/IncidentApi`
4. Trust the HTTPS dev certificate (once): `dotnet dev-certs https --trust`
5. Press **F5** (Visual Studio or VS Code with C# Dev Kit). The API listens on `https://localhost:7290`.
6. Open [`src/IncidentApi/IncidentApi.http`](src/IncidentApi/IncidentApi.http) and click **Send Request** (VS Code needs the REST Client extension). Run *Create incident* first; the other requests reuse its id.
