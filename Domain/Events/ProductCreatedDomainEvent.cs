using Domain.Common;

namespace Domain.Events;

public record ProductCreatedDomainEvent(Guid ProductId, string Name, decimal Price, int CategoryId) : IDomainEvent
{
    public Guid Id => throw new NotImplementedException();

    public DateTime OccurredOn => throw new NotImplementedException();
}