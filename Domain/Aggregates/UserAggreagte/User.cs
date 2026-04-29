using Domain.Common;
using Domain.Events;
using Domain.ValueObjects;

namespace Domain.Aggregates.UserAggreagte;

public class User: BaseEntity, IAggregateRoot
{
    // regarding to the Archtitecture principles, we should implement this class
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Address Address1 { get; set; } = new Address(string.Empty, string.Empty, string.Empty);
    public Address? Address2 { get; set; } // optional address user don't have to provide it
    public bool IsVip { get; internal set; }
    public decimal TotalSpent { get; internal set; } = 0;

    public int Version => throw new NotImplementedException();

    // Create a constructor to initialize the User object
    public User(string name, string email)
    {
        //if (string.IsNullOrWhiteSpace(Name)) throw new ArgumentException("Name is required");
        this.Name = name;
        this.Email = email;
        this.IsVip = false;
        this.TotalSpent = 0;
    }
    // منطق العمل: الترقية لـ VIP يتم داخل الـ Entity نفسه [4]
    public void AddPurchaseAmount(decimal amount)
    {
        if (amount <= 0) return;
        this.TotalSpent += amount;
        this.CheckUpgradeStatus();
    }
    private void CheckUpgradeStatus()
    {
        // قاعدة عمل: إذا صرف أكثر من 10,000 يصبح VIP [5]
        if (TotalSpent >= 10000 && !IsVip)
        {
            IsVip = true;
            // How to raise a domain event in DDD?

            // إطلاق حدث دومين (Domain Event) لإبلاغ النظام [6, 7]
            AddDomainEvent(new UserUpgradedToVipEvent(Id));
        }
    }
    public void ClearDomainEvents()
    {
        throw new NotImplementedException();
    }
}
