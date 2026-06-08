using Microsoft.Extensions.Logging;
using MTAuth.Domain.Common;

namespace MTAuth.Infrastructure.Persistence;

public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(ILogger<DomainEventDispatcher> logger)
    {
        _logger = logger;
    }

    public Task DispatchAsync(IEnumerable<Entity> entities, CancellationToken cancellationToken)
    {
        foreach (var entity in entities)
        {
            foreach (var domainEvent in entity.DomainEvents)
            {
                _logger.LogInformation("Domain event {DomainEvent} occurred at {OccurredAt}", domainEvent.GetType().Name, domainEvent.OccurredAt);
            }

            entity.ClearDomainEvents();
        }

        return Task.CompletedTask;
    }
}
