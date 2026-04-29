using Domain.Common;

public record OrderCreatedDomainEvent(int OrderId) : IDomainEvent
{
    // What should I do Here!
    public int Id => new int();
    public DateTime OccurredOn => DateTime.UtcNow;
}