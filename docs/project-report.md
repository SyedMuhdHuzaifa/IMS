# Inventory Management System

An ASP.NET Core inventory application covering products, categories, customers, suppliers, warehouses, stock movement, and purchasing and sales workflows.

## Local setup

Install the .NET 10 SDK and SQL Server. Run `dotnet build IMS.slnx` from the root. Set `ConnectionStrings__DefaultConnection` and `JwtSettings__Secret` for the API. Start `dotnet run --project IMS_API` and `dotnet run --project IMS_WEB` in separate terminals. Use their printed URLs and set `ApiSettings__BaseUrl` in the web process to match the API if needed.

## Architecture

`IMS_WEB/` is the MVC client, `IMS_API/` exposes the endpoints, `Business/` contains services, `Data/` contains EF Core repositories and migrations, and `Entities/` and `DTOs/` define persistence and request/response models.

## Implementation notes

The read-only category listing skips EF Core change tracking. Database migration and demo data seeding run at startup. Use a disposable SQL Server database for local testing because the seed includes demo accounts and inventory records.

## Deployable demo

An authenticated inventory overview links directly to inventory and order workflows. The Compose deployment runs separate ASP.NET Core web and API services with SQL Server and persistent cookie encryption keys. A configured administrator password bootstraps the first account. Sample records can be enabled separately.

See the [project README](../README.md) for launch steps.

## Verification checklist

Open `/scalar/v1` on the API in Development. Sign in against the local demo database, create a test category and product, and confirm the category count updates. Verify stock changes with a complete local order or transfer workflow.
