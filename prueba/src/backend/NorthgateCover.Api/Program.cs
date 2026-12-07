
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NorthgateCover.Api.Contracts;
using NorthgateCover.Api.Data;
using NorthgateCover.Api.Domain;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=northgate-cover.db"));

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var problem = context.ProblemDetails;
        var status = problem.Status ?? context.HttpContext.Response.StatusCode;

        // Preserve explicit domain codes and normalize framework-generated errors.
        if (!problem.Extensions.ContainsKey("code"))
        {
            problem.Extensions["code"] = status switch
            {
                StatusCodes.Status400BadRequest => "REQUEST_INVALID",
                StatusCodes.Status404NotFound => "RESOURCE_NOT_FOUND",
                StatusCodes.Status409Conflict => "CONFLICT",
                _ => "INTERNAL_ERROR"
            };
        }

        problem.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
    };
});

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.Configure<ReviewRuleOptions>(
    builder.Configuration.GetSection(ReviewRuleOptions.SectionName));

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseExceptionHandler();
app.MapOpenApi();

app.MapScalarApiReference(options =>
{
    options
        .WithTitle("Northgate Cover API")
        .WithTheme(ScalarTheme.Purple)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
});

app.MapGet("/health", () =>
    Results.Ok(new { status = "healthy" }));

// ============================================================
// QUOTES
// ============================================================

app.MapPost("/api/quotes", async (
    [FromBody] CreateQuoteRequest request,
    AppDbContext db,
    TimeProvider clock,
    IOptions<ReviewRuleOptions> reviewOptions) =>
{
    if (string.IsNullOrWhiteSpace(request.BusinessName))
        return ValidationProblem("businessName", "Business name is required.");

    var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    if (!QuoteValidity.IsStartDateAllowed(request.StartDate, today))
    {
        return ValidationProblem(
            "startDate",
            "Start date must be today or within the next 60 days.");
    }

    decimal premium;

    try
    {
        premium = PremiumCalculator.Calculate(
            request.InsuredValue,
            request.BusinessType);
    }
    catch (DomainException ex)
    {
        return Results.Problem(
            statusCode: 400,
            title: "Validation failed",
            detail: ex.Message,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = ex.Code
            });
    }

    var rule = reviewOptions.Value;

    var requiresReview = ReviewEligibility.RequiresReview(
        request.InsuredValue,
        rule.Enabled,
        rule.InsuredValueThreshold);

    var quote = new Quote
    {
        QuoteNumber = $"Q-{clock.GetUtcNow():yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
        BusinessName = request.BusinessName.Trim(),
        BusinessType = request.BusinessType,
        InsuredValue = request.InsuredValue,
        StartDate = request.StartDate,
        AnnualPremium = premium,
        CreatedAt = clock.GetUtcNow(),
        ExpiresOn = today.AddDays(30),
        RequiresReview = requiresReview,
        Status = requiresReview
            ? QuoteStatus.PendingReview
            : QuoteStatus.Approved
    };

    db.Quotes.Add(quote);

    await db.SaveChangesAsync();

    return Results.Created($"/api/quotes/{quote.Id}", quote);
});

app.MapGet("/api/quotes/{id:guid}", async (
    Guid id,
    AppDbContext db,
    TimeProvider clock) =>
{
    var quote = await db.Quotes
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == id);

    if (quote is null)
        return NotFound();

    var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    if (QuoteValidity.IsExpired(today, quote.ExpiresOn)
        && quote.Status != QuoteStatus.Issued)
    {
        quote.Status = QuoteStatus.Expired;
    }

    return Results.Ok(quote);
});

