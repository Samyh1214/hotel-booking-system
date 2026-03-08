using Domain.Aggregates.Customers;

namespace Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer);
        Task<Customer?> GetByIdAsync(Guid id);
        Task<Customer?> GetByEmailAsync(string email);
        Task<IReadOnlyList<Customer>> GetAllAsync();
    }
}
