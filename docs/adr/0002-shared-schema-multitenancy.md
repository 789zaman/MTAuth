# ADR 0002: Shared Database Shared Schema Tenancy

## Status

Accepted

## Context

The requirement is shared database and shared schema. Every tenant-aware table must include `TenantId`, `CreatedAt`, and `UpdatedAt`.

## Decision

Tenant-aware entities implement a common base with `TenantId`, timestamps, and soft delete. EF Core global filters enforce tenant isolation from the resolved `X-Tenant-Id` header.

## Consequences

This minimizes operational overhead and supports straightforward reporting. It requires disciplined indexing and careful administrative operations that intentionally bypass tenant filters.
