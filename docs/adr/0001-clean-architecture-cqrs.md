# ADR 0001: Clean Architecture and CQRS

## Status

Accepted

## Context

The platform must support tenant isolation, auth workflows, audit logging, domain events, and future event-driven side effects without controller business logic.

## Decision

Use Clean Architecture with Domain, Application, Infrastructure, and API projects. Use MediatR commands/queries for every use case and FluentValidation for request validation.

## Consequences

Use cases stay testable without HTTP or database concerns. The tradeoff is additional files per feature, which is acceptable for an identity platform where correctness and evolvability matter more than file count.
