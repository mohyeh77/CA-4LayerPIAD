using Domain.Aggregates.OrderAggregate;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Aggregates.UserAggreagte;

public interface IUserRepository: IRepository<User>
{
    Task<IEnumerable<User>> GetUserByOrderIdAsync(Guid productId); // هنا هيرجع المستخدمين اللي اشترو الطلب ده
    // نرجع قائمة المستخدمين اللي اشتروا منتج معين وهنصلح دهـ في الكود
    Task<User?> GetUserWithItemsAsync(Guid itemId); // ممكن نخليه يرجع كل العناصر اللي اشتراها المستخدم ولا إيه؟
}
