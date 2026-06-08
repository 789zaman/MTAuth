# High-Level Design: MTAuth

## 1. Purpose

MTAuth is a scalable, multi-tenant authentication and authorization platform similar in spirit to Auth0 or Keycloak. It provides tenant management, user registration, login, JWT authentication, refresh token rotation, email verification, password reset, RBAC, audit logging, and event-driven extension points.

## 2. Architectural Style

The system uses Clean Architecture with CQRS and DDD.

```mermaid
flowchart TB
    Client["Client Applications"] --> API["MTAuth.Api"]
    API --> App["MTAuth.Application"]
    App --> Domain["MTAuth.Domain"]
    Infra["MTAuth.Infrastructure"] --> App
    Infra --> Domain
    API --> Infra

    Infra --> Postgres["PostgreSQL"]
    Infra --> Redis["Redis"]
    Infra --> Broker["RabbitMQ/NATS"]
    Infra --> Email["Email Provider"]
    API --> OTel["OpenTelemetry"]
    API --> Logs["Serilog Logs"]
```

## 3. Why This Design

Clean Architecture keeps business rules independent from ASP.NET Core, EF Core, PostgreSQL, email vendors, and message brokers. CQRS gives every feature an explicit use case boundary through commands, queries, validators, and handlers. DDD keeps authentication behavior inside domain aggregates instead of scattering it across controllers or services.

The tradeoff is more files per feature. That is intentional for an identity platform because correctness, testability, auditability, and long-term change safety matter more than minimal file count.

## 4. System Context

```mermaid
flowchart LR
    SPA["SPA / Mobile / Backend Client"] -->|REST + JWT| API["MTAuth API"]
    Admin["Admin Portal"] -->|Tenant + RBAC APIs| API
    API --> DB["PostgreSQL Shared DB / Shared Schema"]
    API --> Cache["Redis"]
    API --> MQ["RabbitMQ or NATS"]
    API --> Mail["SMTP / SendGrid / SES / Mailgun"]
    API --> Obs["Logs, Traces, Metrics"]
```

## 5. Major Components

| Component | Responsibility |
|---|---|
| `MTAuth.Api` | HTTP endpoints, authentication middleware, rate limiting, OpenAPI, request/response mapping |
| `MTAuth.Application` | CQRS commands/queries, handlers, validators, ports/interfaces |
| `MTAuth.Domain` | Aggregates, entities, domain events, result pattern, business invariants |
| `MTAuth.Infrastructure` | EF Core, repositories, unit of work, JWT, BCrypt, tenant resolution, audit, email, event dispatch |
| PostgreSQL | Durable identity, tenant, token, RBAC, audit data |
| Redis | Future distributed cache, rate limiting, session/token metadata |
| RabbitMQ/NATS | Future async event publishing and integration events |
| Email Provider | Email verification and password reset delivery |

## 6. Deployment View

```mermaid
flowchart TB
    subgraph DockerHost["Docker / Kubernetes Node"]
        API["MTAuth.Api Container"]
        Worker["Future Worker Container"]
        Redis["Redis Container"]
        Rabbit["RabbitMQ Container"]
        Postgres["PostgreSQL Container"]
    end

    API --> Postgres
    API --> Redis
    API --> Rabbit
    Worker --> Rabbit
    Worker --> Postgres
    API --> ExternalEmail["External Email Provider"]
```

## 7. Multi-Tenancy Model

MTAuth uses a shared database and shared schema.

Every tenant-aware table includes:

- `TenantId`
- `CreatedAt`
- `UpdatedAt`
- `IsDeleted` where soft delete applies

Tenant resolution currently supports:

- Header based: `X-Tenant-Id`

Future support:

- Subdomain based tenant resolution

Tenant isolation is enforced through EF Core global query filters and composite indexes such as `(TenantId, Email)`.

## 8. Security Design

| Concern | Design |
|---|---|
| Password storage | BCrypt hashing through `IPasswordHasher` |
| Access tokens | JWT signed by configured symmetric key |
| Refresh tokens | Random cryptographic token, hash stored in database |
| Refresh rotation | Old token revoked, new token issued |
| Email verification | One-time hashed verification token |
| Password reset | One-time hashed reset token |
| Account lockout | Failed login counter and `LockedUntil` |
| Rate limiting | ASP.NET Core rate limiter policy |
| Audit | Tenant-aware audit log table |

## 9. Observability

```mermaid
flowchart LR
    API["MTAuth.Api"] --> Logs["Structured Logs via Serilog"]
    API --> Traces["OpenTelemetry Traces"]
    API --> Metrics["Future OpenTelemetry Metrics"]
    Logs --> Sink["Console / File / Seq / ELK"]
    Traces --> Collector["OTel Collector"]
```

## 10. API Surface

Current implemented endpoints:

- `POST /api/v1/tenants`
- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/verify-email`
- `POST /api/v1/auth/password-reset/request`
- `POST /api/v1/auth/password-reset/confirm`

## 11. High-Level Data Model

```mermaid
erDiagram
    TENANTS ||--o{ USERS : owns
    TENANTS ||--o{ ROLES : owns
    TENANTS ||--o{ PERMISSIONS : owns
    USERS ||--o{ REFRESH_TOKENS : has
    USERS ||--o{ EMAIL_VERIFICATION_TOKENS : has
    USERS ||--o{ PASSWORD_RESET_TOKENS : has
    USERS ||--o{ USER_ROLES : assigned
    ROLES ||--o{ USER_ROLES : includes
    ROLES ||--o{ ROLE_PERMISSIONS : grants
    PERMISSIONS ||--o{ ROLE_PERMISSIONS : included
    TENANTS ||--o{ AUDIT_LOGS : records
```

