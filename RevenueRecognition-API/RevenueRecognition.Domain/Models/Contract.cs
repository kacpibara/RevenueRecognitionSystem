namespace RevenueRecognition.Domain.Models;

public class Contract
{
    public int Id { get; private set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal FinalPrice { get; set; }
    public int UpdateYears { get; set; }
    public bool IsSigned { get; set; } = false;
    public bool IsPaid { get; set; } = false;
    
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    
    public int SoftwareId { get; set; }
    public Software Software { get; set; } = null!;
}