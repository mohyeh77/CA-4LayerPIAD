using Domain.Common;
using Domain.Entities;
using Domain.Exceptions;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Aggregates.CustomerAggregate;

public class Customer : BaseEntity, IAggregateRoot
{
    // How can I get some User information from the User class?
    // To get some User information from the User class, you can create a relationship between the Customer and User entities. For example,
    // you can add a property in the Customer class that references the User entity, such as a UserId or a User object. This way,
    // you can access the User information associated with a specific Customer.
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Address Address { get; set; } = new Address(string.Empty, string.Empty, string.Empty);
    public decimal LoyaltyPoints { get; set; } = 0;
    public bool IsVip { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public decimal TotalSpent { get; set; } = 0;

    // Constructor لضمان سلامة البيانات عند الولادة
    public Customer(string fullName, string email, Address shippingAddress)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new GeneralException<Customer>("Full name is required");
        FullName = fullName;
        Email = email;
        Address = shippingAddress;
    }
    // منطق عمل : إضافة نقاط الولاء عند الشراء
    // Business Logic: Add loyalty points when a purchase is made but I think in clean Architecture,
    // this logic should be in the Application layer,
    // not in the Domain layer. The Domain layer should only contain business rules and logic related to the domain itself,
    // while the Application layer should handle use cases and orchestrate interactions between different parts of the system.
    // Therefore, it would be better to move this logic to t    he Application layer where it can be properly managed and tested.
    // However, if you want to keep it in the Domain layer for now, you can implement it as follows:
    // هبقى اعدلها لما اجي اعمل الـ Application Layer
    public void AddPoints(decimal AamountSpent)
    {
        var points = AamountSpent * 0.1m; // 10% of the amount spent as loyalty points
        LoyaltyPoints += points;
    }
    // again , I think this logic should be in the Application layer, not in the Domain layer. The Domain layer should only contain business rules and logic related to the domain itself, while the Application layer should handle use cases and orchestrate interactions between different parts of the system. Therefore, it would be better to move this logic to the Application layer where it can be properly managed and tested. However, if you want to keep it in the Domain layer for now, you can implement it as follows:
    public void UpdateAddress(Address newAddress)
    {
        if (newAddress == null) throw new GeneralException<Customer>("New address cannot be null");
        Address = newAddress;
    }

    #region Interface Implementation
    public int Version => throw new NotImplementedException();

    public void ClearDomainEvents()
    {
        throw new NotImplementedException();
    }

    //public string objIdentity(Type T)
    //{
    //    //if(T == typeof(Customer)) return this;
    //    if(T is Customer) return T.FullName;
    //    if (T is Product) return T.Name;
    //    return string.Empty;
    //}
    #endregion
}
