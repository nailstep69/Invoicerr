using DataAccess.Entities;
using DataAccess.Repositories.Interfaces;
using BusinessLogic.Interfaces;
using DataAccess.Entities;

namespace BusinessLogic.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    /// ////////////////////
    
    public async Task<PagedResult<Customer>> 
        GetPagedAsync(CustomerQueryParameters query)
    {
        return await _customerRepository.GetPagedAsync(query);
    }
    /// ////////////////////
    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _customerRepository.GetByIdAsync(id);
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task AddAsync(Customer customer)
    {
        customer.CreatedAt = DateTimeOffset.UtcNow;
        customer.UpdatedAt = DateTimeOffset.UtcNow;
        await _customerRepository.AddAsync(customer);
    }

    public async Task UpdateAsync(Customer customer)
    {
        customer.UpdatedAt = DateTimeOffset.UtcNow;
        await _customerRepository.UpdateAsync(customer);
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null) return;


        if (customer.Invoices.Any()) 
            throw new InvalidOperationException("Нельзя удалить клиента с инвойсами.");

        await _customerRepository.DeleteAsync(customer);
    }

    public async Task ArchiveAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null) return;

        await _customerRepository.SoftDeleteAsync(customer);
    }
}