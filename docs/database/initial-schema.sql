create schema if not exists auth;

create table auth.tenants (
    id uuid primary key,
    name varchar(160) not null,
    slug varchar(80) not null unique,
    is_active boolean not null,
    created_at timestamptz not null,
    updated_at timestamptz not null
);

create table auth.users (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    email varchar(320) not null,
    password_hash varchar(512) not null,
    display_name varchar(120) not null,
    is_email_verified boolean not null,
    failed_login_count integer not null,
    locked_until timestamptz null,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, email)
);

create table auth.refresh_tokens (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    user_id uuid not null references auth.users(id) on delete cascade,
    token_hash varchar(128) not null,
    expires_at timestamptz not null,
    revoked_at timestamptz null,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, user_id, token_hash)
);

create table auth.email_verification_tokens (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    user_id uuid not null references auth.users(id) on delete cascade,
    token_hash varchar(128) not null,
    expires_at timestamptz not null,
    consumed_at timestamptz null,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, user_id, token_hash)
);

create table auth.password_reset_tokens (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    user_id uuid not null references auth.users(id) on delete cascade,
    token_hash varchar(128) not null,
    expires_at timestamptz not null,
    consumed_at timestamptz null,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, user_id, token_hash)
);

create table auth.roles (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    name varchar(120) not null,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, name)
);

create table auth.permissions (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    name varchar(160) not null,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, name)
);

create table auth.user_roles (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    user_id uuid not null references auth.users(id) on delete cascade,
    role_id uuid not null references auth.roles(id) on delete cascade,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, user_id, role_id)
);

create table auth.role_permissions (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    role_id uuid not null references auth.roles(id) on delete cascade,
    permission_id uuid not null references auth.permissions(id) on delete cascade,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false,
    unique (tenant_id, role_id, permission_id)
);

create table auth.audit_logs (
    id uuid primary key,
    tenant_id uuid not null references auth.tenants(id),
    actor_user_id uuid null,
    action varchar(160) not null,
    resource varchar(160) not null,
    metadata jsonb null,
    created_at timestamptz not null,
    updated_at timestamptz not null,
    is_deleted boolean not null default false
);

create index ix_users_tenant_id_created_at on auth.users (tenant_id, created_at);
create index ix_refresh_tokens_tenant_user_expires on auth.refresh_tokens (tenant_id, user_id, expires_at);
create index ix_audit_logs_tenant_created_at on auth.audit_logs (tenant_id, created_at);
