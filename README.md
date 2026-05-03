# BensServicesBackend

Minimal ASP.NET Core 8 Web API (controller-based) that mirrors the Angular mock PlatformStoreService using in-memory data. It exposes requests and providers endpoints so the frontend can later switch to HttpClient calls.

## Requirements

- .NET SDK 8.x

## Run

From the repository root:

```bash
dotnet run --project BensServices.Api/BensServices.Api.csproj
```

Then open Swagger (the URL depends on your launch settings):

- https://localhost:####/swagger
- http://localhost:####/swagger

## API overview

- `GET /api/requests`
- `GET /api/requests/{id}`
- `GET /api/requests/customer/{customerName}`
- `POST /api/requests`
- `PATCH /api/requests/{id}/status`
- `PATCH /api/requests/{id}`
- `POST /api/requests/{id}/assign-provider/{providerId}`
- `GET /api/providers`
- `POST /api/providers/{id}/approve`
- `POST /api/providers/{id}/reject`
- `GET /api/providers/{id}/jobs`
- `POST /api/providers/{id}/accept-job/{requestId}`
- `POST /api/providers/{id}/decline-job/{requestId}`

## Notes

- Data is stored in-memory and resets on restart.
- Enum values are serialized as strings to align with the Angular mock store.

