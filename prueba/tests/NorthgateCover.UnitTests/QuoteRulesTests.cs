using NorthgateCover.Api.Domain;

namespace NorthgateCover.UnitTests;

public sealed class QuoteRulesTests
{
    [Fact]
    public void Review_rule_requires_strictly_greater_than_threshold()
    {
        Assert.False(ReviewEligibility.RequiresReview(500_000m, true, 500_000m));
        Assert.True(ReviewEligibility.RequiresReview(500_000.01m, true, 500_000m));
        Assert.False(ReviewEligibility.RequiresReview(600_000m, false, 500_000m));
    }

    [Fact]
    public void Quote_start_date_allows_today_and_sixty_days_ahead()
    {
        var today = new DateOnly(2026, 12, 3);
        Assert.True(QuoteValidity.IsStartDateAllowed(today, today));
        Assert.True(QuoteValidity.IsStartDateAllowed(today.AddDays(60), today));
        Assert.False(QuoteValidity.IsStartDateAllowed(today.AddDays(61), today));
        Assert.False(QuoteValidity.IsStartDateAllowed(today.AddDays(-1), today));
    }

    [Fact]
    public void Quote_is_valid_through_expiry_date()
    {
        var expiry = new DateOnly(2026, 12, 30);
        Assert.False(QuoteValidity.IsExpired(expiry, expiry));
        Assert.True(QuoteValidity.IsExpired(expiry.AddDays(1), expiry));
    }
}
