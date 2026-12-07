namespace NorthgateCover.Api.Domain;

public static class PolicyTerm
{
    public static DateOnly EndDate(DateOnly startDate) => startDate.AddYears(1).AddDays(-1);

    public static int InclusiveDays(DateOnly start, DateOnly end)
    {
        if (end < start) throw new ArgumentException("End date cannot be before start date.");
        return end.DayNumber - start.DayNumber + 1;
    }

    public static int RemainingDays(DateOnly effectiveDate, DateOnly termEnd) => InclusiveDays(effectiveDate, termEnd);
}
