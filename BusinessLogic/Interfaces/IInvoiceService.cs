using DataAccess.Entities;
using BusinessLogic.Models;

namespace BusinessLogic.Interfaces;

public interface IInvoiceService
{
    Task<Invoice?> GetByIdAsync(int id);
    Task<List<Invoice>> GetAllAsync();
    Task<PagedResult<Invoice>> GetPagedAsync(InvoiceQueryParameters query);
    Task AddAsync(Invoice invoice);
    Task UpdateAsync(Invoice invoice);
    Task DeleteAsync(int id);
    Task ArchiveAsync(int id);
    Task ChangeStatusAsync(int id, InvoiceStatus newStatus);
}