namespace RevenueRecognition.Api.DTOs;

public class CreateContractRequest
{
    public int ClientId { get; set; }
    public int SoftwareId { get; set; }
    public int UpdateYears { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}