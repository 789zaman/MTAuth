# MTAuth Development Instructions

Explain the architecture first. Explain why the design is chosen. Show folder placement of every file.

When implementing a feature:

1. Requirements
2. Domain Design
3. Database Design
4. API Contract
5. Application Layer
6. Infrastructure Layer
7. Tests
8. Documentation

Rules:

- Follow Clean Architecture strictly.
- Follow CQRS.
- Follow DDD principles.
- Do not place business logic in controllers.
- Use MediatR for all use cases.
- Use FluentValidation for every command.
- Create unit tests for every handler.
- Create integration tests for every endpoint.
- Use the Result Pattern.
- Use async/await everywhere.
- Use PostgreSQL best practices.
- Use TenantId filtering globally.
- Use soft delete where applicable.
- Use Domain Events for side effects.
- Generate XML documentation comments.
- Use structured logging.
- Keep code production ready.
