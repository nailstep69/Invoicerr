using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories.Interfaces;
using DataAccess.Models;
namespace DataAccess.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppContext _context;

    
    public CustomerRepository(AppContext context)
    {
        _context = context;
    }

    
    public async Task<PagedResult<Customer>> 
        GetPagedAsync(CustomerQueryParameters query)
    {
        IQueryable<Customer> customers = _context.Customers
            .Where(c => c.DeletedAt == null);


        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            customers = customers
                .Where(c => c.Name.Contains(query.Search));
        }


        customers = query.SortBy.ToLower() switch
        {
            "name" => query.Descending
                ? customers.OrderByDescending(c => c.Name)
                : customers.OrderBy(c => c.Name),

            _ => customers.OrderBy(c => c.Id)
        };

        var totalCount = await customers.CountAsync();

        var items = await customers
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<Customer>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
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