using Domain.Common;

public record OrderCreatedDomainEvent(Guid OrderId) : IDomainEvent
{
    public Guid Id => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
}