app.MapPost("/api/quotes/{id:guid}/review", async (
    Guid id,
    ReviewQuoteRequest request,
    AppDbContext db,
    TimeProvider clock) =>
{
    var quote = await db.Quotes.FindAsync(id);

    if (quote is null)
        return NotFound();

    var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    if (QuoteValidity.IsExpired(today, quote.ExpiresOn))
        return Conflict("QUOTE_EXPIRED", "Quote has expired.");

    if (quote.Status != QuoteStatus.PendingReview)
        return Conflict("QUOTE_NOT_PENDING_REVIEW", "Quote is not awaiting review.");

    if (string.IsNullOrWhiteSpace(request.Reason))
        return ValidationProblem("reason", "Review reason is required.");

    quote.Status = request.Approved
        ? QuoteStatus.Approved
        : QuoteStatus.Rejected;

    quote.ReviewReason = request.Reason.Trim();
    quote.ReviewedAt = clock.GetUtcNow();
    quote.ReviewedBy = "demo-agent";

    await db.SaveChangesAsync();

    return Results.Ok(quote);
});

app.MapPost("/api/quotes/{id:guid}/issue", async (
    Guid id,
    AppDbContext db,
    TimeProvider clock) =>
{
    await using var tx = await db.Database.BeginTransactionAsync();

    var quote = await db.Quotes
        .FirstOrDefaultAsync(x => x.Id == id);

    if (quote is null)
        return NotFound();

    var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    if (QuoteValidity.IsExpired(today, quote.ExpiresOn))
        return Conflict("QUOTE_EXPIRED", "Quote has expired.");

    if (quote.Status == QuoteStatus.PendingReview)
        return Conflict("QUOTE_REQUIRES_REVIEW", "Quote must be approved before issue.");

    if (quote.Status != QuoteStatus.Approved)
        return Conflict("QUOTE_NOT_ISSUABLE", "Quote is not eligible for issue.");

    var policy = new Policy
    {
        PolicyNumber = $"P-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}",
        QuoteId = quote.Id,
        BusinessName = quote.BusinessName,
        BusinessType = quote.BusinessType,
        InsuredValue = quote.InsuredValue,
        AnnualPremium = quote.AnnualPremium,
        StartDate = quote.StartDate,
        EndDate = PolicyTerm.EndDate(quote.StartDate)
    };

    policy.Versions.Add(new PolicyVersion
    {
        PolicyId = policy.Id,
        VersionNumber = 1,
        EffectiveDate = policy.StartDate,
        InsuredValue = policy.InsuredValue,
        AnnualPremium = policy.AnnualPremium,
        Status = PolicyStatus.Active,
        Reason = "Policy issued from quote",
        Actor = "demo-agent",
        CreatedAt = clock.GetUtcNow()
    });

    policy.Movements.Add(new PremiumMovement
    {
        PolicyId = policy.Id,
        Type = MovementType.Issue,
        EffectiveDate = policy.StartDate,
        Amount = policy.AnnualPremium,
        Reason = "Initial policy premium",
        Actor = "demo-agent",
        CreatedAt = clock.GetUtcNow()
    });

    quote.Status = QuoteStatus.Issued;
    quote.IssuedPolicyId = policy.Id;

    db.Policies.Add(policy);

    await db.SaveChangesAsync();
    await tx.CommitAsync();

    return Results.Created($"/api/policies/{policy.Id}", policy);
});

// ============================================================
// POLICIES - SEARCH
// ============================================================

app.MapGet("/api/policies", async (
    string? search,
    PolicyStatus? status,
    int? page,
    int? pageSize,
    AppDbContext db,
    TimeProvider clock) =>
{
    var currentPage = Math.Max(page ?? 1, 1);
    var currentPageSize = Math.Clamp(pageSize ?? 10, 1, 100);

    var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    var query = db.Policies
        .AsNoTracking()
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(x =>
            x.PolicyNumber.Contains(search) ||
            x.BusinessName.Contains(search));
    }

    if (status == PolicyStatus.Expired)
    {
        query = query.Where(x =>
            x.Status == PolicyStatus.Active &&
            x.EndDate < today);
    }
    else if (status == PolicyStatus.Active)
    {
        query = query.Where(x =>
            x.Status == PolicyStatus.Active &&
            x.EndDate >= today);
    }
    else if (status.HasValue)
    {
        query = query.Where(x => x.Status == status.Value);
    }

    var total = await query.CountAsync();

    var items = await query
        .OrderBy(x => x.PolicyNumber)
        .Skip((currentPage - 1) * currentPageSize)
        .Take(currentPageSize)
        .ToListAsync();

    foreach (var item in items)
    {
        if (item.Status == PolicyStatus.Active && item.EndDate < today)
            item.Status = PolicyStatus.Expired;
    }

    var totalPages = (int)Math.Ceiling(total / (double)currentPageSize);

    return Results.Ok(new
    {
        items,
        page = currentPage,
        pageSize = currentPageSize,
        totalItems = total,
        totalPages
    });
});

