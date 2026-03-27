using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Domain.Models;
using RevenueRecognition.Infrastructure.Data;
using RevenueRecognition.Domain.Exceptions;

namespace RevenueRecognition.Infrastructure.Services;

public class ContractService
{
    private readonly AppDbContext _context;

    public ContractService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateContractAsync(int clientId, int softwareId, int updateYears, DateTime start, DateTime end)
    {
        var duration = Math.Round((end - start).TotalDays);
        if (duration < 3 || duration > 30)
            throw new Exception("Umowa musi trwać od 3 do 30 dni.");

        await ValidateContractAsync(clientId, softwareId);

        var price = await CalculatePriceAsync(clientId, softwareId, updateYears);

        var contract = new Contract
        {
            ClientId = clientId,
            SoftwareId = softwareId,
            StartDate = start,
            EndDate = end,
            UpdateYears = updateYears,
            FinalPrice = price
        };

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();
    
        return contract.Id;
    }

    public async Task ValidateContractAsync(int clientId, int softwareId)
    {
        var clientExists = await _context.CLients.AnyAsync(c => c.Id == clientId);
        if (!clientExists) throw new Exception("Klient nie istnieje w bazie.");

        var hasActiveContract = await _context.Contracts
            .AnyAsync(c => c.ClientId == clientId && 
                           c.SoftwareId == softwareId && 
                           !c.IsPaid && 
                           DateTime.UtcNow <= c.EndDate);

        if (hasActiveContract)
            throw new Exception("Klient posiada już aktywną, nieopłaconą umowę na to oprogramowanie.");

        var alreadyOwns = await _context.Contracts
            .AnyAsync(c => c.ClientId == clientId && 
                           c.SoftwareId == softwareId && 
                           c.IsPaid);

        if (alreadyOwns)
            throw new Exception("Klient już posiada to oprogramowanie. Możesz dokupić jedynie aktualizację.");
    }

    public async Task<decimal> CalculatePriceAsync(int clientId, int softwareId, int extraUpdateYears)
    {
        var software = await _context.Softwares
                           .Include(s => s.Discounts)
                           .FirstOrDefaultAsync(s => s.Id == softwareId) 
                       ?? throw new Exception("Oprogramowanie nie istnieje.");

        decimal basePrice = software.YearlyPrice; 
        
        var now = DateTime.UtcNow;
        var activeDiscounts = software.Discounts
            .Where(d => d.DateFrom <= now && d.DateTo >= now)
            .ToList();

        decimal maxDiscountPercent = activeDiscounts.Any() 
            ? activeDiscounts.Max(d => d.Value) 
            : 0m;

        var isReturningCustomer = await _context.Contracts
            .AnyAsync(c => c.ClientId == clientId && c.IsPaid); 

        if (isReturningCustomer)
        {
            maxDiscountPercent += 0.05m; 
        }

        if (maxDiscountPercent >= 1m) maxDiscountPercent = 0.99m;
        
        decimal priceAfterDiscount = basePrice * (1m - maxDiscountPercent);
        decimal finalPrice = priceAfterDiscount + (extraUpdateYears * 1000m);

        return finalPrice;
    }
    
    public async Task RegisterPaymentAsync(int contractId, decimal amount)
    {
        var contract = await _context.Contracts
                           .FirstOrDefaultAsync(c => c.Id == contractId) 
                       ?? throw new Exception("Umowa nie istnieje.");

        if (DateTime.UtcNow > contract.EndDate && !contract.IsPaid)
            throw new Exception("Nie można przyjąć wpłaty. Termin ważności umowy upłynął.");

        var totalPaidPreviously = await _context.Payments
            .Where(p => p.ContractId == contractId)
            .SumAsync(p => p.Amount);

        if (totalPaidPreviously + amount > contract.FinalPrice)
            throw new Exception($"Kwota przekracza wartość umowy. Do zapłaty pozostało: {contract.FinalPrice - totalPaidPreviously}");

        var payment = new Payment
        {
            ContractId = contractId,
            Amount = amount,
            Date = DateTime.UtcNow
        };
        _context.Payments.Add(payment);

        if (totalPaidPreviously + amount == contract.FinalPrice)
        {
            contract.IsPaid = true;
            contract.IsSigned = true;
        }

        await _context.SaveChangesAsync();
    }
}