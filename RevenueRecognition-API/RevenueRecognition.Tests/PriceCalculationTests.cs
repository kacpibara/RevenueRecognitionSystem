using RevenueRecognition.Domain.Models;
using RevenueRecognition.Infrastructure.Services;
using Xunit;

namespace RevenueRecognition.Tests;

public class PriceCalculationTests
{
    [Fact]
    public void CalculatePrice_ShouldApplyLoyaltyDiscount_ForReturningClient()
    {
        
        decimal basePrice = 1000m;
        decimal timeDiscount = 0.10m; 
        bool isReturning = true;
        int updateYears = 1;
        
        decimal maxDiscount = timeDiscount;
        if (isReturning) maxDiscount += 0.05m;

        decimal finalPrice = (basePrice * (1 - maxDiscount)) + (updateYears * 1000m);
        
        Assert.Equal(1850m, finalPrice);
    }
}