app.MapGet("/api/policies/{id:guid}", async (
    Guid id,
    AppDbContext db,
    TimeProvider clock) =>
{
    var policy = await db.Policies
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == id);

    if (policy is null)
        return NotFound();

    if (policy.Status == PolicyStatus.Active &&
        policy.EndDate < DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
    {
        policy.Status = PolicyStatus.Expired;
    }

    return Results.Ok(policy);
});

// ============================================================
// POLICIES - ENDORSEMENTS
// ============================================================

app.MapPost("/api/policies/{id:guid}/endorsements", async (
    Guid id,
    EndorsementRequest request,
    AppDbContext db,
    TimeProvider clock) =>
{
    await using var tx = await db.Database.BeginTransactionAsync();

    var policy = await db.Policies
        .Include(x => x.Versions)
        .Include(x => x.Movements)
        .FirstOrDefaultAsync(x => x.Id == id);

    if (policy is null)
        return NotFound();

    var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    if (policy.Status != PolicyStatus.Active || today > policy.EndDate)
        return Conflict("POLICY_NOT_ACTIVE", "Only active policies can be endorsed.");

    if (request.EffectiveDate < today ||
        request.EffectiveDate < policy.StartDate ||
        request.EffectiveDate > policy.EndDate)
    {
        return Conflict(
            "EFFECTIVE_DATE_OUTSIDE_TERM",
            "Effective date must be today or later and within the policy term.");
    }

    if (string.IsNullOrWhiteSpace(request.Reason))
        return ValidationProblem("reason", "Reason is required.");

    decimal newPremium;

    try
    {
        newPremium = PremiumCalculator.Calculate(
            request.NewInsuredValue,
            policy.BusinessType);
    }
    catch (DomainException ex)
    {
        return Results.Problem(
            statusCode: 400,
            title: "Validation failed",
            detail: ex.Message,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = ex.Code
            });
    }

    var movementAmount = ProRataCalculator.CalculateEndorsementMovement(
        policy.AnnualPremium,
        newPremium,
        request.EffectiveDate,
        policy.StartDate,
        policy.EndDate);

    policy.InsuredValue = request.NewInsuredValue;
    policy.AnnualPremium = newPremium;
    policy.CurrentVersion++;

    var newVersion = new PolicyVersion
    {
        PolicyId = policy.Id,
        VersionNumber = policy.CurrentVersion,
        EffectiveDate = request.EffectiveDate,
        InsuredValue = request.NewInsuredValue,
        AnnualPremium = newPremium,
        Status = PolicyStatus.Active,
        Reason = request.Reason.Trim(),
        Actor = "demo-agent",
        CreatedAt = clock.GetUtcNow()
    };

    policy.Versions.Add(newVersion);
    db.Entry(newVersion).State = EntityState.Added;

    var newMovement = new PremiumMovement
    {
        PolicyId = policy.Id,
        Type = MovementType.Endorsement,
        EffectiveDate = request.EffectiveDate,
        Amount = movementAmount,
        Reason = request.Reason.Trim(),
        Actor = "demo-agent",
        CreatedAt = clock.GetUtcNow()
    };

    policy.Movements.Add(newMovement);
    db.Entry(newMovement).State = EntityState.Added;

    await db.SaveChangesAsync();
    await tx.CommitAsync();

    return Results.Ok(new
    {
        policy,
        movement = movementAmount
    });
});

// ============================================================
// POLICIES - CANCELLATION
// ============================================================

