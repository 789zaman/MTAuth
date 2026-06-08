# Tenant Management Feature

Tenant creation is implemented through `CreateTenantCommand`, `CreateTenantCommandValidator`, and `CreateTenantCommandHandler`.

```mermaid
sequenceDiagram
    participant Admin
    participant API
    participant Handler
    participant Tenant
    participant Db
    Admin->>API: POST /api/v1/tenants
    API->>Handler: CreateTenantCommand
    Handler->>Db: Check slug uniqueness
    Handler->>Tenant: Create(name, slug)
    Handler->>Db: Save tenant
    API-->>Admin: 201 Created
```
