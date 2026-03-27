using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Infrastructure.Data;
using RevenueRecognition.Infrastructure.Services;
namespace RevenueRecognition.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RevenueController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly CurrencyService _currencyService;

    public RevenueController(AppDbContext context, CurrencyService currencyService)
    {
        _context = context;
        _currencyService = currencyService;
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentRevenue(int? softwareId, string currency = "PLN")
    {
        var query = _context.Contracts.Where(c => c.IsPaid);
        if (softwareId.HasValue)
            query = query.Where(c => c.SoftwareId == softwareId.Value);

        var totalPln = await query.SumAsync(c => c.FinalPrice);
        var convertedTotal = await _currencyService.ConvertFromPlnAsync(totalPln, currency);

        return Ok(new { Revenue = convertedTotal, Currency = currency.ToUpper() });
    }

    [HttpGet("projected")]
    public async Task<IActionResult> GetProjectedRevenue(int? softwareId)
    {
        var query = _context.Contracts.AsQueryable();
        if (softwareId.HasValue)
            query = query.Where(c => c.SoftwareId == softwareId.Value);

        var total = await query.SumAsync(c => c.FinalPrice);
        return Ok(new { ProjectedRevenue = total });
    }
    
    [HttpGet("total")]
    public async Task<IActionResult> GetTotalRevenue([FromServices] CurrencyService currencyService)
    {
        var totalPln = await _context.Payments.SumAsync(p => p.Amount);

        var usdRate = await currencyService.GetRateAsync("USD");
        var eurRate = await currencyService.GetRateAsync("EUR");

        return Ok(new 
        { 
            TotalPln = totalPln,
            TotalUsd = totalPln / usdRate,
            TotalEur = totalPln / eurRate
        });
    }

    [HttpGet("software/{softwareId}")]
    public async Task<IActionResult> GetRevenueBySoftware(int softwareId)
    {
        var total = await _context.Payments
            .Include(p => p.Contract)
            .Where(p => p.Contract.SoftwareId == softwareId)
            .SumAsync(p => p.Amount);

        return Ok(new { SoftwareId = softwareId, TotalAmount = total });
    }
}
