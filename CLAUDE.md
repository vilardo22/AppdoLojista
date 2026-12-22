# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Multi-store SaaS ("App do Lojista"): each merchant gets a storefront on a subdomain, a catalog, and receives orders via WhatsApp. The platform does **not** process sale payments — orders are a purchase intent closed off-platform (Pix/WhatsApp). Code comments, domain messages and docs are in Brazilian Portuguese; keep that convention. Product scope and phase roadmap live in `docs/PRD.md` and `docs/Planner-do-Projeto.md` (current status is at the end of `README.md`).

## Commands

Backend (.NET 8, run from `backend/`):
```bash
dotnet build
dotnet test                                                       # all tests
dotnet test --filter "FullyQualifiedName~MultiTenantIsolationTests"   # one class
dotnet test --filter "FullyQualifiedName~StockOversellTests.<Method>" # one test
dotnet run --project src/AppDoLojista.Api                         # http://localhost:5000, Swagger at /swagger

# EF migrations (no migrations are committed yet; design-time factory in Infrastructure/Persistence/AppDbContextFactory.cs)
dotnet ef migrations add <Name> --project src/AppDoLojista.Infrastructure --startup-project src/AppDoLojista.Api
dotnet ef database update     --project src/AppDoLojista.Infrastructure --startup-project src/AppDoLojista.Api
```
Requires PostgreSQL (connection string `ConnectionStrings:Default` in `appsettings.json`). Tests don't need Postgres.

Frontend (React 19 + Vite + TS + Tailwind, run from `frontend/`):
```bash
npm run dev     # http://localhost:5173 — open as http://<slug>.localhost:5173
npm run build   # tsc -b && vite build
npm run lint    # oxlint
```

## Architecture

Backend is N-Tier: `Domain` (entities/enums, no deps) → `Application` (interfaces, contracts, settings) → `Infrastructure` (EF Core/Npgsql, service implementations, background jobs, `AddInfrastructure` DI registration) → `Api` (controllers, middleware, `Program.cs`). Interfaces go in `Application/Abstractions` or a feature folder (e.g. `Application/Orders`); implementations in `Infrastructure`, registered in `Infrastructure/DependencyInjection.cs`.

### Multi-tenancy (the core invariant)
Single database, shared schema. Isolation works through these pieces together:
- **Tenant resolution:** `Api/Middleware/TenantResolutionMiddleware.cs` takes the first host label as the tenant slug (`lojaa.localhost` in dev, `lojaa.domain.tld` in prod; `www/api/admin/app` are reserved) and calls `ICurrentTenant.SetTenant`. It runs after auth, before controllers.
- **Global query filter:** in `AppDbContext`, every entity implementing `ITenantEntity` gets `IsSuperAdmin || TenantId == currentTenant.TenantId` automatically. An unresolved tenant sees nothing (safe default). New store-scoped entities must implement `ITenantEntity` to be covered; platform entities (Tenant, Plan, Subscription, Payment, PlatformAdmin, Report, ProhibitedKeyword) intentionally don't.
- **Tenant stamping:** `SaveChanges` fills `TenantId` on added `ITenantEntity` rows if it's `Guid.Empty`.
- **Cross-tenant access** is done by calling `ICurrentTenant.SetSuperAdmin()` in the scope (platform `TenantsController`, `OrderExpirationService`) — not via `IgnoreQueryFilters`.
- **Customer JWTs** carry `sub` and `tenant_id` claims (`MapInboundClaims = false`, role claim is `role`). Controllers must verify the token's `tenant_id` matches the subdomain-resolved tenant (see `OrdersController.TryGetCustomer`).

The frontend relies on the same mechanism: `src/api/client.ts` calls the API on the browser's own hostname with port `VITE_API_PORT` (default 5000), so the subdomain carries through to the API Host header. In production `VITE_API_URL` overrides this.

### Orders and stock
`Infrastructure/Orders/OrderService.cs` creates orders inside a transaction, decrementing stock with a guarded `ExecuteUpdateAsync` (`WHERE StockQuantity >= qty`; 0 rows affected ⇒ insufficient stock) to prevent oversell, then returns a wa.me link (`IWhatsAppLinkBuilder`). `OrderExpirationService` (hosted service, every 5 min) expires PENDING orders past each store's `StoreSettings.OrderExpirationHours` and returns their stock. Customers identify without a password via validated CPF/CNPJ (`POST /api/customers/identify`) and receive a JWT.

### Tests
xUnit in `backend/tests/AppDoLojista.Tests`; `TestDb` builds an `AppDbContext` with a given `CurrentTenant` (`ForTenant`/`SuperAdmin`). Use EF **InMemory** for filter/isolation tests, and **SQLite in-memory** (`OpenSqlite` + `Sqlite`) for anything that needs transactions or `ExecuteUpdate` (InMemory doesn't support them). True parallel-concurrency oversell tests are planned against Postgres.
