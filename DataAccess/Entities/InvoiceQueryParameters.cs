namespace DataAccess.Entities;

public class InvoiceQueryParameters
{
    public int PageNumber { get; set; } = 0;
    public int PageSize { get; set; } = 0;

    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;

    public string? Search { get; set; } 
}