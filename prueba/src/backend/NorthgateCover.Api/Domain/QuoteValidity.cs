namespace NorthgateCover.Api.Domain;

public static class QuoteValidity
{
    public static bool IsExpired(DateOnly today, DateOnly expiresOn) => today > expiresOn;

    public static bool IsStartDateAllowed(DateOnly startDate, DateOnly today)
        => startDate >= today && startDate <= today.AddDays(60);
}
