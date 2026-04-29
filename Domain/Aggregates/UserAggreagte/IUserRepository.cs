using Domain.Common;

namespace Domain.Aggregates.UserAggreagte;

public interface IUserRepository: IRepository<User>
{
    Task<IEnumerable<User>> GetUserByOrderIdAsync(int productId); // هنا هيرجع المستخدمين اللي اشترو الطلب ده
    // نرجع قائمة المستخدمين اللي اشتروا منتج معين وهنصلح دهـ في الكود
    Task<User?> GetUserWithItemsAsync(int itemId); // ممكن نخليه يرجع كل العناصر اللي اشتراها المستخدم ولا إيه؟
}
