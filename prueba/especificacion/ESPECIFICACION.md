# Northgate Cover — Technical Specification

- **Version:** 1.1
- **Status:** Scope aligned to the assessment statement
- **Stack:** .NET 10, EF Core 10, SQLite, Angular 21

## 1. Scope

Build one working web solution for Northgate agents: an Angular single-page application that uses a .NET Web API. The frontend must use the backend for its data and actions; it must not be an isolated mock. Persistence is SQLite for this implementation.

The scope is the seven functional requirements (R01–R07) and two non-functional requirements (NFR1–NFR2) in `../ENUNCIADO.md`. No additional product capabilities are introduced.

### Functional scope

- **R01 — Quote:** create a quote from business name, business type, insured value and start date; return the annual premium; apply the 30-day quote validity.
- **R02 — Issue:** issue a policy from a valid quote, retain the quote premium, reject expired quotes and prevent a quote from creating more than one policy.
- **R03 — Endorsement:** change the insured value of an active policy, calculate the new annual premium and record the pro-rata additional/return premium movement.
- **R04 — Cancellation:** cancel an active policy, calculate and record the pro-rata refund movement, and prevent endorsements after cancellation.
- **R05 — History:** show policy versions, premium movements (type, date and amount), and the premium currently in force.
- **R06 — Search:** search by policy number or business name, filter by active/cancelled/expired status, and paginate results.
- **R07 — Review:** define a rule for quotes that require human review, make the rule visible to the agent, and explain in this specification how the rule can be changed.
- **NFR1 — Traceability:** record who, when and why for every premium movement; do not allow past movements to be altered.
- **NFR2 — Errors:** return business-rule and validation failures in one consistent machine-readable API format and show meaningful messages in Angular.

### Deliberate implementation limits

These limits reduce implementation depth without removing a requirement:
- One straightforward screen or view for each required agent task; prioritize clarity and working flows over visual polish.
- Endorsements change only the insured value, as defined by the exercise. No generic policy-editing framework.
- Review uses one candidate-defined rule and a simple approve/reject decision. The rule is visible with the quote; changing it is done by editing the documented application configuration and restarting the API, not by building a separate administration experience.
- History presents the versions and movements required by R05; no separate reporting or analytics experience.
- Search provides the fields, status filters and pagination required by R06; no advanced search builder.
- Use the simplest persistence and deployment setup that makes the solution runnable locally.

If the timebox prevents completion of any stated requirement, record the exact incomplete behavior in the root README. Do not describe a required feature as out of scope.

## 2. Architecture and technology decisions

Use a small modular monolith: Angular SPA → ASP.NET Core Web API → SQLite through Entity Framework Core. Keep rating, date, eligibility and pro-rata calculations in the backend. Angular collects input, invokes API actions and displays API results; it does not calculate authoritative premiums.

- Backend: .NET 10 / ASP.NET Core Minimal APIs.
- Persistence: SQLite through EF Core 10.
- Frontend: Angular 21 standalone application.
- Backend tests: xUnit on .NET 10.
- Monetary arithmetic: `decimal`, rounded to two decimals with `MidpointRounding.AwayFromZero`.
- API enums are serialized as strings.

## 3. Business rules and assumptions

The rules below implement the exercise. Where the statement leaves a detail open, the assumption is identified explicitly.

### 3.1 Rating

1. Insured value must be between EUR 10,000.00 and EUR 2,000,000.00 inclusive.
2. Annual base premium = insured value / 1,000 × business-type rate.
3. Apply a 10% loading only when insured value is strictly greater than EUR 500,000.00.
4. Apply the EUR 150.00 minimum after the loading.
5. Round the final annual premium to two decimals using `MidpointRounding.AwayFromZero`.

| Business type | Rate per EUR 1,000 |
|---|---:|
| Office | 1.20 |
| Retail shop | 2.10 |
| Restaurant | 3.40 |
| Workshop | 4.50 |

### 3.2 Quote

- Business name is required.
- Business type must be Office, Retail shop, Restaurant, or Workshop.
- Start date must be today through today + 60 calendar days, inclusive.
- Quote is valid for 30 calendar days from creation. Assumption: the expiry date is inclusive; the quote becomes expired on the following date.
- A quote can create at most one policy.
- A quote requiring review cannot be issued until approved. Rejected and expired quotes cannot be issued.

