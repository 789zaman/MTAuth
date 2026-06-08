using MTAuth.Domain.Common;

namespace MTAuth.Domain.Users.Events;

public sealed record UserRegisteredDomainEvent(Guid TenantId, Guid UserId, string Email, DateTimeOffset OccurredAt) : IDomainEvent;
