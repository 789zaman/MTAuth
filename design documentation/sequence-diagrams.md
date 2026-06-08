# MTAuth Sequence Diagrams

## 1. Tenant Creation

```mermaid
sequenceDiagram
    participant Client
    participant API as TenantsController
    participant MediatR
    participant Validator as CreateTenantCommandValidator
    participant Handler as CreateTenantCommandHandler
    participant Repo as TenantRepository
    participant Tenant
    participant Db as ApplicationDbContext

    Client->>API: POST /api/v1/tenants
    API->>MediatR: Send(CreateTenantCommand)
    MediatR->>Validator: Validate
    Validator-->>MediatR: Valid
    MediatR->>Handler: Handle
    Handler->>Repo: ExistsBySlugAsync(slug)
    Repo->>Db: Query tenants
    Db-->>Repo: false
    Handler->>Tenant: Create(name, slug)
    Tenant-->>Handler: Result<Tenant>
    Handler->>Repo: AddAsync(tenant)
    Handler->>Db: SaveChangesAsync()
    Db-->>Handler: Saved
    Handler-->>MediatR: Result<Guid>
    MediatR-->>API: Result<Guid>
    API-->>Client: 201 Created
```

## 2. User Registration

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant MediatR
    participant Validator as RegisterUserCommandValidator
    participant Handler as RegisterUserCommandHandler
    participant TenantRepo
    participant UserRepo
    participant Hasher as BCryptPasswordHasher
    participant TokenService as JwtTokenService
    participant User
    participant Db as ApplicationDbContext
    participant Email as EmailService

    Client->>API: POST /api/v1/auth/register + X-Tenant-Id
    API->>MediatR: Send(RegisterUserCommand)
    MediatR->>Validator: Validate
    Validator-->>MediatR: Valid
    MediatR->>Handler: Handle
    Handler->>TenantRepo: GetByIdAsync(tenantId)
    TenantRepo-->>Handler: Tenant
    Handler->>UserRepo: ExistsByEmailAsync(tenantId, email)
    UserRepo-->>Handler: false
    Handler->>Hasher: Hash(password)
    Hasher-->>Handler: passwordHash
    Handler->>User: Register(tenantId, email, passwordHash, displayName)
    User-->>Handler: Result<User>
    Handler->>TokenService: CreateRefreshToken()
    TokenService-->>Handler: refreshToken
    Handler->>TokenService: HashToken(refreshToken)
    Handler->>User: IssueRefreshToken(hash)
    Handler->>TokenService: CreateRefreshToken()
    TokenService-->>Handler: verificationToken
    Handler->>User: CreateEmailVerification(hash)
    Handler->>UserRepo: AddAsync(user)
    Handler->>Db: SaveChangesAsync()
    Db-->>Handler: Saved + domain events dispatched
    Handler->>Email: SendEmailVerificationAsync(email, verificationToken)
    Handler->>TokenService: CreateAccessToken(...)
    Handler-->>API: Result<AuthResponse>
    API-->>Client: 201 Created
```

## 3. Login

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant MediatR
    participant Validator as LoginCommandValidator
    participant Handler as LoginCommandHandler
    participant UserRepo
    participant Hasher as BCryptPasswordHasher
    participant User
    participant TokenService as JwtTokenService
    participant Db as ApplicationDbContext

    Client->>API: POST /api/v1/auth/login + X-Tenant-Id
    API->>MediatR: Send(LoginCommand)
    MediatR->>Validator: Validate
    Validator-->>MediatR: Valid
    MediatR->>Handler: Handle
    Handler->>UserRepo: GetByEmailAsync(tenantId, email)
    UserRepo-->>Handler: User
    Handler->>Hasher: Verify(password, passwordHash)
    Hasher-->>Handler: true
    Handler->>User: RecordSuccessfulLogin(now)
    User-->>Handler: Result
    Handler->>TokenService: CreateRefreshToken()
    Handler->>TokenService: HashToken(refreshToken)
    Handler->>User: IssueRefreshToken(hash)
    Handler->>Db: SaveChangesAsync()
    Db-->>Handler: Saved + domain events dispatched
    Handler->>TokenService: CreateAccessToken(...)
    Handler-->>API: Result<AuthResponse>
    API-->>Client: 200 OK
```

## 4. Failed Login And Lockout

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant Handler as LoginCommandHandler
    participant UserRepo
    participant Hasher
    participant User
    participant Db as ApplicationDbContext

    Client->>API: POST /api/v1/auth/login
    API->>Handler: LoginCommand via MediatR
    Handler->>UserRepo: GetByEmailAsync(tenantId, email)
    UserRepo-->>Handler: User
    Handler->>Hasher: Verify(password, passwordHash)
    Hasher-->>Handler: false
    Handler->>User: RecordFailedLogin(now, threshold, duration)
    User->>User: Increment FailedLoginCount
    alt FailedLoginCount >= threshold
        User->>User: Set LockedUntil
    end
    Handler->>Db: SaveChangesAsync()
    Handler-->>API: Result failure Auth.InvalidCredentials
    API-->>Client: 401 Unauthorized
