# AE3OP Task 09 - Backend API

This submission implements the backend portion of the Backend/Frontend tutorial.

`Backend.Api` is a .NET 10 Minimal API with:

- a `Product` model and Entity Framework Core `AppDbContext`;
- an `IProductService` contract and EF Core service implementation;
- product CRUD and search endpoints under `/api/products`;
- Swagger UI in the Development environment; and
- Azure SQL configuration via `ConnectionStrings:AzureSql` in user secrets or an environment variable.

For review without database credentials, the app uses an in-memory product store with two sample records.  No connection string or credentials are included in this source tree.

## Run

```powershell
dotnet run --project backend/Backend.Api --urls http://127.0.0.1:5100
```

Open `http://127.0.0.1:5100/swagger` while running with the Development environment.

## Azure SQL

From `backend/Backend.Api`, configure the secret locally:

```powershell
dotnet user-secrets set "ConnectionStrings:AzureSql" "<connection-string>"
```
