namespace RevenueRecognition.Domain.Models;

public class Discount
{
    public int Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public string OfferType { get; set; } = string.Empty;

    public int SoftwareId { get; set; }
    public Software Software { get; set; } = null!;
}