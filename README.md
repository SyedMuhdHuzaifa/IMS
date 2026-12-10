# Inventory Management System

An ASP.NET Core inventory application covering products, categories, customers, suppliers, warehouses, stock movement, and purchasing and sales workflows.

## Deploy the inventory demo

Use a Docker host that supports the SQL Server 2022 Linux container. Copy `.env.example` to `.env`. Set a strong `MSSQL_SA_PASSWORD`, a random `IMS_JWT_SECRET` of at least 32 bytes, and `IMS_ADMIN_PASSWORD` with at least 12 characters including an uppercase letter, a lowercase letter, and a digit. Set `IMS_DEMO_DATA=true` to seed the sample inventory on startup.

```sh
docker compose up --build -d
```

Open http://localhost:8080 and sign in as `admin@ims.com` with the bootstrap password. Open the overview and follow the links to products, warehouses, purchase orders, and sales orders. SQL Server and the web application's cookie encryption keys use named volumes. For remote hosting, put the web port behind an HTTPS reverse proxy and keep the API and database in the internal network. The bundled SQL Server Developer edition is for demonstration and development. Use an appropriately licensed SQL Server installation for production workloads.

## Local setup

Install the .NET 10 SDK and SQL Server. Run `dotnet build IMS.slnx` from the root. Set `ConnectionStrings__DefaultConnection` and `JwtSettings__Secret` for the API. Start `dotnet run --project IMS_API` and `dotnet run --project IMS_WEB` in separate terminals. Use their printed URLs and set `ApiSettings__BaseUrl` in the web process to match the API if needed.

## Architecture

`IMS_WEB/` is the MVC client, `IMS_API/` exposes the endpoints, `Business/` contains services, `Data/` contains EF Core repositories and migrations, and `Entities/` and `DTOs/` define persistence and request/response models.

## Implementation notes

The read-only category listing skips EF Core change tracking. Database migration and demo data seeding run at startup. Use a disposable SQL Server database for local testing because the seed includes demo accounts and inventory records.

## Verification checklist

Open `/scalar/v1` on the API in Development. Sign in against the local demo database, create a test category and product, and confirm the category count updates. Verify stock changes with a complete local order or transfer workflow.

## Project report

[Editable report](docs/project-report.md) · [PDF report](docs/project-report.pdf)
