namespace NorthgateCover.Api.Domain;

public static class ReviewEligibility
{
    public static bool RequiresReview(decimal insuredValue, bool enabled, decimal threshold)
        => enabled && insuredValue > threshold;
}
