using Domain.Aggregates.CustomerAggregate;

namespace Domain.Specifications;

public class GoldCustomerSpecification: Specification<Customer>
{
    public override System.Linq.Expressions.Expression<Func<Customer, bool>> ToExpression()
    {
        return customer => customer.TotalSpent > 10000 && customer.IsActive;
    }
}
