using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common;

public abstract class BaseEntity
{
    // 1. Identity
    public int Id { get; private set; }
    // 2. Audit Trail = تتبع الإنشاء
    public DateOnly CreatedAt { get; private set; }
    public string CreatedBy { get; private set; }
    // 3. تتبعد التعديل
    public DateTime? LastModifiedAt { get; private set; }
    public string? LastModifiedBy { get; private set; }
    // 4. Domian Events Managements 
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected BaseEntity()
    {
        //Id = new int();
        CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow); // عملية تحويل من تاريخ ووقت إلى تاريخ فقط
        CreatedBy = "User.Id";
        this.LastModifiedAt = DateTime.UtcNow;
        this.LastModifiedBy = "My System";
    }

    // methods for Events Managements 
    public void AddDomainEvent(IDomainEvent eventItem) => _domainEvents.Add(eventItem);
    public void RemoveDomainEvent(IDomainEvent eventItem) => _domainEvents.Remove(eventItem);
    public void ClearDomainEvent() => _domainEvents.Clear();

    // This is the "Raise" mechanism
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void SetCreatedAt(DateTime utcNow) => CreatedAt = DateOnly.FromDateTime(utcNow);
    public void SetLastModifiedAt(DateTime utcNow) => LastModifiedAt = utcNow;

}
