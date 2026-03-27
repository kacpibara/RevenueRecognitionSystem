namespace RevenueRecognition.Domain.Models;

public class Software
{
    public int Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal YearlyPrice { get; set; }
    public ICollection<Discount> Discounts { get; set; } = new List<Discount>();
}