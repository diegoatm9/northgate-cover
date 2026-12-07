# Northgate Cover — Technical Assessment Submission

This repository contains the Northgate Cover technical exercise: an Angular single-page agent portal backed by a .NET 10 Web API and SQLite.

## AI tools used

- **ChatGPT (OpenAI, GPT-6):** specification drafting, architecture and business-rule review, implementation support, Angular troubleshooting, test analysis, and documentation review.
- **Claude (Anthropic):** AI-assisted specification/code review and implementation refinement, used alongside ChatGPT.
- AI output was treated as a proposal. The candidate reviewed changes, ran the application locally, exercised the API through Scalar and the UI, inspected browser Network requests, and corrected issues found. The questionnaire remains blank for independent completion.

## Development approach — Spec-Driven Development (SDD)

1. Read `prueba/ENUNCIADO.md` as the read-only source of truth (R01–R07, NFR1 and NFR2).
2. Define scope, measurable acceptance criteria, assumptions, date/proration conventions, review-rule configuration, and the frontend/backend API contract in `prueba/especificacion/ESPECIFICACION.md`.
3. Plan the work in `prueba/especificacion/plan.md` and `prueba/especificacion/tasks.md`.
4. Implement the Angular SPA, .NET Minimal API, domain calculations, persistence, and unit tests against the specification.
5. Verify and reconcile results in `prueba/REVISION_FINAL.md`.

The supplied ZIP does not contain Git history, so it cannot independently prove the chronological order of specification and implementation commits.

## Solution decisions

- Modular monolith: one ASP.NET Core API with focused domain types.
- SQLite + EF Core for lightweight local persistence.
- Angular standalone SPA calling the real API (no mocked quote/policy actions).
- Pro-rata conventions: endorsement counts its effective date; cancellation refunds from the following day; inclusive term-day counts; two-decimal `AwayFromZero` rounding.
- Manual review by default for insured value strictly greater than EUR 500,000. Configure `ReviewRule:Enabled` and `ReviewRule:InsuredValueThreshold` in backend `appsettings.json`, then restart the API.
- Fixed `demo-agent` actor for this single-agent prototype.
- ASP.NET Core Problem Details responses use `application/problem+json`, with application-specific `code`, `traceId`, and validation `errors` extensions.
- Authentication is intentionally excluded because the exercise explicitly says it is out of scope.

## AI-assisted corrections

- Corrected the frontend proxy target to `http://localhost:5000` after diagnosing HTTP 404 requests in the browser Network panel.
- Corrected Angular change-detection handling so asynchronous HTTP results refresh UI state without navigating between menus.
- Aligned review request/response property names with the API (`approved`, `reason`, `requiresReview`).
- Corrected documentation to describe configuration-based review rules, not a nonexistent administration endpoint.

## Run locally

Backend, from `prueba/src/backend/NorthgateCover.Api`:

```powershell
dotnet restore
dotnet run --urls http://localhost:5000
```

Frontend, from `prueba/src/frontend`:

```powershell
npm ci
npm start
```

Open `http://localhost:4200`. Health: `http://localhost:5000/health`; Scalar: `http://localhost:5000/scalar` in Development.

Backend tests, from `prueba`:

```powershell
dotnet test .\tests\NorthgateCover.UnitTests\NorthgateCover.UnitTests.csproj -p:UseAppHost=false
```

The candidate-reported test result is 22 passed / 0 failed. API package scan reported no vulnerable packages. See `prueba/REVISION_FINAL.md` for the requirement-by-requirement review and remaining qualifications. API integration tests and Angular component/e2e tests were not added within the timebox.

## Diagrams

![Modular monolith architecture](prueba/docs/diagrams/01-monolithic-architecture.png)

![Quote-to-policy flow](prueba/docs/diagrams/02-quote-to-policy-flow.png)

![Policy lifecycle and audit](prueba/docs/diagrams/03-policy-lifecycle-audit.png)

## Questionnaire

`prueba/cuestionario/PREGUNTAS.md` contains the scenarios. `prueba/cuestionario/respuestas.md` remains blank for the candidate to complete independently.
