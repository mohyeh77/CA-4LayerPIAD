using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Aggregates.OrderAggregate;

public interface IOrderRepository: IRepository<Order>
{
    // هنا نضع العمليات الخاصة بالطلب فقط والتي لا توجد في الـ Generic
    Task<IEnumerable<Order>> GetOrderByCustomerIdAsync(Guid customerId);
    Task<Order?> GetOrderWithItemsAsync(Guid orderId);
}
