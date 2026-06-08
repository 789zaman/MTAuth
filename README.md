# MTAuth

Scalable multi-tenant authentication platform scaffolded for .NET 9, PostgreSQL, EF Core, MediatR, FluentValidation, Serilog, OpenTelemetry, Redis, and RabbitMQ.

## Architecture

MTAuth uses Clean Architecture:

- `MTAuth.Domain`: aggregates, entities, result pattern, and domain events.
- `MTAuth.Application`: CQRS commands, handlers, validators, and ports.
- `MTAuth.Infrastructure`: EF Core, PostgreSQL mappings, repositories, unit of work, JWT, BCrypt, tenant resolution, audit, and email adapters.
- `MTAuth.Api`: HTTP contracts/controllers, auth middleware, rate limiting, logging, and OpenAPI.

The design keeps business rules in aggregates and handlers. Controllers only translate HTTP to MediatR requests and map `Result` failures to HTTP problem responses.

## Tradeoffs

Shared database/shared schema keeps operations simple and cost efficient for many tenants. The cost is stricter discipline: every tenant-aware table has `TenantId`, timestamps, soft delete where applicable, and global EF filters.

BCrypt is selected because it is widely supported in .NET and simple to operate. Argon2 can replace the `IPasswordHasher` adapter later without changing handlers.

RabbitMQ and Redis packages are present as infrastructure dependencies; this first slice logs domain events and leaves durable outbox publishing as the next hardening step.

## Folder Placement

- API controllers: `src/MTAuth.Api/Controllers`
- API request contracts: `src/MTAuth.Api/Contracts`
- Commands/queries: `src/MTAuth.Application/<Feature>/<UseCase>`
- Validators: beside each command
- Handlers: beside each command
- Ports: `src/MTAuth.Application/Common/Abstractions`
- Aggregates/entities: `src/MTAuth.Domain`
- EF mappings/repositories: `src/MTAuth.Infrastructure/Persistence`
- Security adapters: `src/MTAuth.Infrastructure/Security`
- ADRs: `docs/adr`
- Feature docs: `docs/features`
- Database design SQL: `docs/database/initial-schema.sql`

## Current API

- `POST /api/v1/tenants`
- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/verify-email`
- `POST /api/v1/auth/password-reset/request`
- `POST /api/v1/auth/password-reset/confirm`

Tenant-aware endpoints require `X-Tenant-Id`.

## Local Run

```powershell
docker compose up -d postgres redis rabbitmq
dotnet ef database update --project src/MTAuth.Infrastructure --startup-project src/MTAuth.Api
dotnet run --project src/MTAuth.Api
```

OpenAPI is exposed at `/openapi/v1.json` in development.
