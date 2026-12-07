# Northgate Cover — Technical Assessment Submission

This repository contains the Northgate Cover technical exercise: an Angular single-page agent portal backed by a .NET 10 Web API and SQLite.

## AI tools used

- **ChatGPT (OpenAI, GPT-6):** used for specification drafting, architecture and business-rule review, implementation support, Angular troubleshooting, test analysis, and documentation review.
- **Claude (Anthropic):** also used as an AI-assisted development and review tool during the technical exercise. Its assistance was used alongside ChatGPT for specification/code review and implementation refinement.
- AI output was treated as a proposal, not as an authority. The candidate reviewed the changes, ran the application locally, exercised the API through Scalar and the UI, inspected browser Network requests, and corrected issues found during those checks. The questionnaire is intentionally not completed with AI; it must be answered individually.

## Development approach — Spec-Driven Development (SDD)

The technical exercise followed a **Spec-Driven Development (SDD)** workflow: define the expected behavior and acceptance criteria before using the specification to guide implementation and verification.

1. **Understand the source requirements:** use `prueba/ENUNCIADO.md` as the read-only source of truth (R01–R07, NFR1 and NFR2).
2. **Specify before implementation:** document scope, measurable acceptance criteria, business-rule assumptions, date/proration conventions, review-rule configuration, and the frontend/backend API contract in `prueba/especificacion/ESPECIFICACION.md`.
3. **Plan the work:** break the specification into phases and requirement-mapped tasks in `prueba/especificacion/plan.md` and `prueba/especificacion/tasks.md`.
4. **Implement against the specification:** build the Angular SPA, .NET Minimal API, domain calculations, persistence, and unit tests against those documented behaviors.
5. **Verify and reconcile:** run backend tests, build the frontend, manually exercise the UI/API, and record gaps or qualifications in `prueba/REVISION_FINAL.md`.

The specification and task files are retained in the repository to make the intended behavior and implementation scope reviewable. The available ZIP does not contain Git history, so it cannot independently prove the exact chronological order of specification and implementation commits.

## Specification summary

The solution addresses R01–R07 and NFR1–NFR2 from `prueba/ENUNCIADO.md`:

- Create quotes and calculate annual premiums using the four business-type rates, the strict `> EUR 500,000` loading threshold and EUR 150 minimum.
- Require manual review for quotes above the configured threshold; approve/reject with a reason before issue.
- Issue a policy from an eligible quote only once.
- Endorse active policies and calculate a signed pro-rata premium movement.
- Cancel active policies and calculate a pro-rata refund movement.
- Show policy versions and premium movements; search/filter/paginate the policy register.
- Return structured business-rule/validation errors for application-controlled failures and show useful feedback in the Angular UI.

The detailed assumptions, acceptance criteria and API contract are in `prueba/especificacion/ESPECIFICACION.md`. The specification is the working contract for implementation; changes and qualifications are recorded rather than silently changing the source exercise.

## Decisions taken

- **Modular monolith:** one ASP.NET Core API keeps the small exercise straightforward while separating domain concepts into focused types.
- **SQLite + EF Core:** lightweight persistence with no separate database server required for local evaluation.
- **Angular standalone SPA:** the frontend calls the real API; it does not simulate quote or policy operations.
- **Pro-rata conventions:** endorsement counts its effective date; cancellation refunds from the following day. Both use inclusive term-day counts and round to two decimals using `AwayFromZero`.
- **Manual review:** quotes with insured value strictly greater than EUR 500,000 require review by default. `ReviewRule:Enabled` and `ReviewRule:InsuredValueThreshold` in backend `appsettings.json` control the rule; restart the API after changing them.
- **Audit attribution:** use the fixed actor `demo-agent` for this single-agent prototype.
- **Problem Details:** use the ASP.NET Core Problem Details pipeline for a consistent `application/problem+json` response, with application-specific `code`, `traceId`, and validation `errors` extensions. The extensions are part of this API's contract, not standard RFC 9457 members.
- **Configuration over administration UI:** expose the review rule through `appsettings.json` rather than building a separate administration endpoint, since the exercise asks for a configurable rule and an explanation of how to change it, not a rule-management screen.

## Options discarded

- A separate database server was rejected because it adds setup and operational overhead without helping demonstrate the required rules.
- A microservices architecture was rejected as disproportionate for the scope and timebox.
- Mocked frontend data was rejected because the assessment explicitly requires the Angular application to use the backend for data and actions.
- Authentication was not implemented because the assessment explicitly states that authentication is out of scope and permits assuming a single agent role.

## Corrections made to AI output

- Corrected the frontend development proxy target to the actual local API origin (`http://localhost:5000`) after inspecting the browser Network panel and identifying requests being served by Angular with HTTP 404.
- Corrected Angular change-detection handling for asynchronous HTTP subscription callbacks so successful quote creation, issue actions, loading state and policy-register refreshes render without requiring navigation to another menu.
- Aligned the specification's review request payload with the implemented API (`approved: boolean`, `reason`) and aligned the response property name to `requiresReview`.
- Corrected backend documentation: the review threshold is configured in `appsettings.json`; there is no review-rules administration endpoint.
- Clarified that authentication is intentionally out of scope and that `demo-agent` is a fixed prototype audit actor.

## How to run the tests

### Backend unit tests

Requirements: .NET 10 SDK. Stop the API process before running tests on Windows, otherwise the running `NorthgateCover.Api.exe` can lock the build output. From the `prueba` directory:

```powershell
dotnet test .\tests\NorthgateCover.UnitTests\NorthgateCover.UnitTests.csproj -p:UseAppHost=false
```

