namespace RevenueRecognition.Domain.Models;

public abstract class Client
{
    public int Id { get; protected set; }
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
}