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