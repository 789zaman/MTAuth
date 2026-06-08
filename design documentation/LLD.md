# Low-Level Design: MTAuth

## 1. Folder Placement

```text
src/
  MTAuth.Api/
    Controllers/
    Contracts/
    Program.cs
  MTAuth.Application/
    Auth/
      Register/
      Login/
      Refresh/
      VerifyEmail/
      PasswordReset/
    Tenants/
      CreateTenant/
    Common/
      Abstractions/
      Behaviors/
  MTAuth.Domain/
    Common/
    Tenants/
    Users/
    Rbac/
    Audit/
  MTAuth.Infrastructure/
    Persistence/
      Configurations/
      Repositories/
    Security/
    Tenancy/
    Email/
    Audit/
    Time/
tests/
  MTAuth.Application.Tests/
  MTAuth.IntegrationTests/
design documentation/
  HLD.md
  LLD.md
  sequence-diagrams.md
```

## 2. Layer Rules

| Layer | Can Depend On | Must Not Depend On |
|---|---|---|
| Domain | Nothing internal | Application, Infrastructure, API |
| Application | Domain | Infrastructure, API |
| Infrastructure | Application, Domain | API |
| API | Application, Infrastructure | Domain business decisions in controllers |

## 3. Request Processing Pattern

```mermaid
flowchart LR
    Controller["Controller"] --> Command["Command / Query"]
    Command --> Validator["FluentValidation Validator"]
    Validator --> Handler["MediatR Handler"]
    Handler --> Aggregate["Domain Aggregate"]
    Handler --> Repository["Repository Port"]
    Repository --> DbContext["EF Core DbContext"]
    Handler --> Result["Result / Result<T>"]
    Controller --> Problem["HTTP ProblemDetails or Success"]
```

## 4. Domain Model Details

### Tenant

`Tenant` is an aggregate root.

Responsibilities:

- Maintain tenant identity.
- Enforce tenant name and slug creation rules.
- Raise `TenantCreatedDomainEvent`.

Important fields:

- `Id`
- `Name`
- `Slug`
- `IsActive`
- `CreatedAt`
- `UpdatedAt`

### User

`User` is an aggregate root.

Responsibilities:

- Register user.
- Track email verification state.
- Track failed login attempts and lockout.
- Issue refresh tokens.
- Rotate refresh tokens.
- Create email verification tokens.
- Create password reset tokens.
- Reset password.
- Raise domain events.

Important fields:

- `TenantId`
- `Email`
- `PasswordHash`
- `DisplayName`
- `IsEmailVerified`
- `FailedLoginCount`
- `LockedUntil`

Owned/related collections:

- `RefreshTokens`
- `EmailVerificationTokens`
- `PasswordResetTokens`

### RBAC

Entities:

- `Role`
- `Permission`
- `UserRole`
- `RolePermission`

RBAC is tenant scoped. The current foundation stores role and permission assignments. Permission loading into JWT claims is the next feature slice.

### Audit

`AuditLog` stores tenant-aware structured audit entries.

Fields:

- `TenantId`
- `ActorUserId`
- `Action`
- `Resource`
- `Metadata` as `jsonb`
- `CreatedAt`
- `UpdatedAt`

## 5. Application Use Cases

| Feature | Command | Handler | Validator |
|---|---|---|---|
| Tenant creation | `CreateTenantCommand` | `CreateTenantCommandHandler` | `CreateTenantCommandValidator` |
| Registration | `RegisterUserCommand` | `RegisterUserCommandHandler` | `RegisterUserCommandValidator` |
| Login | `LoginCommand` | `LoginCommandHandler` | `LoginCommandValidator` |
| Refresh token | `RefreshTokenCommand` | `RefreshTokenCommandHandler` | `RefreshTokenCommandValidator` |
| Verify email | `VerifyEmailCommand` | `VerifyEmailCommandHandler` | `VerifyEmailCommandValidator` |
| Request reset | `RequestPasswordResetCommand` | `RequestPasswordResetCommandHandler` | `RequestPasswordResetCommandValidator` |
| Reset password | `ResetPasswordCommand` | `ResetPasswordCommandHandler` | `ResetPasswordCommandValidator` |

## 6. Infrastructure Details

### EF Core

`ApplicationDbContext` owns:

- DbSets
- EF model configuration
- audit timestamp updates
- domain event dispatch after save
- global tenant filters

Tenant-aware filters use the current tenant from `ICurrentTenant`.

### Repositories

Repositories are aggregate-focused:

- `IUserRepository`
- `ITenantRepository`

Implementation:

- `UserRepository`
- `TenantRepository`

### Unit Of Work

`ApplicationDbContext` implements `IUnitOfWork`.

Handlers call:

```csharp
await _unitOfWork.SaveChangesAsync(cancellationToken);
```

### Security

| Interface | Implementation |
|---|---|
| `IPasswordHasher` | `BCryptPasswordHasher` |
| `ITokenService` | `JwtTokenService` |
| `ICurrentTenant` | `HeaderTenantResolver` |

Refresh tokens are returned raw once and stored as SHA-256 hashes.

## 7. Database Tables

| Table | Tenant Scoped | Purpose |
|---|---:|---|
| `auth.tenants` | No | Tenant catalog |
| `auth.users` | Yes | User accounts |
| `auth.refresh_tokens` | Yes | Refresh token rotation |
| `auth.email_verification_tokens` | Yes | Email verification |
| `auth.password_reset_tokens` | Yes | Password reset |
| `auth.roles` | Yes | RBAC roles |
| `auth.permissions` | Yes | RBAC permissions |
| `auth.user_roles` | Yes | User-role assignments |
| `auth.role_permissions` | Yes | Role-permission assignments |
| `auth.audit_logs` | Yes | Audit events |

## 8. Validation Rules

Validation is performed in `ValidationBehavior<TRequest,TResponse>` before handlers execute.

Examples:

- Tenant id must not be empty.
- Email must be valid.
- Password must be at least 12 characters.
- Tenant slug must match `^[a-z0-9-]+$`.

## 9. Error Handling

Business failures return `Result` or `Result<T>`.

Examples:

- `Tenant.NotFound`
- `User.EmailAlreadyRegistered`
- `Auth.InvalidCredentials`
- `Auth.RefreshTokenInvalid`
- `Auth.EmailVerificationInvalid`
- `Auth.PasswordResetInvalid`

Controllers map these errors to HTTP responses using `ProblemDetails`.

## 10. Extensibility Points

| Need | Extension Point |
|---|---|
| Replace BCrypt with Argon2 | Implement `IPasswordHasher` |
| Add SendGrid/SES | Implement `IEmailService` |
| Publish events to RabbitMQ/NATS | Extend `IDomainEventDispatcher` or add outbox |
| Add subdomain tenancy | Add resolver behind `ICurrentTenant` |
| Add permission claims | Add RBAC query service and inject into auth handlers |

