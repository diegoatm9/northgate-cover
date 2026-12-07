namespace NorthgateCover.Api.Domain;

public static class PremiumCalculator
{
    public const decimal MinimumPremium = 150m;
    public const decimal LargeValueThreshold = 500_000m;
    public const decimal LargeValueLoading = 0.10m;

    public static decimal Calculate(decimal insuredValue, BusinessType businessType)
    {
        if (insuredValue is < 10_000m or > 2_000_000m)
            throw new DomainException("INSURED_VALUE_OUT_OF_RANGE", "Insured value must be between EUR 10,000.00 and EUR 2,000,000.00.");

        var rate = businessType switch
        {
            BusinessType.Office => 1.20m,
            BusinessType.RetailShop => 2.10m,
            BusinessType.Restaurant => 3.40m,
            BusinessType.Workshop => 4.50m,
            _ => throw new DomainException("INVALID_BUSINESS_TYPE", "Business type is not supported.")
        };

        var premium = insuredValue / 1_000m * rate;
        if (insuredValue > LargeValueThreshold)
            premium *= 1m + LargeValueLoading;

        return Math.Round(Math.Max(premium, MinimumPremium), 2, MidpointRounding.AwayFromZero);
    }
}
