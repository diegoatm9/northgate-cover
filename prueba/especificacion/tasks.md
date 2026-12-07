# Implementation Tasks

Status is based on the current source package and the candidate's local test evidence. A checked item means implemented and/or verified as explicitly stated; it does not imply complete automated integration coverage.

## A. Specification and scope
- [x] A1. Keep `ESPECIFICACION.md` aligned with R01–R07 and NFR1–NFR2.
- [x] A2. Define rating rules and boundary values.
- [x] A3. Define quote validity and start-date boundaries.
- [x] A4. Document the candidate-defined review rule and configuration change procedure.
- [x] A5. Document endorsement and cancellation proration assumptions.
- [x] A6. Document API contract and measurable acceptance criteria.

## B. Backend — R01 / R07 Quote and review
- [x] B1. .NET API builds (candidate local run).
- [x] B2. Create quotes with required business details.
- [x] B3. Calculate annual premium using four rates, strict loading boundary and minimum premium.
- [x] B4. Enforce insured-value and start-date validation.
- [x] B5. Enforce 30-day quote validity.
- [x] B6. Apply configured review rule and expose review/status fields.
- [x] B7. Support approve/reject decision and reason.
- [x] B8. Domain unit tests cover rating, date/expiry and review boundaries.

## C. Backend — R02 Issue
- [x] C1. Issue a policy from an eligible quote.
- [x] C2. Preserve quote annual premium.
- [x] C3. Reject expired, rejected and pending-review quotes.
- [x] C4. Prevent a quote from creating more than one policy (status guard plus unique QuoteId index).
- [x] C5. Create initial policy version and issue premium movement.
- [ ] C6. Automated API tests for issue eligibility and duplicate issue behavior (not included; manual API/UI checks only).

## D. Backend — R03 / R04 Endorsement and cancellation
- [x] D1. Implement endorsement for active policies.
- [x] D2. Validate effective date and insured-value range.
- [x] D3. Calculate and record signed pro-rata endorsement movement.
- [x] D4. Append policy version for endorsement.
- [x] D5. Implement cancellation of active policies.
- [x] D6. Validate cancellation effective date.
- [x] D7. Calculate and record signed pro-rata cancellation refund.
- [x] D8. Append cancelled policy version and reject subsequent policy actions.
- [x] D9. Domain tests cover first/last-day and middle-term proration cases; endpoint state transitions are not covered by automated integration tests.

## E. Backend — R05 / R06 / NFR1 / NFR2
- [x] E1. Return policy versions, premium movements and current annual premium in history.
- [x] E2. Record actor, timestamp and reason for movements.
- [x] E3. No API update/delete endpoints exist for historical movements.
- [x] E4. Search by policy number and business name.
- [x] E5. Filter active, cancelled and expired status.
- [x] E6. Return paginated results and metadata.
- [x] E7. Application-controlled validation/business errors use Problem Details with stable codes.
- [x] E8. Frontend presents API errors; automated API contract tests are not included.

## F. Angular 21 — required agent workflows
- [x] F1. Angular application exists under `prueba/src/frontend/`.
- [x] F2. API proxy and typed API service are configured.
- [x] F3. Quote creation and premium/review status display.
- [x] F4. Quote review decision and issue action.
- [x] F5. Policy search, status filter and pagination.
- [x] F6. Policy detail and history display.
- [x] F7. Endorsement form and movement display through history.
- [x] F8. Cancellation form and refund display through history.
- [x] F9. Validation/business errors are displayed through success/error notifications.
- [ ] F10. Angular component/unit tests (not included).
- [ ] F11. Production build verification (candidate must run `npm ci` and `npm run build` and retain the result).

## G. Integration and delivery
- [x] G1. API has been run locally with SQLite.
- [x] G2. Angular has been run locally and API requests were observed through the proxy.
- [x] G3. Quote → review when required → issue was manually exercised.
- [x] G4. Endorsement → history was manually exercised.
- [x] G5. Cancellation → history and cancelled-policy restrictions were manually exercised.
- [x] G6. Backend unit tests: 22 passed, 0 failed (candidate evidence). Frontend tests are absent; frontend build remains unverified.
- [x] G7. Root README contains setup, run and test instructions.
- [x] G8. Known test limitations are documented.
- [x] G9. Root README declares AI tools and concrete corrections made.
- [ ] G10. Git commit history cannot be assessed from the supplied ZIP; publish with small, meaningful commits.

## Final known limitations
- No authentication: intentionally out of scope per the exercise.
- Fixed `demo-agent` audit identity: prototype assumption documented in the specification.
- Domain unit tests only; no HTTP/API integration tests or Angular component tests.
- Angular production build not yet evidenced in the supplied review materials.
- SQLite uses `EnsureCreated`; migrations are a production improvement, not required for this prototype.
