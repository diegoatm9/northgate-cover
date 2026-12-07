namespace NorthgateCover.Api.Domain;

public sealed class Quote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string QuoteNumber { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public BusinessType BusinessType { get; set; }
    public decimal InsuredValue { get; set; }
    public DateOnly StartDate { get; set; }
    public decimal AnnualPremium { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateOnly ExpiresOn { get; set; }
    public QuoteStatus Status { get; set; }
    public bool RequiresReview { get; set; }
    public string? ReviewReason { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public string? ReviewedBy { get; set; }
    public Guid? IssuedPolicyId { get; set; }
}
