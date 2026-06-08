using MTAuth.Domain.Common;

namespace MTAuth.Domain.Users.Events;

public sealed record EmailVerificationRequestedDomainEvent(Guid TenantId, Guid UserId, string Email, DateTimeOffset OccurredAt) : IDomainEvent;
