using Domain.Aggregates.ProductAggregate;
using Domain.Aggregates.UserAggreagte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services;

public interface IDiscountService
{
    decimal CalculateDiscount(User user, Product product);
}
