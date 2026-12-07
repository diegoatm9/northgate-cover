# Implementation Plan

## Goal
Deliver the requirements in `ENUNCIADO.md` with the smallest coherent end-to-end implementation. `ESPECIFICACION.md` records the chosen scope, assumptions, acceptance criteria and API contract.

## Current baseline — final review (2026-12-07)
- .NET 10 Minimal API, EF Core 10 and SQLite are implemented.
- Angular 21 standalone SPA is implemented and wired to the real API through the local development proxy.
- The candidate has manually exercised quote creation, review/approval, issue, policy search/detail/history, endorsement and cancellation through the UI/API in the local environment.
- Backend unit tests: 22 passed, 0 failed, as evidenced by the candidate's local `dotnet test` output.
- Backend package vulnerability scan: no vulnerable packages reported for `NorthgateCover.Api`. The test-project scan output was not present in the supplied evidence, so that result remains unverified.
- Angular production build and automated frontend tests have not been evidenced. The frontend package has a build script but no component-test files are included.
- HTTP/API integration tests are not included.

## Scope guardrails
- Implement R01–R07 and NFR1–NFR2; do not add product capabilities outside the assessment.
- Endorsements change only insured value.
- Keep the review rule visible and configurable through backend configuration.
- Prefer working end-to-end flows and clear error handling over additional visual polish.
- Record any incomplete acceptance criterion accurately in the root README.

## Remaining verification before repository publication
1. From `prueba/src/frontend`, run `npm ci` and `npm run build`; record the actual result.
2. Run the vulnerable-package scan for both the API and test projects; retain the output.
3. If time permits, add focused API integration tests for HTTP status/error contracts, duplicate issue, search/pagination and state transitions. Do not claim these are covered by the current 22 domain tests.
4. Review the final public repository contents and ensure no local database, `bin`, `obj`, `node_modules`, secrets, CV or personal data is committed.
5. Publish with meaningful incremental commits. The supplied ZIP cannot demonstrate commit history or prove the specification preceded implementation; ensure the Git history does.

## Definition of done
- .NET API builds and backend unit tests pass in .NET 10.
- Angular production build succeeds and the app runs against the API.
- Required workflows are demonstrable through the real backend.
- Proration assumptions are explicit and tested.
- README states verified behavior and remaining test limitations honestly.
