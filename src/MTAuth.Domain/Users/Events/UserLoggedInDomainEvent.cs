using MTAuth.Domain.Common;

namespace MTAuth.Domain.Users.Events;

public sealed record UserLoggedInDomainEvent(Guid TenantId, Guid UserId, DateTimeOffset OccurredAt) : IDomainEvent;
