using Microsoft.AspNetCore.Mvc;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using BusinessLogic.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] InvoiceQueryParameters query)
    {
        var result = await _invoiceService.GetPagedAsync(query);
        return Ok(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var invoices = await _invoiceService.GetAllAsync();
        return Ok(invoices);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);
        if (invoice == null) return NotFound();
        return Ok(invoice);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Invoice invoice)
    {
        await _invoiceService.AddAsync(invoice);
        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Invoice invoice)
    {
        if (id != invoice.Id) return BadRequest();
        await _invoiceService.UpdateAsync(invoice);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _invoiceService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("archive/{id}")]
    public async Task<IActionResult> Archive(int id)
    {
        await _invoiceService.ArchiveAsync(id);
        return NoContent();
    }

    [HttpPatch("status/{id}")]
    public async Task<IActionResult> ChangeStatus(int id, [FromQuery] InvoiceStatus status)
    {
        await _invoiceService.ChangeStatusAsync(id, status);
        return NoContent();
    }
}