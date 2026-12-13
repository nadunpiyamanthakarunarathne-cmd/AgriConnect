# AgriConnect - Service-Oriented Platform (CSE5203 PRAC1)

AgriConnect connects **Farmers, Suppliers, Agriculture Officers and Administrators** through
independent .NET 8 microservices behind one API Gateway.

| Project | Owner | Port | Own database |
|---------|-------|------|--------------|
| `Gateway` (YARP) | Admin | 5000 | - |
| `FarmerService` + `Farmer.Web` | Member 2 | 5001 / 6001 | farmer.db |
| `SupplierService` + `Supplier.Web` | Member 3 | 5002 / 6002 | supplier.db |
| `OfficerService` + `Officer.Web` | Member 4 | 5003 / 6003 | officer.db |
| `AdminService` + `Admin.Web` | Admin | 5004 / 6004 | admin.db |
| `Shared.Contracts` | everyone | - | - (DTOs, enums, JWT, event publisher) |

## Prerequisites
.NET 8 SDK. No database server needed (SQLite files are created automatically).

## First-time setup
```bash
./setup.sh        # Linux/macOS      (Windows: .\setup.ps1)
```

## Run the Admin part
```bash
dotnet run --project src/AdminService   # http://localhost:5004/swagger
dotnet run --project src/Gateway        # http://localhost:5000
dotnet run --project src/Admin.Web      # http://localhost:6004
```
Login: **admin / Admin@123** (demo data is seeded automatically; set `Seed:DemoData` to false to disable).

## Tests
```bash
dotnet test src/AdminService.Tests
```

## Architecture rules (all members)
1. One service = one database. Never read another service's database.
2. Services talk through the Gateway/REST or by calling AdminService `POST /api/events`.
3. Every service validates the same JWT (`Jwt` section identical in every appsettings.json).
4. Use `RequestStatus` and `EventTypes` from `Shared.Contracts`; never hard-code strings.
5. Controllers stay thin; business logic lives in `Services/` behind interfaces.
6. Work on `feature/<name>` branches, commit often, open a pull request into `main`.

## Admin API summary
| Method | Path | Auth |
|--------|------|------|
| POST | /api/admin/login | anonymous |
| GET | /api/admin/users?role=&status=&search=&page= | Admin JWT |
| GET | /api/admin/users/{id} | Admin JWT |
| PUT | /api/admin/users/{id}/status | Admin JWT |
| GET | /api/admin/transactions?eventType=&source=&from=&to= | Admin JWT |
| GET | /api/admin/audit-logs | Admin JWT |
| GET | /api/admin/analytics/summary | Admin JWT |
| POST | /api/events | X-Service-Key (internal) |
| GET | /api/users/status-check?role=&externalId= | X-Service-Key (internal) |

Design documents and diagrams are in `docs/`.
