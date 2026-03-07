using DataAccess.Entities;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using BusinessLogic.Interfaces;
using BusinessLogic.Models;

namespace BusinessLogic.Services;

public class InvoiceService : IInvoiceService
{
    private readonly AppContext _context;

    public InvoiceService(AppContext context)
    {
        _context = context;
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _context.Invoices
            .Include(i => i.Rows)
            .FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt == null);
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _context.Invoices
            .Include(i => i.Rows)
            .Where(i => i.DeletedAt == null)
            .ToListAsync();
    }

    public async Task<PagedResult<Invoice>> GetPagedAsync(InvoiceQueryParameters query)
    {
        IQueryable<Invoice> invoices = _context.Invoices
            .Include(i => i.Rows)
            .Where(i => i.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            invoices = invoices.Where(i => i.CustomerName.Contains(query.Search));
        }

        invoices = query.SortBy.ToLower() switch
        {
            "customername" => query.Descending
                ? invoices.OrderByDescending(i => i.CustomerName)
                : invoices.OrderBy(i => i.CustomerName),
            "totalsum" => query.Descending
                ? invoices.OrderByDescending(i => i.TotalSum)
                : invoices.OrderBy(i => i.TotalSum),
            "status" => query.Descending
                ? invoices.OrderByDescending(i => i.Status)
                : invoices.OrderBy(i => i.Status),
            _ => query.Descending
                ? invoices.OrderByDescending(i => i.Id)
                : invoices.OrderBy(i => i.Id)
        };

        var totalCount = await invoices.CountAsync();
        var items = await invoices
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<Invoice>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task AddAsync(Invoice invoice)
    {
        invoice.CreatedAt = DateTimeOffset.UtcNow;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;
        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Invoice invoice)
    {
        var existing = await GetByIdAsync(invoice.Id);
        if (existing == null) throw new InvalidOperationException("Invoice not found");
        if (existing.Status != InvoiceStatus.Created)
            throw new InvalidOperationException("Cannot edit sent invoice.");

        existing.CustomerName = invoice.CustomerName;
        existing.Rows = invoice.Rows;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        existing.TotalSum = invoice.Rows.Sum(r => r.Sum);

        _context.Invoices.Update(existing);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var invoice = await GetByIdAsync(id);
        if (invoice == null) return;

        if (invoice.Status != InvoiceStatus.Created)
            throw new InvalidOperationException("Cannot delete sent invoice.");

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task ArchiveAsync(int id)
    {
        var invoice = await GetByIdAsync(id);
        if (invoice == null) return;

        invoice.DeletedAt = DateTimeOffset.UtcNow;
        _context.Invoices.Update(invoice);
        await _context.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(int id, InvoiceStatus newStatus)
    {
        var invoice = await GetByIdAsync(id);
        if (invoice == null) return;

        invoice.Status = newStatus;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Invoices.Update(invoice);
        await _context.SaveChangesAsync();
    }
}