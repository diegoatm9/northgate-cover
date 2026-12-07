# Final requirement review — Northgate Cover

Review basis: the supplied `ENUNCIADO.md`, `ESPECIFICACION.md`, source files in this package, and the candidate's screenshots/results shared during the review. This is a source review plus reported local manual verification; it is not a fresh execution of the application in this environment.

## Overall assessment

The implementation covers the required product workflows at prototype level. The candidate has reported successful local end-to-end use of the Angular UI and API. The backend unit-test run shows 22 passed and 0 failed. The API project vulnerability scan reported no vulnerable packages. The candidate subsequently reported successful test-project vulnerability scanning and Angular production build; these are reported local results, not freshly reproduced in this review environment.

## Requirement matrix

| Requirement | Assessment | Evidence / remaining qualification |
|---|---|---|
| R01 Quote | Implemented | API validates business name, business type via rating calculator, insured value, start-date window, calculates premium and sets expiry. Domain tests cover rates, min, insured-value bounds and date boundaries. |
| R02 Issue | Implemented | API permits only approved/unexpired quotes, preserves quote premium, creates initial version and issue movement. QuoteId has a unique index. No automated HTTP integration test for duplicate/concurrent issue. |
| R03 Endorsement | Implemented | Active-policy guard, date/value validation, signed proration, version and movement append. Domain tests cover first/last/middle dates. No automated endpoint integration tests. |
| R04 Cancellation | Implemented | Active-policy guard, date validation, refund movement recorded as negative amount, cancelled version appended. Domain tests cover first/last/middle dates. No automated endpoint integration tests. |
| R05 History | Implemented | API returns ordered versions and movements with actor, timestamp, reason, effective date and amount; UI displays them. |
| R06 Search | Implemented | API supports policy number/business name search, three status filters and page/pageSize metadata; UI has search, filter and pagination. Automated API tests absent. |
| R07 Review | Implemented | Configurable threshold and enabled flag; quotes above threshold require review; UI supports approve/reject and reason. Configuration change requires API restart, documented in specification. |
| NFR1 Traceability | Partially enforced for prototype | Movements and versions record fixed `demo-agent`, timestamp and reason. There are no API update/delete routes, so the application exposes an append-only history. Direct database modification is not prevented by a database-level immutable ledger. Fixed actor is allowed by the single-agent assumption. |
| NFR2 Errors | Implemented for application-controlled errors; framework edge cases need smoke verification | Application validation/business errors use Problem Details and stable codes; Angular displays errors. A central Problem Details customization adds fallback codes and `traceId` to generated Problem Details responses. There are no API integration tests; malformed JSON, unsupported enum values and framework binding failures still require local smoke verification against the final source. |

## Confirmed test evidence

- Backend `dotnet test`: 22 total, 22 passed, 0 failed, 0 skipped.
- Backend project package scan: no vulnerable packages reported.
- Test-project package scan: candidate subsequently reported no vulnerable packages.
- Angular production build: candidate subsequently reported a successful build.
- These two results are candidate-reported and were not freshly reproduced in this source-review environment.

## Items to address before pushing

### Must do
1. Run the final NFR2 smoke checks against the exact source to be pushed: malformed JSON, unsupported enum, unknown resource and a known business conflict; verify HTTP status, `code`, `traceId` and preserved domain codes.
2. Check `git status` and ensure no SQLite database, `bin`, `obj`, `node_modules`, secrets, CV or personal data is committed.
3. Push to a public repository as requested by the exercise.
4. Use multiple meaningful commits. The reviewed ZIP does not contain Git history, so it cannot prove the specification was committed before implementation.

### Recommended if time remains
1. Add a small ASP.NET Core integration-test suite for the most important HTTP contracts: create quote, approve/reject, issue once, conflict on second issue, endorsement/cancellation and history.
2. Add a few Angular component tests for form submission, status rendering and API error notifications.
3. Verify NFR2 for malformed JSON and framework model-binding failures; ensure those responses have the same machine-readable shape and stable code if possible.

## Design observations to be ready to explain

- Authentication is not missing: it is explicitly out of scope in the exercise. The app assumes one agent and uses `demo-agent` for audit attribution.
- SQLite + EF Core and a modular monolith are proportionate to the four-hour exercise.
- Endorsement proration counts the effective date; cancellation refund starts the following day. These assumptions are explicitly documented and unit-tested.
- The policy history exposes the latest annual premium even after cancellation. This should be described as the last annualized premium before cancellation, not as a premium still accruing after cancellation.
- The API calculates authoritative premiums and movements; Angular submits actions and displays backend results.

## Items deliberately not included

The following are documented scope/timebox cuts, not requirements that can be silently marked complete:

- **Authentication and user/role management:** explicitly excluded by the exercise; a single agent is assumed and `demo-agent` is used for audit attribution.
- **Review-rule administration endpoint/UI:** not required by R07. The rule is changed through `appsettings.json` and an API restart, as documented in the specification.
- **API integration tests:** not added; domain unit tests and reported manual API/UI verification were prioritized. Consequently, HTTP status/Problem Details contracts, duplicate/concurrent issue behavior and transaction rollback behavior lack automated endpoint coverage.
- **Angular component/e2e tests:** not added; the Angular production build and manual UI flow were prioritized.
- **Database-level immutable audit enforcement:** no update/delete API routes exist, but a direct database operator could still modify records. A database-enforced append-only ledger was not implemented.
- **EF Core migrations:** `EnsureCreated` is used for simple local bootstrap; migrations and schema evolution are future production work.
- **Advanced search/reporting/analytics:** only the search fields, status filters, pagination and policy history requested by R05/R06 are included.
- **Microservices, message broker and distributed deployment:** deliberately not introduced; this is a modular monolith with one backend deployable unit.

## SDD and AI usage

The project uses a Spec-Driven Development workflow: the exercise statement is translated into `especificacion/ESPECIFICACION.md` (scope, acceptance criteria, assumptions, proration rules and API contract), decomposed in `plan.md` and `tasks.md`, implemented in the backend/frontend, and reviewed against the requirements in this document. ChatGPT and Claude were used as AI-assisted tools for specification, implementation support and review. The candidate reviewed and corrected AI output and performed local verification. The questionnaire remains intentionally separate and is not AI-assisted.

## Questionnaire

The 16 questionnaire scenarios are present in `cuestionario/PREGUNTAS.md`. `cuestionario/respuestas.md` remains blank intentionally, as agreed. Leave this for the separate preparation session.
