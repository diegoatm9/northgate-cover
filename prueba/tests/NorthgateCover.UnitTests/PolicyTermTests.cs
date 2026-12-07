using NorthgateCover.Api.Domain;

namespace NorthgateCover.UnitTests;

public sealed class PolicyTermTests
{
    [Theory]
    [InlineData(2024, 2, 29, 2025, 2, 27)]
    [InlineData(2025, 3, 1, 2026, 2, 28)]
    [InlineData(2026, 12, 10, 2027, 12, 9)]
    public void End_date_is_day_before_anniversary(int sy, int sm, int sd, int ey, int em, int ed)
    {
        var result = PolicyTerm.EndDate(new DateOnly(sy, sm, sd));
        Assert.Equal(new DateOnly(ey, em, ed), result);
    }

    [Fact]
    public void Leap_year_term_has_366_inclusive_days()
    {
        var start = new DateOnly(2024, 3, 1);
        Assert.Equal(366, PolicyTerm.InclusiveDays(new DateOnly(2024, 1, 1), PolicyTerm.EndDate(new DateOnly(2024, 1, 1))));
    }
}
