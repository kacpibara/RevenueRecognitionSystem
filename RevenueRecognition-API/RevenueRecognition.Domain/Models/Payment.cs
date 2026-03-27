namespace RevenueRecognition.Domain.Models;

public class Payment
{
    public int Id { get; private set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    public int ContractId { get; set; }
    public Contract Contract { get; set; } = null!;
}