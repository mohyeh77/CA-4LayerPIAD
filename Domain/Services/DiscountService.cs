using Domain.Aggregates.UserAggreagte;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services
{
    public class DiscountService : IDiscountService
    {
        public decimal CalculateDiscount(User user, Product product)
        {
            // المنطق يظل محصوراً هنا فقط;
            if (user.IsVip && product.Category == ProductCategory.Electronics)
                return product.Price * 0.15m;

            return 0; // No discount for non-VIP users or non-electronics products
        }
    }
}
