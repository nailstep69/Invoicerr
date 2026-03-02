using DataAccess.Entities;
using DataAccess.Models;
namespace DataAccess.Repositories.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);
    Task<List<Customer>> GetAllAsync();
    Task AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(Customer customer);
    Task SoftDeleteAsync(Customer customer);
       

    Task<PagedResult<Customer>> GetPagedAsync(CustomerQueryParameters query);
}