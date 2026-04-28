using Domain.Common;

public record OrderCreatedDomainEvent(Guid OrderId) : IDomainEvent
{
    // What should I do Here!
    public Guid Id => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
}