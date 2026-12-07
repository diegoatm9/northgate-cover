# Northgate Cover API

## Requirements

- .NET 10 SDK

## Run the API

From this directory:

```bash
dotnet restore
dotnet run --urls http://localhost:5000
```

The API uses SQLite and automatically creates `northgate-cover.db` on first run. In Development, OpenAPI is available at `/openapi/v1.json` and Scalar at `/scalar`.

## Architecture

The backend is a **modular monolith**: one ASP.NET Core 10 Minimal API application and one deployable backend unit. Endpoint handlers orchestrate domain rules and EF Core persistence. The application does not use microservices, a message broker or inter-service communication.

## Review rule configuration

The manual-review rule is configured in `appsettings.json` under `ReviewRule`:

- `Enabled`: enables or disables manual review.
- `InsuredValueThreshold`: quotes with an insured value strictly above this EUR threshold require manual review.

Restart the API after changing the configuration. There is no administration endpoint; this is the documented configuration mechanism for R07.

## Authentication and audit actor

Authentication is explicitly out of scope for this assessment. The prototype assumes a single agent and uses the fixed audit actor `demo-agent` for policy versions and premium movements. This is a documented prototype limitation, not an unfinished authentication feature.

## API error contract

The API returns Problem Details responses using `application/problem+json` for application-controlled validation and business-rule failures. The response includes a stable application-specific `code` and a `traceId`; validation failures may also include an `errors` object keyed by field. The API centralizes fallback codes for generated Problem Details responses. These extensions are application-specific and are not standard RFC 9457 members.

Typical application codes include `VALIDATION_ERROR`, `INSURED_VALUE_OUT_OF_RANGE`, `RESOURCE_NOT_FOUND`, `QUOTE_EXPIRED`, `QUOTE_REQUIRES_REVIEW`, `POLICY_NOT_ACTIVE`, and `EFFECTIVE_DATE_OUTSIDE_TERM`. Framework-generated malformed-request responses should be smoke-tested against the final running build.

## Tests

From the `prueba` directory, stop the running API first on Windows to avoid executable file-lock errors, then run:

```bash
dotnet test tests/NorthgateCover.UnitTests/NorthgateCover.UnitTests.csproj -p:UseAppHost=false
```

The current tests are domain unit tests; API integration tests are not included.

## Persistence note

SQLite is initialized with EF Core `EnsureCreated` for this time-boxed prototype. A production implementation should introduce EF Core migrations and a managed schema-evolution strategy. Historical policy versions and premium movements have no update/delete API operations, but direct database-level tamper prevention is not implemented.
