using MTAuth.Domain.Common;

namespace MTAuth.Domain.Users.Events;

public sealed record RefreshTokenRotatedDomainEvent(Guid TenantId, Guid UserId, DateTimeOffset OccurredAt) : IDomainEvent;
