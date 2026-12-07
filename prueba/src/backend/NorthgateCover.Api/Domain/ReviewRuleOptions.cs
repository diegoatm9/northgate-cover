namespace NorthgateCover.Api.Domain;

public sealed class ReviewRuleOptions
{
    public const string SectionName = "ReviewRule";

    public bool Enabled { get; set; } = true;
    public decimal InsuredValueThreshold { get; set; } = 500_000m;
}
