# MiniShop

A product and order management REST API built with **ASP.NET Core 8**, structured with **Clean Architecture**, **CQRS** and **MediatR**.

I built this project to practice the patterns I use in enterprise integration work, and to measure the impact of each change (see [Performance](#performance)).

## Tech stack

- .NET 8, ASP.NET Core Web API
- Entity Framework Core 8 + SQL Server
- MediatR 12 (CQRS, pipeline behaviors)
- FluentValidation
- JWT authentication
- Polly (via `Microsoft.Extensions.Http.Resilience`) for the external shipping API
- Swagger / OpenAPI

## Architecture

```
MiniShop.Domain          Entities, business rules (invariants), domain exceptions
   ▲
MiniShop.Application     Commands / queries + handlers, validators, pipeline behaviors,
   ▲                     interfaces (IOrderRepository, IUnitOfWork, ICargoClient), DTOs
MiniShop.Infrastructure  EF Core DbContext + migrations, repositories, Unit of Work,
   ▲                     HTTP client for the shipping API, JWT token service
MiniShop.Api             Controllers, global exception handler, middleware,
                         background worker, Program.cs (composition root)
```

Dependencies point inward. Controllers only know `IMediator` and Application types; Infrastructure is referenced only by `Program.cs` for DI registration.

## Highlights

- **CQRS with MediatR:** `CreateOrderCommand` and `GetOrdersQuery` each have their own handler. Controllers only call `mediator.Send(...)`.
- **Pipeline behaviors:** `LoggingBehavior` (request name, duration, warning above 500 ms) and `ValidationBehavior` (runs FluentValidation validators before every handler).
- **Consistent validation errors:** `ValidationException` is mapped to `400` with field-level errors:
  ```json
  {
    "title": "Doğrulama hatası.",
    "status": 400,
    "errors": { "PageSize": ["Sayfadaki sipariş sayısı 1 ile 100 arasında olmalıdır."] }
  }
  ```
- **Rich domain model:** `Product.Stock` has a private setter; stock can only change through `DecreaseStock()`, which enforces the invariants (quantity must be positive, stock must be sufficient).
- **Repository + Unit of Work:** the order flow (decrease stock → create order → save → commit) runs in a single transaction, with rollback on failure.
- **Optimistic concurrency** on stock updates with `RowVersion`.
- **Resilient external call:** the shipping API is called through `IHttpClientFactory` with retry and timeout; if it fails, the order is still kept.
- **Centralized error handling** with `IExceptionHandler` + `ProblemDetails` (404, 409, 400, 500) and a `traceId` on every error.
- **Background service** that periodically reports low-stock products.

## Performance

Measured on an orders table with **200,000 rows**:

| Problem | Fix | Result |
|---|---|---|
| Slow date-range query (key lookups) | Covering index on `CreatedAt` with `INCLUDE (ProductId, TotalPrice)` | **2,129 → 17** logical reads (−99%) |
| `GET /api/orders` returned every row and froze Swagger | Pagination (`Skip`/`Take`), `AsNoTracking`, DTO projection, `PageSize` capped at 100 | Page of 20 rows instead of 200K |
| Paged query still ~300 ms | Sort direction aligned with the index (`CreatedAt DESC, Id DESC`), so no sort on the full table | **~300 ms → ~4 ms** |

## Getting started

**Prerequisites:** .NET 8 SDK, SQL Server LocalDB (comes with Visual Studio), EF Core tools (`dotnet tool install --global dotnet-ef`).

```bash
git clone https://github.com/berkbahadir34/MiniShop.git
cd MiniShop

# 1. JWT signing key (kept out of source control with User Secrets, at least 32 characters)
dotnet user-secrets set "JwtSettings:SecretKey" "<your-own-random-key-at-least-32-characters>" --project MiniShop.Api

# 2. Create the database
dotnet ef database update --project MiniShop.Infrastructure --startup-project MiniShop.Api

# 3. Run
dotnet run --project MiniShop.Api
```

Then open `https://localhost:7163/swagger`.

**Demo users** (in-memory, for trying the API only; a real system would store users in a database with hashed passwords):

| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Admin |
| `user` | `user123` | User |

1. `POST /api/auth/login` with a demo user and copy the token.
2. Click **Authorize** in Swagger and paste the token.
3. Try `GET /api/products`, `POST /api/orders`, `GET /api/orders?page=1&pageSize=20`.

## Roadmap

- [ ] Unit tests (xUnit) for domain rules, validators and handlers
- [ ] Integration tests with `WebApplicationFactory`
- [ ] Docker Compose (API + SQL Server)
- [ ] GitHub Actions CI (build + test)
- [ ] Idempotency key for `POST /api/orders`
- [ ] Outbox pattern + RabbitMQ for the shipping notification
- [ ] Redis cache for the product list
