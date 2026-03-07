using DataAccess.Entities;
using DataAccess.Entities;
namespace BusinessLogic.Interfaces;

public interface ICustomerService
{
    Task<Customer?> GetByIdAsync(int id);
    Task<List<Customer>> GetAllAsync();
    Task AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(int id);
    Task ArchiveAsync(int id);
    
    Task<PagedResult<Customer>> GetPagedAsync(CustomerQueryParameters query);
}