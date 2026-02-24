using DataAccess.Entities;
using DataAccess.Repositories.Interfaces;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;

    public InvoiceService(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _invoiceRepository.GetByIdAsync(id);
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _invoiceRepository.GetAllAsync();
    }

    public async Task AddAsync(Invoice invoice)
    {
        invoice.CreatedAt = DateTimeOffset.UtcNow;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;
        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);

        await _invoiceRepository.AddAsync(invoice);
    }

    public async Task UpdateAsync(Invoice invoice)
    {

        if (invoice.Status != InvoiceStatus.Created)
            throw new InvalidOperationException("Нельзя редактировать отправленный инвойс.");

        invoice.UpdatedAt = DateTimeOffset.UtcNow;
        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);

        await _invoiceRepository.UpdateAsync(invoice);
    }

    public async Task DeleteAsync(int id)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);
        if (invoice == null) return;

        if (invoice.Status != InvoiceStatus.Created)
            throw new InvalidOperationException("Нельзя удалить отправленный инвойс.");

        await _invoiceRepository.DeleteAsync(invoice);
    }

    public async Task ArchiveAsync(int id)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);
        if (invoice == null) return;

        await _invoiceRepository.SoftDeleteAsync(invoice);
    }

    public async Task ChangeStatusAsync(int id, InvoiceStatus newStatus)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id);
        if (invoice == null) return;

        invoice.Status = newStatus;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        await _invoiceRepository.UpdateAsync(invoice);
    }
}