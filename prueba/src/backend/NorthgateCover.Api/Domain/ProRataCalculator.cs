namespace NorthgateCover.Api.Domain;

/// <summary>
/// Premium adjustments for policy changes. Endorsements and cancellations
/// intentionally use different day-count conventions, as defined in the spec.
/// </summary>
public static class ProRataCalculator
{
    /// <summary>
    /// Calculates a signed endorsement movement. The effective date is included
    /// in the remaining covered days. Positive = additional premium; negative = return premium.
    /// </summary>
    public static decimal CalculateEndorsementMovement(
        decimal previousAnnualPremium,
        decimal newAnnualPremium,
        DateOnly effectiveDate,
        DateOnly termStart,
        DateOnly termEnd)
    {
        ValidateEffectiveDate(effectiveDate, termStart, termEnd);

        var remainingDays = PolicyTerm.InclusiveDays(effectiveDate, termEnd);
        var totalDays = PolicyTerm.InclusiveDays(termStart, termEnd);
        var premiumDifference = newAnnualPremium - previousAnnualPremium;

        return RoundMovement(premiumDifference * remainingDays / totalDays);
    }

    /// <summary>
    /// Calculates a positive cancellation refund. Refundable days start the day
    /// after the cancellation effective date. The caller records this as a negative movement.
    /// </summary>
    public static decimal CalculateCancellationRefund(
        decimal currentAnnualPremium,
        DateOnly effectiveDate,
        DateOnly termStart,
        DateOnly termEnd)
    {
        ValidateEffectiveDate(effectiveDate, termStart, termEnd);

        var firstRefundableDate = effectiveDate.AddDays(1);
        if (firstRefundableDate > termEnd)
            return 0m;

        var refundableDays = PolicyTerm.InclusiveDays(firstRefundableDate, termEnd);
        var totalDays = PolicyTerm.InclusiveDays(termStart, termEnd);

        return RoundMovement(currentAnnualPremium * refundableDays / totalDays);
    }

    private static void ValidateEffectiveDate(DateOnly effectiveDate, DateOnly termStart, DateOnly termEnd)
    {
        if (termEnd < termStart)
            throw new ArgumentException("Term end date cannot be before term start date.");

        if (effectiveDate < termStart || effectiveDate > termEnd)
            throw new DomainException(
                "EFFECTIVE_DATE_OUTSIDE_TERM",
                "Effective date must fall within the policy term.");
    }

    private static decimal RoundMovement(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
