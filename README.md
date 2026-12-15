# App do Lojista — Plataforma SaaS Multi-Loja

Plataforma onde qualquer lojista cria sua loja, cadastra catálogo e recebe pedidos
via WhatsApp, pagando uma mensalidade. A plataforma **não processa o pagamento das
vendas** — organiza catálogo, carrinho e a intenção de compra (fechada por fora, via
Pix/WhatsApp). Ver `docs/` (PRD, Plano de Negócio, Planner) para o produto completo.

## Arquitetura

- **Backend:** C# / .NET 8 (Web API), N-Tier (Domain → Application → Infrastructure → Api), EF Core + PostgreSQL.
- **Frontend:** React + Vite + TypeScript + Tailwind CSS.
- **Multi-tenancy:** uma base, `tenant_id` em toda entidade de loja, **global query filter**
  no `AppDbContext` e resolução do tenant pelo **subdomínio** (middleware). É a defesa
  primária de isolamento entre lojas.

```
backend/
  src/
    AppDoLojista.Domain          # entidades + enums (sem dependências)
    AppDoLojista.Application      # abstrações (ICurrentTenant)
    AppDoLojista.Infrastructure   # AppDbContext (filtro global), CurrentTenant, EF
    AppDoLojista.Api              # middleware de subdomínio, controllers, Program.cs
frontend/                         # storefront React/Vite
docs/                             # PRD, Plano de Negócio, Planner
```

## Pré-requisitos

- .NET 8 SDK
- Node.js 20+
- PostgreSQL 14+

## Backend — rodar

```bash
cd backend
# Ajuste a connection string em src/AppDoLojista.Api/appsettings.json (ConnectionStrings:Default)
dotnet restore

# Gerar a migration inicial (o AppDbContext usa uma fábrica de design-time):
dotnet ef migrations add InitialCreate \
  --project src/AppDoLojista.Infrastructure \
  --startup-project src/AppDoLojista.Api

# Aplicar no banco:
dotnet ef database update \
  --project src/AppDoLojista.Infrastructure \
  --startup-project src/AppDoLojista.Api

dotnet run --project src/AppDoLojista.Api   # http://localhost:5000  (Swagger em /swagger)
```

> Precisa do `dotnet-ef`? `dotnet tool install --global dotnet-ef`.

## Frontend — rodar

```bash
cd frontend
npm install
npm run dev   # http://localhost:5173
```

## Testando o isolamento multi-tenant (manual)

1. Suba API e banco. Crie duas lojas:
   ```bash
   curl -X POST http://localhost:5000/api/platform/tenants -H "Content-Type: application/json" \
     -d '{"slug":"lojaa","name":"Loja A"}'
   curl -X POST http://localhost:5000/api/platform/tenants -H "Content-Type: application/json" \
     -d '{"slug":"lojab","name":"Loja B"}'
   ```
2. Crie um produto em cada loja usando o subdomínio no Host:
   ```bash
   curl -X POST http://lojaa.localhost:5000/api/products -H "Content-Type: application/json" \
     -d '{"name":"Produto A","price":99.9,"stockQuantity":10}'
   curl -X POST http://lojab.localhost:5000/api/products -H "Content-Type: application/json" \
     -d '{"name":"Produto B","price":49.9,"stockQuantity":5}'
   ```
3. Liste — cada loja só enxerga o próprio catálogo:
   ```bash
   curl http://lojaa.localhost:5000/api/products   # só Produto A
   curl http://lojab.localhost:5000/api/products   # só Produto B
   ```

> `*.localhost` resolve para 127.0.0.1 na maioria dos sistemas. No frontend, acesse
> `http://lojaa.localhost:5173` para a vitrine da Loja A.

## Testes

```bash
cd backend
dotnet test
```

- `MultiTenantIsolationTests` — isolamento entre lojas (loja A não vê dados da loja B;
  super-admin vê todos; tenant não resolvido não vê nada). Rodam com EF InMemory.
- `StockOversellTests` — o decremento de estoque é guardado contra oversell (SQLite).
  O teste de concorrência real (paralelo) roda contra Postgres — ver Planner/Fase 6.

## Status

**Fase 1 — fundação multi-tenant (concluída):** entidades do PRD, global query filter,
middleware de subdomínio, endpoints de demonstração, testes de isolamento.

**Fase 2 — loja (em andamento):**
- Identificação do cliente sem senha (CPF/CNPJ validado + JWT) — `POST /api/customers/identify`
- Pedido com **decremento atômico de estoque** (transação + guarda contra oversell) e link
  do WhatsApp — `POST /api/orders`
- "Meus Pedidos" — `GET /api/orders/mine`
- Job em background que expira pedidos PENDING vencidos e devolve o estoque

Próximas: carrinho no storefront, upload de imagens (R2), painel do lojista, onboarding +
billing Asaas, super-admin + trust & safety. Ver `docs/Planner-do-Projeto.md`.
