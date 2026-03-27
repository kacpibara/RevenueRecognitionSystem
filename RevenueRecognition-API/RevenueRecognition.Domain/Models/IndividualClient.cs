namespace RevenueRecognition.Domain.Models;

public class IndividualClient : Client
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    
    public string Pesel { get; private set; }
    
    public IndividualClient(string pesel)
    {
        Pesel = pesel;
    }
    
    public IndividualClient()
    {
        Pesel = string.Empty;
    }
}