using Domain.Common;
using Domain.Specifications;
// يستخدم في طبقة الـ Application
//var goldSpec = new GoldCustomerSpecification();
//var goldCustomers = await _customerRepository.FindAsync(goldSpec);

namespace Domain.Aggregates.CustomerAggregate
{
    public interface ICustomerRepository: IRepository<Customer>
    {
        Task<IReadOnlyList<Customer>> FindAsync(Specification<Customer> spec);
    }
}
