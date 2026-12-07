using NorthgateCover.Api.Domain;

namespace NorthgateCover.UnitTests;

public sealed class ProRataCalculatorTests
{
    private static readonly DateOnly TermStart = new(2025, 1, 1);
    private static readonly DateOnly TermEnd = PolicyTerm.EndDate(TermStart);

    [Fact]
    public void Endorsement_includes_effective_date_and_returns_full_difference_on_first_day()
    {
        var movement = ProRataCalculator.CalculateEndorsementMovement(
            600m, 1_200m, TermStart, TermStart, TermEnd);

        Assert.Equal(600m, movement);
    }

    [Fact]
    public void Endorsement_counts_one_day_when_effective_on_last_day()
    {
        var movement = ProRataCalculator.CalculateEndorsementMovement(
            0m, 1_200m, TermEnd, TermStart, TermEnd);

        Assert.Equal(3.29m, movement);
    }

    [Fact]
    public void Endorsement_supports_negative_movement_for_reduced_premium()
    {
        var movement = ProRataCalculator.CalculateEndorsementMovement(
            1_200m, 600m, TermStart, TermStart, TermEnd);

        Assert.Equal(-600m, movement);
    }

    [Fact]
    public void Cancellation_refund_starts_the_day_after_effective_date()
    {
        var refund = ProRataCalculator.CalculateCancellationRefund(
            1_200m, TermStart, TermStart, TermEnd);

        // The term has 365 days. Cancellation is effective on day 1,
        // so only the following 364 days are refundable.
        Assert.Equal(1_196.71m, refund);
    }

    [Fact]
    public void Cancellation_on_last_day_returns_zero()
    {
        var refund = ProRataCalculator.CalculateCancellationRefund(
            1_200m, TermEnd, TermStart, TermEnd);

        Assert.Equal(0m, refund);
    }

    [Fact]
    public void Cancellation_in_middle_of_term_refunds_only_days_after_effective_date()
    {
        var effectiveDate = new DateOnly(2025, 7, 1);
        var refundableDays = PolicyTerm.InclusiveDays(effectiveDate.AddDays(1), TermEnd);
        var totalDays = PolicyTerm.InclusiveDays(TermStart, TermEnd);
        var expected = Math.Round(1_200m * refundableDays / totalDays, 2, MidpointRounding.AwayFromZero);

        var refund = ProRataCalculator.CalculateCancellationRefund(
            1_200m, effectiveDate, TermStart, TermEnd);

        Assert.Equal(expected, refund);
    }

    [Fact]
    public void Both_calculations_reject_effective_date_outside_term()
    {
        var invalidDate = TermEnd.AddDays(1);

        var endorsementException = Assert.Throws<DomainException>(() =>
            ProRataCalculator.CalculateEndorsementMovement(100m, 200m, invalidDate, TermStart, TermEnd));
        var cancellationException = Assert.Throws<DomainException>(() =>
            ProRataCalculator.CalculateCancellationRefund(100m, invalidDate, TermStart, TermEnd));

        Assert.Equal("EFFECTIVE_DATE_OUTSIDE_TERM", endorsementException.Code);
        Assert.Equal("EFFECTIVE_DATE_OUTSIDE_TERM", cancellationException.Code);
    }
}
