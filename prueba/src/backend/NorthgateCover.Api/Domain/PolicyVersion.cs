namespace NorthgateCover.Api.Domain;

public sealed class PolicyVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PolicyId { get; set; }
    public int VersionNumber { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public decimal InsuredValue { get; set; }
    public decimal AnnualPremium { get; set; }
    public PolicyStatus Status { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Actor { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
