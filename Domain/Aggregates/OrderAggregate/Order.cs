using Domain.Common;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Aggregates.OrderAggregate;

public class Order : BaseEntity, IAggregateRoot
{
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public Address? ShippingAddresss { get; private set; }
    public int Version => throw new NotImplementedException();
    public void ClearDomainEvents()
    {
        throw new NotImplementedException();
    }
    // دي دالة علشان لما نعمل Order جديد نبعته Event اسمه OrderCreatedDomainEvent
    public void AfterCreated() { 
        this.RaiseDomainEvent(new OrderCreatedDomainEvent(this.Id));
    }
}
