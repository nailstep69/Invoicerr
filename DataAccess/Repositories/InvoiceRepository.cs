using DataAccess.Entities;
using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories.Interfaces;


namespace DataAccess.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly AppContext _context;

    public InvoiceRepository(AppContext context)
    {
        _context = context;
    }

    
    public async Task<PagedResult<Invoice>> GetPagedAsync(InvoiceQueryParameters query)
    {
        IQueryable<Invoice> result = _context.Invoices.Include(i => i.Customer);
    
        if (!string.IsNullOrEmpty(query.Search))
        {
            result = result.Where(i => i.Comment.Contains(query.Search));
        }
    
        if (!string.IsNullOrEmpty(query.SortBy))
        {
            result = query.SortBy.ToLower() switch
            {
                "amount" => query.SortDescending ? result.OrderByDescending(i => i.Comment) : result.OrderBy(i => i.EndDate),
                "date" => query.SortDescending ? result.OrderByDescending(i => i.EndDate) : result.OrderBy(i => i.CreatedAt),
                _ => result
            };
        }
    
        var total = await result.CountAsync();
        var items = await result
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();
    
        return new PagedResult<Invoice>
        {
            Items = items,
            TotalCount = total,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _context.Invoices
            .Include(i => i.Rows)
            .Include(i => i.Customer)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _context.Invoices
            .Include(i => i.Rows)
            .Include(i => i.Customer)
            .ToListAsync();
    }

    public async Task AddAsync(Invoice invoice)
    {
        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Invoice invoice)
    {
        _context.Invoices.Update(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Invoice invoice)
    {
        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(Invoice invoice)
    {
        invoice.DeletedAt = DateTimeOffset.UtcNow;
        _context.Invoices.Update(invoice);
        await _context.SaveChangesAsync();
    }
}