```

## 5. Refresh Token Rotation

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant Handler as RefreshTokenCommandHandler
    participant UserRepo
    participant TokenService
    participant User
    participant Db as ApplicationDbContext

    Client->>API: POST /api/v1/auth/refresh + X-Tenant-Id
    API->>Handler: RefreshTokenCommand via MediatR
    Handler->>UserRepo: GetByIdAsync(tenantId, userId)
    UserRepo-->>Handler: User with RefreshTokens
    Handler->>TokenService: HashToken(refreshToken)
    Handler->>User: RotateRefreshToken(current, nextHash, nextExpiry, now)
    User->>User: Revoke old token
    User->>User: Add new refresh token
    User-->>Handler: Result
    Handler->>Db: SaveChangesAsync()
    Handler->>TokenService: CreateAccessToken(...)
    Handler-->>API: Result<AuthResponse>
    API-->>Client: 200 OK with new access + refresh tokens
```

## 6. Email Verification

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant Handler as VerifyEmailCommandHandler
    participant UserRepo
    participant TokenService
    participant User
    participant Db as ApplicationDbContext

    Client->>API: POST /api/v1/auth/verify-email
    API->>Handler: VerifyEmailCommand via MediatR
    Handler->>UserRepo: GetByIdAsync(tenantId, userId)
    UserRepo-->>Handler: User with EmailVerificationTokens
    Handler->>TokenService: HashToken(token)
    Handler->>User: VerifyEmail(token, now)
    User->>User: Consume token
    User->>User: Set IsEmailVerified = true
    Handler->>Db: SaveChangesAsync()
    Handler-->>API: Result success
    API-->>Client: 204 No Content
```

## 7. Password Reset Request

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant Handler as RequestPasswordResetCommandHandler
    participant UserRepo
    participant TokenService
    participant User
    participant Db as ApplicationDbContext
    participant Email as EmailService

    Client->>API: POST /api/v1/auth/password-reset/request
    API->>Handler: RequestPasswordResetCommand via MediatR
    Handler->>UserRepo: GetByEmailAsync(tenantId, email)
    alt User exists
        UserRepo-->>Handler: User
        Handler->>TokenService: CreateRefreshToken()
        Handler->>TokenService: HashToken(token)
        Handler->>User: CreatePasswordReset(hash, expiry, now)
        Handler->>Db: SaveChangesAsync()
        Handler->>Email: SendPasswordResetAsync(email, token)
    else User missing
        UserRepo-->>Handler: null
    end
    Handler-->>API: Result success
    API-->>Client: 204 No Content
```

## 8. Password Reset Confirm

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant Handler as ResetPasswordCommandHandler
    participant UserRepo
    participant TokenService
    participant Hasher
    participant User
    participant Db as ApplicationDbContext

    Client->>API: POST /api/v1/auth/password-reset/confirm
    API->>Handler: ResetPasswordCommand via MediatR
    Handler->>UserRepo: GetByIdAsync(tenantId, userId)
    UserRepo-->>Handler: User with PasswordResetTokens
    Handler->>TokenService: HashToken(token)
    Handler->>Hasher: Hash(newPassword)
    Handler->>User: ResetPassword(token, passwordHash, now)
    User->>User: Consume reset token
    User->>User: Update PasswordHash
    User->>User: Clear lockout state
    Handler->>Db: SaveChangesAsync()
    Handler-->>API: Result success
    API-->>Client: 204 No Content
```

## 9. Tenant Resolution And Global Filtering

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant Resolver as HeaderTenantResolver
    participant Db as ApplicationDbContext
    participant EF as EF Core Query Filter
    participant Postgres

    Client->>API: Request with X-Tenant-Id
    API->>Resolver: Read current tenant
    Resolver-->>API: tenantId
    API->>Db: Execute tenant-aware query
    Db->>EF: Apply global filter
    EF->>Postgres: WHERE tenant_id = @tenantId AND is_deleted = false
    Postgres-->>EF: Filtered rows
    EF-->>Db: Tenant-scoped result
    Db-->>API: Data
```

## 10. Domain Event Dispatch

```mermaid
sequenceDiagram
    participant Handler
    participant Aggregate as Domain Aggregate
    participant Db as ApplicationDbContext
    participant Dispatcher as DomainEventDispatcher
    participant Logger
    participant Broker as Future RabbitMQ/NATS Outbox

    Handler->>Aggregate: Execute domain behavior
    Aggregate->>Aggregate: Raise domain events
    Handler->>Db: SaveChangesAsync()
    Db->>Db: Persist aggregate changes
    Db->>Dispatcher: DispatchAsync(domainEntities)
    Dispatcher->>Logger: Log domain event
    Dispatcher-->>Broker: Future publish via outbox
    Dispatcher->>Aggregate: ClearDomainEvents()
    Db-->>Handler: Save complete
```

