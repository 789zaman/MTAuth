using MTAuth.Domain.Common;

namespace MTAuth.Infrastructure.Persistence;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<Entity> entities, CancellationToken cancellationToken);
}