app.MapPost("/api/policies/{id:guid}/cancellation", async (
    Guid id,
    CancellationRequest request,
    AppDbContext db,
    TimeProvider clock) =>
{
    await using var tx = await db.Database.BeginTransactionAsync();

    var policy = await db.Policies
        .Include(x => x.Versions)
        .Include(x => x.Movements)
        .FirstOrDefaultAsync(x => x.Id == id);

    if (policy is null)
        return NotFound();

    var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    if (policy.Status != PolicyStatus.Active || today > policy.EndDate)
        return Conflict("POLICY_NOT_ACTIVE", "Only active policies can be cancelled.");

    if (request.EffectiveDate < today ||
        request.EffectiveDate < policy.StartDate ||
        request.EffectiveDate > policy.EndDate)
    {
        return Conflict(
            "EFFECTIVE_DATE_OUTSIDE_TERM",
            "Effective date must be today or later and within the policy term.");
    }

    if (string.IsNullOrWhiteSpace(request.Reason))
        return ValidationProblem("reason", "Reason is required.");

    var refund = ProRataCalculator.CalculateCancellationRefund(
        policy.AnnualPremium,
        request.EffectiveDate,
        policy.StartDate,
        policy.EndDate);

    policy.Status = PolicyStatus.Cancelled;
    policy.CancelledOn = request.EffectiveDate;
    policy.CurrentVersion++;

    var newVersion = new PolicyVersion
    {
        PolicyId = policy.Id,
        VersionNumber = policy.CurrentVersion,
        EffectiveDate = request.EffectiveDate,
        InsuredValue = policy.InsuredValue,
        AnnualPremium = policy.AnnualPremium,
        Status = PolicyStatus.Cancelled,
        Reason = request.Reason.Trim(),
        Actor = "demo-agent",
        CreatedAt = clock.GetUtcNow()
    };

    policy.Versions.Add(newVersion);
    db.Entry(newVersion).State = EntityState.Added;

    var newMovement = new PremiumMovement
    {
        PolicyId = policy.Id,
        Type = MovementType.Cancellation,
        EffectiveDate = request.EffectiveDate,
        Amount = -refund,
        Reason = request.Reason.Trim(),
        Actor = "demo-agent",
        CreatedAt = clock.GetUtcNow()
    };

    policy.Movements.Add(newMovement);
    db.Entry(newMovement).State = EntityState.Added;

    await db.SaveChangesAsync();
    await tx.CommitAsync();

    return Results.Ok(new
    {
        policy,
        movementAmount = -refund
    });
});

// ============================================================
// POLICIES - HISTORY
// ============================================================

app.MapGet("/api/policies/{id:guid}/history", async (
    Guid id,
    AppDbContext db) =>
{
    var policy = await db.Policies
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == id);

    if (policy is null)
        return NotFound();

    var versions = await db.PolicyVersions
        .AsNoTracking()
        .Where(x => x.PolicyId == id)
        .OrderBy(x => x.VersionNumber)
        .ToListAsync();

    var movements = (await db.PremiumMovements
        .AsNoTracking()
        .Where(x => x.PolicyId == policy.Id)
        .ToListAsync())
        .OrderBy(x => x.CreatedAt)
        .ToList();


    return Results.Ok(new
    {
        currentAnnualPremium = policy.AnnualPremium,
        versions,
        premiumMovements = movements
    });
});

app.Run();

// ============================================================
// SHARED API RESPONSES
// ============================================================

static IResult ValidationProblem(string field, string message) =>
    Results.Problem(
        statusCode: 400,
        title: "Validation failed",
        detail: message,
        extensions: new Dictionary<string, object?>
        {
            ["code"] = "VALIDATION_ERROR",
            ["errors"] = new Dictionary<string, string[]>
            {
                [field] = [message]
            }
        });

static IResult NotFound() =>
    Results.Problem(
        statusCode: 404,
        title: "Resource not found",
        detail: "The requested resource was not found.",
        extensions: new Dictionary<string, object?>
        {
            ["code"] = "RESOURCE_NOT_FOUND"
        });

static IResult Conflict(string code, string detail) =>
    Results.Problem(
        statusCode: 409,
        title: "Business rule violation",
        detail: detail,
        extensions: new Dictionary<string, object?>
        {
            ["code"] = code
        });

public partial class Program { }
