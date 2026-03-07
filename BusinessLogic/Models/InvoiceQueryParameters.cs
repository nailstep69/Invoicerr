namespace BusinessLogic.Models;

public class InvoiceQueryParameters
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public string SortBy { get; set; } = "Id";
    public bool Descending { get; set; } = false;
}