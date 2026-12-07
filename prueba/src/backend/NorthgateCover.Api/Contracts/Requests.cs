using NorthgateCover.Api.Domain;

namespace NorthgateCover.Api.Contracts;

public sealed record CreateQuoteRequest(string BusinessName, BusinessType BusinessType, decimal InsuredValue, DateOnly StartDate);
public sealed record ReviewQuoteRequest(bool Approved, string Reason);
public sealed record EndorsementRequest(decimal NewInsuredValue, DateOnly EffectiveDate, string Reason);
public sealed record CancellationRequest(DateOnly EffectiveDate, string Reason);
