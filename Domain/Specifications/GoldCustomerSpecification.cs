using Domain.Aggregates.CustomerAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Specifications;

public class GoldCustomerSpecification: Specification<Customer>
{
    public override System.Linq.Expressions.Expression<Func<Customer, bool>> ToExpression()
    {
        return customer => customer.TotalSpent > 10000 && customer.IsActive;
    }
}
