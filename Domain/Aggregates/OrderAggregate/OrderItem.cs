using Domain.Common;
using Domain.Exceptions;

/*
 * لاحظ أننا وضعنا UnitPrice داخل الـ OrderItem. المبتدئ قد يكتفي بـ ProductId ويجلب السعر من كلاس الـ Product.
لكن السنيور يعرف: أن سعر المنتج قد يتغير غداً، لكن الفاتورة القديمة يجب أن تحتفظ بالسعر الذي اشترى به العميل فعلياً.

ب. الـ internal Constructor
باستخدام internal (إذا كان الكلاسين في نفس المشروع)، أنت تمنع أي طبقة أخرى (مثل الـ Application Layer) من إنشاء OrderItem بشكل مستقل. أنت تجبرهم على استخدام order.AddItem(...).

ج. فك الارتباط (Decoupling)
نحن نخزن ProductId كـ Guid وليس كـ Product object.

القاعدة: الـ Aggregates تشير إلى بعضها البعض عن طريق الـ Identity (ID) فقط، وليس عن طريق الـ Navigation Properties الكاملة. هذا يجعل النظام قابلاً للتقسيم إلى Microservices مستقبلاً.
 */

namespace Domain.Aggregates.OrderAggregate
{
    public class OrderItem: BaseEntity
    {
        // نستخدم الـ ID الخاص بالمنتج وليس كائن المنتج نفسه لفك الارتباط بين الـ Aggregates
        public int ProductId { get; private set; }
        public string ProductName { get; private set; } = string.Empty;
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        // Constructor
        public OrderItem() { } // Parameterless constructor for EF Core
        internal OrderItem(int productId, string productName, decimal unitPrice, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
            if (unitPrice <= 0) throw new ArgumentException("Unit price must be greater than zero.");
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
        // a method to update the quantity of the order item only Aggregate Root can update the quantity of the order item
        internal void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0) throw new InvalidQuantityException("Quantity must be greater than zero.");
            Quantity = newQuantity;
        }
    }
}