The unit tests cover rating by business type, minimum premium, insured-value boundaries, large-value loading boundary, quote date validity/expiry, review eligibility, policy term dates/leap-year day counts, and endorsement/cancellation proration.

**Current test limitation:** the repository has domain unit tests only. HTTP/API integration tests and Angular component tests have not been added. The command above must complete with a passing test summary on the evaluation machine; a restore/build message alone is not a passing test result.

### Frontend

The Angular project currently has build/start scripts but no configured component-test suite. From `prueba/src/frontend`:

```powershell
npm ci
npm run build
```

## Run backend and frontend together

Use two terminals.

**Terminal 1 — backend**, from `prueba/src/backend/NorthgateCover.Api`:

```powershell
dotnet restore
dotnet run --urls http://localhost:5000
```

The API health endpoint is `http://localhost:5000/health`; Scalar is available at `http://localhost:5000/scalar` in Development.

**Terminal 2 — frontend**, from `prueba/src/frontend`:

```powershell
npm ci
npm start
```

Open `http://localhost:4200`. The Angular development proxy forwards `/api` and `/health` to the backend on port 5000.

## Items intentionally not included (timebox and scope)

The assessment explicitly says that the indicative four-hour timebox does not require every possible improvement. The following items were deliberately not added; these are implementation/test-depth cuts, not additional product requirements being reclassified as out of scope:

| Item not included | Reason | Impact / current treatment |
|---|---|---|
| Authentication, user accounts and role management | Explicitly out of scope in `ENUNCIADO.md`; the exercise permits assuming one agent. | Audit attribution uses the fixed `demo-agent` prototype actor. |
| Review-rule administration endpoint or UI | R07 requires a visible rule and a documented way to change it, not an administration feature. | Change `ReviewRule:Enabled` or `ReviewRule:InsuredValueThreshold` in `appsettings.json` and restart the API. |
| API integration tests | Timebox prioritized domain-rule tests and manual end-to-end verification. | HTTP contracts, persistence transactions, duplicate issue and framework-generated binding errors are not covered by automated integration tests. |
| Angular component / browser automation tests | Timebox prioritized a working real-API UI and production build. | UI workflows were manually exercised; there is no automated Angular component/e2e suite. |
| Database-enforced immutable audit ledger | A full tamper-proof audit store is beyond this local prototype. | Historical records have no update/delete API routes and operations append versions/movements; direct database modification is not technically prevented. |
| EF Core migrations | `EnsureCreated` keeps first-run setup simple for the assessment. | Schema evolution and production migration strategy remain future work. |
| Advanced search, reporting and analytics | R06 asks only for policy/business-name search, status filtering and pagination; R05 asks for policy history. | Only the required register and history views are implemented. |
| Distributed services, message broker and deployment infrastructure | A single small agent workflow does not justify distributed complexity. | The backend remains one modular monolith and one deployable API. |

## Observations and limitations

- Authentication is deliberately absent, as required by the exercise scope. The application assumes one agent; `demo-agent` is a fixed audit identity and must not be mistaken for authenticated identity in a production system.
- SQLite is initialized with `EnsureCreated` for this time-boxed prototype; a production system should use EF Core migrations and an explicit migration strategy.
- The review threshold is changed through configuration and an API restart, not through an administration endpoint.
- The current tests are domain unit tests. API integration tests and Angular component tests remain future improvements.
- The current backend executable must be stopped before rebuilding/testing on Windows to avoid file-lock errors.
- The candidate should review and own every implementation and README statement before publishing the repository. Do not publish generated local databases, build outputs, `node_modules`, secrets, CV details or other personal/confidential data.

## Questionnaire

`cuestionario/PREGUNTAS.md` contains the 16 scenarios and `cuestionario/respuestas.md` remains the original blank answer template. The questionnaire is intentionally left for the candidate to complete independently.


## Dependencias .NET

Las dependencias directas de EF Core SQLite y ASP.NET Core OpenAPI se mantienen en la línea .NET 10 y se actualizaron a versiones de mantenimiento:

- `Microsoft.EntityFrameworkCore.Sqlite`: `10.0.14`
- `Microsoft.AspNetCore.OpenApi`: `10.0.15`

Estas versiones actualizan las dependencias transitivas asociadas a las alertas NU1903 detectadas. Después de restaurar paquetes, verifica el grafo resuelto y ejecuta nuevamente las pruebas:

```powershell
dotnet restore
dotnet list package --include-transitive
dotnet list package --vulnerable --include-transitive
dotnet test .\tests\NorthgateCover.UnitTests\NorthgateCover.UnitTests.csproj
```



## Final review status

See `prueba/REVISION_FINAL.md` for the requirement-by-requirement comparison against `prueba/ENUNCIADO.md`, verified evidence and remaining delivery checks. The backend unit-test evidence supplied by the candidate is 22 passed / 0 failed. The API package scan reported no vulnerable packages; the test-project scan and Angular production build still need their final outputs recorded. Authentication is intentionally out of scope under the assessment statement.


## Architecture diagrams

The diagrams below describe the implementation as it exists in this repository. They are logical views of one deployable backend, not a proposal for a microservices system.

### Modular monolith

![Northgate Cover — Modular Monolith Architecture](prueba/docs/diagrams/01-monolithic-architecture.png)

### Quote-to-policy flow

![Northgate Cover — Quote-to-Policy Flow](prueba/docs/diagrams/02-quote-to-policy-flow.png)

### Policy lifecycle and audit trail

![Northgate Cover — Policy Lifecycle and Audit](prueba/docs/diagrams/03-policy-lifecycle-audit.png)
