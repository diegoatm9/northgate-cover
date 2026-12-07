using NorthgateCover.Api.Domain;

namespace NorthgateCover.UnitTests;

public sealed class PremiumCalculatorTests
{
    [Theory]
    [InlineData(BusinessType.Office, 100_000, 150)]
    [InlineData(BusinessType.RetailShop, 100_000, 210)]
    [InlineData(BusinessType.Restaurant, 100_000, 340)]
    [InlineData(BusinessType.Workshop, 100_000, 450)]
    public void Calculates_rate_by_business_type(BusinessType type, decimal value, decimal expected)
        => Assert.Equal(expected, PremiumCalculator.Calculate(value, type));

    [Fact]
    public void Applies_loading_only_above_500k()
    {
        Assert.Equal(1700m, PremiumCalculator.Calculate(500_000m, BusinessType.Restaurant));
        Assert.Equal(1870m, PremiumCalculator.Calculate(500_001m, BusinessType.Restaurant));
    }

    [Fact]
    public void Applies_minimum_premium()
        => Assert.Equal(150m, PremiumCalculator.Calculate(10_000m, BusinessType.Office));

    [Theory]
    [InlineData(9_999)]
    [InlineData(2_000_001)]
    public void Rejects_insured_value_outside_range(decimal value)
    {
        var exception = Assert.Throws<DomainException>(() => PremiumCalculator.Calculate(value, BusinessType.Office));
        Assert.Equal("INSURED_VALUE_OUT_OF_RANGE", exception.Code);
    }
}
