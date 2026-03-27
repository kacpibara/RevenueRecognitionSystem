namespace RevenueRecognition.Domain.Models;

public class CompanyClient : Client
{
    public string CompanyName { get; set; } = string.Empty;
    
    public string KRS { get; private set; }

    public CompanyClient(string krs)
    {
        KRS = krs;
    }

    public CompanyClient()
    {
        KRS = string.Empty;
    }
}