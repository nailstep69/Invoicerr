using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories.Interfaces;

namespace DataAccess.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppContext _context;

    public CustomerRepository(AppContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(c => c.Invoices)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await _context.Customers
            .Include(c => c.Invoices)
            .ToListAsync();
    }

    public async Task AddAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Customer customer)
    {
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(Customer customer)
    {
        customer.DeletedAt = DateTimeOffset.UtcNow;
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();
    }
}