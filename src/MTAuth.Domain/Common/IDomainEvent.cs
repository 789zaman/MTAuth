namespace MTAuth.Domain.Common;

/// <summary>
/// Marker for facts raised by aggregates after a state transition.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Gets the UTC date and time when the event occurred.
    /// </summary>
    DateTimeOffset OccurredAt { get; }
}