### 3.3 Policy term and status

- Term starts on the selected start date.
- Term ends on the day before the same calendar date one year later.
- Start and end dates are inclusive.
- A policy is cancelled when cancelled by the agent. Otherwise, it is active while today is within the term and expired outside the term. Search exposes the three statuses required by R06: active, cancelled and expired.

### 3.4 Manual review (R07)

Candidate-defined rule: quotes with insured value **strictly greater than EUR 500,000.00** require human review before issue. The quote response and quote view show whether review is required and its current decision/status. The agent can approve or reject a quote and provide a reason.

The threshold and enabled flag are application configuration values in the `ReviewRule` section of `appsettings.json`. To change the rule, update those values and restart the API. Update this section of the specification to document the new rule. The quote response exposes whether review is required, and the quote review action records the agent’s decision.

### 3.5 Endorsement proration (R03)

An endorsement effective date must be today or later and within the policy term. It changes insured value and annual premium from that effective date onward.

- `TermDays` = actual calendar days in the full policy term, counting start and end dates.
- `RemainingDays` = calendar days from the endorsement effective date through policy end date, counting both dates.
- `EndorsementMovement` = `(new annual premium - current annual premium) × RemainingDays / TermDays`.
- Positive movement means additional premium; negative movement means return premium.
- Round the final movement amount to two decimals.

Assumption: the effective date is a covered day under the new insured value, so it is included in remaining days.

### 3.6 Cancellation proration (R04)

A cancellation effective date must be today or later and within the policy term.

- `TermDays` = actual calendar days in the full policy term, counting start and end dates.
- `RefundableDays` = calendar days starting the day after the cancellation effective date through policy end date, inclusive.
- `CancellationMovement` = `- current annual premium × RefundableDays / TermDays`.
- Round the final movement amount to two decimals.
- If cancellation is effective on the final day of the term, the refund is EUR 0.00.
- A cancelled policy cannot be endorsed or cancelled again.

Assumption: the cancellation effective date itself is not refundable.

### 3.7 History and traceability (R05 / NFR1)

Every premium movement records:
- Actor (who performed the action).
- Timestamp (when it was recorded).
- Reason (why it was performed).
- Effective date.
- Signed amount and movement type.

The original issue creates policy version 1. Each endorsement and cancellation appends a new policy version. Historical versions and premium movements are append-only; the API provides no update/delete operation for historical movements.

### 3.8 Agent identity

The exercise assumes a single agent role. For this prototype, use a fixed configured demo agent identifier for audit attribution.

## 4. Core entities

- **Quote:** Id, quote number, business name/type, insured value, start date, annual premium, created date, expiry date, status, review-required flag, review decision metadata, optional issued policy reference.
- **Policy:** Id, policy number, source quote, business name/type, current insured value, current annual premium, start/end dates, status, current version number, cancellation metadata.
- **PolicyVersion:** Id, policy id, version number, effective date, insured value, annual premium, reason, actor, created timestamp, status.
- **PremiumMovement:** Id, policy id, movement type (Issue, Endorsement, Cancellation), effective date, signed amount, reason, actor, created timestamp. Append-only.

## 5. API contract

