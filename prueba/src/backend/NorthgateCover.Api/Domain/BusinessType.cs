namespace NorthgateCover.Api.Domain;

public enum BusinessType
{
    Office,
    RetailShop,
    Restaurant,
    Workshop
}

public enum QuoteStatus { PendingReview, Approved, Rejected, Issued, Expired }
public enum PolicyStatus { Active, Cancelled, Expired }
public enum MovementType { Issue, Endorsement, Cancellation }
