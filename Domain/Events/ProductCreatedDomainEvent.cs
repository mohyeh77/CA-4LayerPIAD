using Domain.Common;

namespace Domain.Events;

public record ProductCreatedDomainEvent(int ProductId, string Name, decimal Price, int CategoryId) : IDomainEvent
{
    public int Id => throw new NotImplementedException();

    public DateTime OccurredOn => throw new NotImplementedException();
}