All endpoints are under `/api` and exchange JSON. Dates use `YYYY-MM-DD`; audit timestamps use UTC ISO 8601. Monetary values are EUR decimals with two decimal places.

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/quotes` | Create quote; return premium and review requirement |
| GET | `/quotes/{quoteId}` | Get quote details and status |
| POST | `/quotes/{quoteId}/review` | Approve/reject a quote with decision and reason |
| POST | `/quotes/{quoteId}/issue` | Issue one policy from an eligible quote |
| GET | `/policies` | Search by policy number/business name; filter status; paginate with `page` and `pageSize` |
| GET | `/policies/{policyId}` | Get current policy details |
| POST | `/policies/{policyId}/endorsements` | Change insured value with effective date and reason |
| POST | `/policies/{policyId}/cancellation` | Cancel with effective date and reason |
| GET | `/policies/{policyId}/history` | Return versions and premium movements |

### Representative request payloads

Create quote:
```json
{
  "businessName": "Northwind Bakery",
  "businessType": "Restaurant",
  "insuredValue": 420000.00,
  "startDate": "2026-12-10"
}
```

Review quote:
```json
{
  "approved": true,
  "reason": "Insured value and supporting information reviewed"
}
```

Endorsement:
```json
{
  "newInsuredValue": 550000.00,
  "effectiveDate": "2027-01-15",
  "reason": "Customer increased declared contents value"
}
```

Cancellation:
```json
{
  "effectiveDate": "2027-02-01",
  "reason": "Customer requested cancellation"
}
```

### Response contract

Successful create operations return `201 Created`; successful reads and state changes return `200 OK`. Quote creation returns the quote identifier, business details, insured value, dates, annual premium, quote status, expiry and `requiresReview`. Policy issue returns policy identifier/number, quote reference, term, insured value, premium and status. Endorsement/cancellation responses include the effective date and signed movement amount. History returns ordered policy versions, premium movements and current annual premium. Search returns `items`, `page`, `pageSize`, `totalItems` and `totalPages`.

## 6. Error contract (NFR2)

Return errors using the ASP.NET Core Problem Details shape (`application/problem+json`) with stable extensions:

```json
{
  "type": "https://example.invalid/problems/business-rule",
  "title": "Business rule violation",
  "status": 409,
  "detail": "This quote has already been issued.",
  "code": "QUOTE_ALREADY_ISSUED",
  "traceId": "00-...",
  "errors": {}
}
```

- `400`: malformed requests and validation failures.
- `404`: missing resources.
- `409`: state/business conflicts.
- `500`: unexpected failures.

`code` is stable for frontend handling; `detail` is safe and user-readable. Validation errors populate `errors` by field. Never expose stack traces or sensitive internals.

## 7. Measurable acceptance criteria

- **AC-R01:** Valid quote inputs return a premium matching all four rates, the strict `> 500,000` loading boundary, and the EUR 150 minimum. Invalid values, business types, names and start dates return structured 400 errors.
- **AC-R02:** A valid approved quote issues exactly one policy with the quote premium. Expired, rejected, pending-review or already-issued quotes cannot issue a policy.
- **AC-R03:** An eligible endorsement updates current insured value/premium, appends exactly one version and one signed movement, and rejects dates outside the term or invalid values. Proration counts the effective date.
- **AC-R04:** An eligible cancellation appends one negative refund movement, changes status to Cancelled, and prevents later endorsements/cancellations. Proration begins the day after the effective date.
- **AC-R05:** History returns all versions and movements in chronological order, including type, effective date, amount, actor, timestamp and reason; previous entries remain unchanged after later operations.
- **AC-R06:** Search supports policy number/business name, status filtering, page/pageSize, and returns total count plus the requested page.
- **AC-R07:** Quotes above the configured threshold visibly require review and cannot be issued before approval. Changing the configured threshold/enabled flag and restarting the API changes subsequent quote decisions.
- **AC-NFR1:** Every premium movement has non-empty actor and reason, a timestamp, and cannot be updated or deleted through the API. Policy updates and movement insertions succeed or fail atomically.
- **AC-NFR2:** All expected validation/business errors use the same machine-readable shape and the Angular UI displays a useful message without exposing implementation details.

## 8. Test strategy

Prioritize tests for the specified business rules and boundaries: rating, quote dates/expiry, review eligibility, policy term, issue uniqueness, endorsement and cancellation proration, state transitions, movement traceability/history, search/pagination and the common error response. Add Angular tests for the required forms, status display, policy search/history and API error messages. Test the integrated quote → review → issue → endorsement/history → cancellation journey.

## 9. Risks and limitations

- The exact proration day-count convention is not prescribed by the exercise; the assumptions above make it explicit and testable.
- The policy-number format and review rule are candidate decisions; use a simple generated sequence and the documented threshold.
- The prototype uses a configured demo actor consistent with the single-agent assumption in the exercise.
- If the timebox prevents a requirement from being completed, the root README must state exactly what is incomplete and how it affects the acceptance criteria.
