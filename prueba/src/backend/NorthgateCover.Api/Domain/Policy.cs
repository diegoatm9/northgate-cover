namespace NorthgateCover.Api.Domain;

public sealed class Policy
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string PolicyNumber { get; set; } = string.Empty;
    public Guid QuoteId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public BusinessType BusinessType { get; set; }
    public decimal InsuredValue { get; set; }
    public decimal AnnualPremium { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public PolicyStatus Status { get; set; } = PolicyStatus.Active;
    public int CurrentVersion { get; set; } = 1;
    public DateOnly? CancelledOn { get; set; }
    public List<PolicyVersion> Versions { get; set; } = [];
    public List<PremiumMovement> Movements { get; set; } = [];
}
