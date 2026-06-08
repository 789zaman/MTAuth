using MTAuth.Domain.Common;

namespace MTAuth.Domain.Tenants.Events;

public sealed record TenantCreatedDomainEvent(Guid TenantId, string Slug, DateTimeOffset OccurredAt) : IDomainEvent;
