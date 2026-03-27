using System.Net.Http.Json;
using System.Text.Json;

namespace RevenueRecognition.Infrastructure.Services;

public class CurrencyService
{
    private readonly HttpClient _httpClient;

    public CurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> ConvertFromPlnAsync(decimal amountPln, string targetCurrency)
    {
        if (targetCurrency.ToUpper() == "PLN") return amountPln;

        var url = $"https://api.nbp.pl/api/exchangerates/rates/a/{targetCurrency}/?format=json";
        
        try 
        {
            var response = await _httpClient.GetFromJsonAsync<NbpResponse>(url);
            var rate = response?.Rates?[0].Mid ?? 1m;
            
            return Math.Round(amountPln / rate, 2);
        }
        catch
        {
            throw new Exception("Nie udało się pobrać kursu walut.");
        }
    }

    private class NbpResponse { public List<NbpRate>? Rates { get; set; } }
    private class NbpRate { public decimal Mid { get; set; } }
    
    
        public async Task<decimal> GetRateAsync(string currencyCode)
        {
            try
            {
                var response = await _httpClient.GetAsync($"http://api.nbp.pl/api/exchangerates/rates/A/{currencyCode}/?format=json");
                response.EnsureSuccessStatusCode();
            
                var content = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(content);
            
                var rate = doc.RootElement.GetProperty("rates")[0].GetProperty("mid").GetDecimal();
                return rate;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd pobierania kursu z NBP: {ex.Message}");
                return currencyCode.ToUpper() == "USD" ? 4.0m : 4.3m;
            }
        }
    }
