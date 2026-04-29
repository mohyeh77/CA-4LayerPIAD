using Domain.Common;
using Domain.Events;
using Domain.Exceptions;
using Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Aggregates.ProductAggregate;

public class Product: BaseEntity, IAggregateRoot
{
    // 1. Private setters (encapsulation)
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; }

    public int Version => throw new NotImplementedException();

    public int CategoryId { get; internal set; }

    //2. Constructor has Business Rules)
    public Product (string name, decimal price, int categoryId) // علشان خاطر الrequest  اللي اتطلبت في طبقة الـ Application Features Products Commands CreateProductHandler
    {
        //if (string.IsNullOrWhiteSpace(name))
        //    throw new ProductExeption("اسم المنتج لا يمكن أن يكون فارغاً");
        //if (price <= 0)
        //    throw new ProductExeption("سعر المنتج يا بيه لازم يكون أكبر من الصفر");
        Name = name;
        Description = "Default Description";
        Price = price;
        StockQuantity = 0;
        CategoryId = categoryId;
        IsActive = true;
    }
    public Product(string name, string description, decimal price, int stockQuantity, int categoryId)
    {
        //if (string.IsNullOrWhiteSpace(name))
        //    throw new ProductExeption("اسم المنتج لا يمكن أن يكون فارغاً");

        //if (price <= 0)
        //    throw new ProductExeption("سعر المنتج يا بيه لازم يكون أكبر من الصفر");
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
        IsActive = true;
    }

    // 4. Domain Logic Methods
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice <= 0) throw new ProductExeption("السعر غير صالح للاستخدام الأدمي");
        if ((newPrice * 0.5m) >= (this.Price / 2)) throw new ProductExeption("لا يجوز زيادة سعر المنتج بنصف ثمنه مرة واحدة");
        this.Price = newPrice;
    }
    public void ReduceStock(int quantity)
    {
        if (quantity <= 0) throw new ProductExeption("الكمية المطلوبة يجب أن تكون أكبر من الصفر");
        if (StockQuantity < quantity) throw new ProductOutOfStockSpec(this.Name);
        this.StockQuantity -= quantity;
        // fire the Event from Domain
        if(StockQuantity <5)
        {
           AddDomainEvent(new LowStockEvent(this.Id, this.StockQuantity));
        }
    }
    public  void Restock(int quantity)
    {
        if (quantity <= 0) throw new ProductExeption("الكمية المضافة يجب أن تكون إيجابية");
        this.StockQuantity += quantity;
    }
    public void Deactivate()
    {
        IsActive = false;
    }

    public void ClearDomainEvents()
    {
        throw new NotImplementedException();
    }
    public static Product Create(string name, decimal price, int categoryId)
    {
        var product = new Product(name, "Default Description", price, 0, categoryId);
        // هو أنا لازم أضيف الحدث هنا ولا في الكونستركتور؟
        product.AddDomainEvent(new ProductCreatedDomainEvent(product.Id, product.Name, product.Price, product.CategoryId));
        product.RaiseDomainEvent(new ProductCreatedDomainEvent(product.Id, product.Name, product.Price, product.CategoryId));
        return product;
    }
}
