# Authentication Feature

## Step 1: Requirements

Support registration, login, JWT access tokens, refresh token rotation, email verification, password reset, account lockout, validation, tests, and documentation.

## Step 2: Domain Design

`User` owns login state, refresh tokens, email verification tokens, and password reset tokens. Domain methods record login success/failure, issue and rotate refresh tokens, verify email, and reset passwords.

## Step 3: Database Design

Tenant-aware tables:

- `users`
- `refresh_tokens`
- `email_verification_tokens`
- `password_reset_tokens`

Each includes `TenantId`, `CreatedAt`, `UpdatedAt`, and soft-delete metadata.

## Step 4: API Contract

All auth endpoints are under `/api/v1/auth` and accept `X-Tenant-Id` for tenant resolution.

## Step 5: Application Layer

Each use case has a command, validator, and handler under `src/MTAuth.Application/Auth`.

## Step 6: Infrastructure Layer

EF repositories load aggregates with token collections. BCrypt hashes passwords. JWT service creates access tokens and cryptographic refresh tokens.

## Step 7: Tests

Unit tests cover handlers. Integration tests use `WebApplicationFactory`; Testcontainers PostgreSQL is referenced for database-backed endpoint tests.

## Step 8: Sequence Diagram

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant Handler
    participant User
    participant Db
    Client->>API: POST /api/v1/auth/login
    API->>Handler: LoginCommand
    Handler->>Db: Load user by tenant/email
    Handler->>User: RecordSuccessfulLogin()
    User-->>Handler: Domain events
    Handler->>Db: Save changes
    Handler-->>API: Result<AuthResponse>
    API-->>Client: 200 OK
```
