# Answers

Write each answer under the block with the same id. Decision first, then reasoning. Do not copy the scenario back; use its figures and constraints.

---

## Q01
*About 200 words.*

My first priority would be to identify what changed last Monday. Since there was no deployment, I wouldn't assume the application is responsible.

I'd start with Query Store, comparing execution plans before and after the slowdown. I'd review logical reads, wait statistics, index usage, statistics updates and parameter sniffing. I'd pay particular attention to customers with more than 200,000 orders, since the issue mainly affects high-volume customers.

I'd organize the three developers into focused workstreams:

- **Developer 1:** Investigate query performance, execution plans and identify the root cause.
- **Developer 2:** Evaluate index improvements and test them using high-volume customer data.
- **Developer 3:** Review application behavior and prepare regression tests.

As the TL, I'd coordinate the investigation, review the findings and stay involved in the technical decisions.

I'd evaluate a composite index based on `customer_id`, `created_at` and potentially `status`, but I wouldn't choose the column order without checking selectivity and the actual execution plan. I'd also consider including frequently selected columns to reduce key lookups.

I'd postpone caching, partitioning and architectural changes. With a Thursday demo, I'd prioritize a targeted, low-risk fix.

If the evidence points to blocking, resource contention or parameter sniffing rather than indexing, I'd adjust the approach accordingly.

My goal is to fix the root cause without introducing unnecessary risk before the demo.
---

## Q02
*Write the message itself, 120-200 words.*

Hi,

We are currently experiencing an issue with the document-upload service. Since 14:10, approximately 35% of uploads have failed, affecting around 900 field employees. This creates a potential risk for Friday's payroll process, which depends on these documents and is due at 17:00.

I'm taking ownership of the incident. Our initial findings suggest that the service may have reached its storage capacity, but this has not yet been confirmed.

I'm coordinating the investigation and will first validate the cause. If confirmed, I'll apply the configuration change, which should take approximately one hour.

If additional capacity is required or the configuration change doesn't resolve the issue, I'll escalate the request to Infrastructure immediately. Their usual turnaround is one business day.

I'll provide another update within one hour, including the investigation results, recovery status and any remaining risks to Friday's payroll deadline. I can't guarantee full recovery within that timeframe, but I'll make sure we have a clear recovery plan.

Thanks.

DIEGO TRUJILLO

---

## Q03
*About 250 words.*

I'd choose a **modular monolith** with clear domain boundaries and a well-defined API layer (pretty similar to the test I did for the exercise).

Given the team size, five-month deadline and mostly relational data, microservices would introduce unnecessary complexity around deployments, monitoring and data consistency.

I'd organize the backend into business modules with clear responsibilities and interfaces, keeping pricing rules and document generation isolated because they change more frequently. This would allow us to evolve those areas without introducing distributed system complexity.

For the team, I'd assign two backend developers to the core domain, one to pricing rules, and one to document generation and partner integrations. The two frontend developers would own the SPA and API integration. QA would be involved from the beginning, focusing on automated, integration and regression testing.

As the TL, I'd own architecture decisions, coordinate dependencies and review critical implementations. I'd use managed API Management for partner authentication, rate limiting and API versioning.

To meet the 99.9% availability target, I'd prioritize multiple application instances, health checks, monitoring, redundancy and safe deployment and rollback strategies.

The main trade-off is limited independent deployment and scaling. I'd avoid microservices for now due to their operational overhead.

I'd reconsider this approach if specific modules required independent scaling, deployment or stronger fault isolation.

My goal is to deliver a maintainable solution within five months while meeting the availability requirements.

---

## Q04
*About 200-250 words.*

The biggest problem is the lack of separation of concerns, but the most critical issue is duplicated business logic. Discount rules are implemented in both .NET and Angular, creating inconsistencies and making changes risky. The three production defects show this is already affecting the business.

I'd address this incrementally, starting with discounts. The backend should be the single source of truth for business rules. I'd extract discount calculations into a dedicated domain service, cover the rules with unit tests, and remove the duplicated calculations from Angular.

Next, I'd break down the OrderService into smaller responsibilities: order orchestration, persistence, external integrations and email notifications. I'd use dependency injection, interfaces and HttpClientFactory to make these components easier to test and maintain.

In Angular, I'd move HTTP communication into dedicated services, keep the component focused on presentation and form interaction, and use shared validators where appropriate.

As the TL, I'd prioritize the highest-risk areas, define the refactoring approach, review the implementation and ensure regression tests are in place before releasing changes.

I'd deliberately keep the modular monolith and avoid introducing unnecessary abstractions or microservices. With a team of four, maintainability and delivery speed matter more than architectural complexity.

I'd reconsider this approach if the domain became significantly more complex or modules required independent deployment or scaling.

---

## Q05
*About 250 words.*

I wouldn't commit to the full 34-point story with a velocity of 30 points and only eight working days remaining. First, I'd ask the Product Owner what the sponsor expects to see at the sprint review: a working upload flow or a complete document approval process.

I'd split the story into smaller increments. For this sprint, I'd target a secure upload flow with backend validation, file storage, malware scanning and clear feedback to the supplier.

I'd clarify the allowed file types, size limits, approval responsibility and expected behavior when scanning or uploading fails. These decisions are essential before accepting real documents.

I'd organize the work so backend developers handle validation, storage and scanning integration, frontend developers build the upload experience, and QA validates successful uploads, rejected files and failure scenarios. I'd coordinate dependencies and agree on the scope with the PO.

**Acceptance criteria for the first slice:**
- Suppliers can upload supported file types within the agreed size limit.
- Invalid files are rejected with a meaningful error.
- Uploaded documents remain in a `PendingScan` state until malware scanning completes.
- Only documents marked as clean can proceed to approval or registration.
- Rejected files are isolated and cannot be accessed as valid documents.
- Failed uploads provide feedback and do not create incomplete records.

I'd postpone advanced approval workflows and notifications if they are not essential for the first slice.

I'd change the commitment if security dependencies or scanning integration cannot be completed safely within the sprint. I'd rather demonstrate a smaller, secure feature than promise an upload flow that exposes the business to risk.

---

## Q06
*About 200-250 words.*

My first suspicion would be thread pool starvation or connection exhaustion caused by the new partner integration. The increase in thread count and socket errors, combined with low CPU usage, suggests requests are spending too much time waiting on external I/O.

I'd first review distributed traces, partner response times, thread pool metrics, HTTP connection reuse, timeout settings and the mapping layer's execution time.

I'd organize the five developers into three workstreams:

- Two developers investigate the partner integration, HTTP connection management, timeouts and retry policies.
- Two developers analyze the mapping layer, application performance and possible bottlenecks.
- One developer focuses on regression testing and validating potential fixes.

As the TL, I'd coordinate the investigation, review the findings and lead the containment decisions. I'd prioritize reviewing HttpClientFactory usage, introducing appropriate timeouts, circuit breakers and concurrency limits where needed.

I wouldn't perform a full rollback because of the regulatory requirement. Instead, I'd isolate the new integration behind a feature flag if possible, preserving the regulatory changes.

I'd postpone major refactoring or infrastructure scaling until we identify the root cause.

If evidence points to database contention or another bottleneck, I'd adjust the investigation accordingly.

My priority is to stabilize production quickly without compromising regulatory compliance.

---

## Q07
*Write the message itself, 120-200 words.*

Hey team,

I agree that the current state management is becoming painful to work with, and I also think we should address the Angular upgrade. Thanks for bringing this up.

My only concern is the timing. With the client release just three weeks away, taking on a state management migration and two major Angular upgrades in the same sprint could introduce regressions that are difficult to identify and fix before release.

I'd suggest we take a slightly different approach. For this sprint, let's keep our main focus on the release and use the existing architecture, making targeted improvements where they're needed. We can also have one of the five developers spend a short, time-boxed period reviewing the upgrade path, compatibility issues and state management options, without starting the migration yet.

Once the release is out, we can review those findings together, agree on the best approach and split the work into smaller, manageable steps.

I don't want us to keep carrying technical debt unnecessarily. I just want to make sure we improve things without putting the upcoming release at risk.

Let's discuss this in our next team meeting and agree on the plan together.

---

## Q08
*About 200-250 words.*

I would choose **NgRx SignalStore** for managing shared application state.

The main issue is not the current library itself, but the lack of a predictable way to keep shared data synchronized across screens. Since filters, the selected order and notifications are used in different parts of the application, I would centralize that state instead of allowing each screen to manage its own version.

SignalStore provides a lightweight structure using Angular Signals, with clear methods for updating state and computed values for reading it. For server push notifications, I would integrate the existing RxJS stream and update the store whenever a new event arrives.

I would organize the state by feature and keep local UI state inside components. I would migrate the three shared state areas first, rather than rewriting the entire application.

The trade-off is introducing another pattern for the team to learn. However, I think the consistency and maintainability benefits justify it, especially with 40 screens expected. I would support the junior developer with clear conventions and examples.

I would discard the idea of continuing to expand loosely coupled BehaviorSubject services as our main shared state solution. I would also avoid putting every UI variable into a global store.

If the application developed more complex state transitions, extensive cross-feature workflows or a need for stricter event-driven debugging, I would reconsider NgRx Store for those requirements.

---

## Q09
*About 250-300 words.*

I would use an incremental migration strategy, not a full rewrite or an immediate move to microservices. With 12 months, eight developers, six integrations and no automated tests, reducing migration risk must come first.

**Months 1–2: Understand and stabilize.** I'd map the six integrations, the 400 stored procedures and the most critical business flows. I'd involve the team in adding characterization tests around existing behavior. I'd prioritize the two modules responsible for most incidents, especially the one with monthly business-rule changes.

**Months 3–4: Prepare the cloud environment.** I'd establish deployment pipelines, monitoring, security, backups and rollback procedures. I'd validate compatibility with the managed hosting options and SQL Server services.

**Months 5–8: Migrate incrementally.** I'd move the application while keeping the monolith together initially. I'd validate database compatibility and migrate integrations progressively, rather than changing everything at once. The team would work in parallel across application changes, database compatibility and integration testing.

**Months 9–10: Validate.** I'd run performance, security and data consistency tests, rehearse migration and test rollback procedures.

**Months 11–12: Cut over.** I'd use replication or change data capture where appropriate to minimize downtime, followed by a controlled traffic switch. The two-hour downtime limit must be validated through rehearsals, not assumed.

The point of no return is when the cloud environment becomes the source of truth for production writes. I'd only proceed after data validation and a tested rollback plan.

I'd discard a big-bang rewrite, premature microservices and rewriting all 400 stored procedures without evidence that it is necessary.

I'd change the plan if compatibility issues, integration dependencies or migration rehearsals showed that the 12-month target or downtime limit was at risk.

---

## Q10
*About 200-250 words.*

I would choose **SQL Server with a hybrid relational and JSON model**.

The main reason is the access pattern. 95% of requests retrieve the latest 50 events for a specific customer. SQL Server can support this efficiently with a composite index on `(CustomerId, OccurredAt DESC, EventId DESC)`.

I'd create an append-oriented Events table containing common fields such as EventId, CustomerId, EventType, OccurredAt and SchemaVersion. Type-specific attributes would be stored as JSON in an NVARCHAR(MAX) column, with validation. This avoids creating 30 different tables while keeping the data easy to query.

The nightly report can join events directly with the existing customer table, without introducing cross-database synchronization.

The trade-off is giving up some flexibility and horizontal scalability compared to a document database. I'd also need to manage JSON validation, indexing and data retention carefully.

I'd discard one table per event type and a separate Cosmos DB implementation for now. Not because Cosmos DB is unsuitable, but because it introduces additional operational complexity without a demonstrated need.

I'd validate the design with realistic load tests, including peak write throughput, storage growth, query performance and monthly cost against the €2,500 budget.

I'd reconsider Cosmos DB if SQL Server couldn't meet throughput or latency targets, or if horizontal scaling became necessary.

---

## Q11
*About 250-300 words.*

I would prioritize audit completeness because the seven-year retention requirement is mandatory, while protecting privacy, performance and cost through the design.

In ASP.NET Core, I'd implement dedicated audit middleware to capture the required request and response data using bounded streaming. I'd send audit records to a durable messaging system and archive them in encrypted object storage with restricted access and immutable seven-year retention.

A key requirement is that an API operation must not be reported as successful until its corresponding audit record is durably captured. If the messaging system or archive pipeline becomes unavailable, I'd define a controlled failure or recovery mechanism rather than silently losing records. This behavior must be agreed with the product and compliance teams.

For privacy, I'd exclude credentials, access tokens and unnecessary headers. I'd work with the privacy officer to identify which personal fields are legally required in the retained payloads and apply appropriate access controls, encryption and retention policies.

I'd discard ordinary application logging as the only audit mechanism, sampling and unprotected database storage. They cannot guarantee complete, secure retention.

The trade-off is additional infrastructure and some latency. I'd use batching, compression and asynchronous archival, then load-test realistic payload sizes at 1,200 requests per second, targeting p95 below 300 ms.

I'd revisit the design if legal review changed the retention scope or performance tests showed that the proposed approach could not meet the requirements.

---

## Q12
*About 250 words.*

I would first bring the sales director, compliance lead and product owner together to agree on the business rules. I wouldn't remove the approval step or add a checkbox to bypass it without understanding the financial and compliance risks.

My proposal would be a risk-based workflow. Orders up to 50,000 could be automatically approved when they meet agreed business rules, while orders above 50,000 must require two independent approvers. Exceptions, such as orders outside budget or with unusual conditions, would also require manual review. Compliance must validate the criteria before implementation.

With six developers and a three-week window, I'd organize the work into four areas: two developers on backend approval rules, two on the frontend workflow, one on automated testing and audit requirements, and one on integrations and notifications. I'd coordinate stakeholder decisions, review the architecture and remain involved in critical implementation and code reviews.

**Requirements:**
- Functional: configurable approval thresholds, automatic approval for eligible orders, two independent approvals above 50,000, exception handling and approval history.
- Non-functional: role-based access, segregation of duties, auditability, reliable notifications and measurable approval turnaround time.

I'd discard the checkbox approach because it bypasses controls instead of enforcing business rules. I'd also reject removing all approvals.

I'd change the proposal if compliance identified additional mandatory approval cases or business data showed that automatic approval created unacceptable financial risk.

The goal is to reduce unnecessary delays while preserving financial controls.

---

## Q13
*Write the note itself, 120-200 words.*

**Subject: Second Partner Onboarding – Release Decision**

**Recommendation: Delay onboarding by two weeks to implement automated contract tests and a pipeline quality gate.**

Our last three releases produced four integration defects, requiring approximately 120 hours of support effort. This represents a recurring operational cost and indicates that our current validation process is not providing enough protection as we add partners.

The proposed improvement requires two developers for approximately 80 hours. This is a smaller investment than the 120 support hours already spent addressing defects across the last three releases. More importantly, it reduces the risk of introducing similar issues with the second partner.

Launching on the original date would preserve the schedule but expose Operations to additional support workload, partner disruption and potential service issues. The two-week delay gives us time to validate API contracts automatically and prevent breaking changes from reaching production.

**Decision required:** I need your approval to move the onboarding date by two weeks and allocate two developers to this work.

If maintaining the original date is mandatory, I need explicit acceptance of the additional integration risk and agreement on a reduced-scope validation approach before launch.

My recommendation is to invest the two weeks now rather than continue paying the operational cost of preventable integration defects.

Please, let me know any concern.

DIEGO TRUJILLO.

---

## Q14
*About 200 words.*

I'd start by profiling the screen before making architectural changes. I'd use Angular DevTools and Chrome Performance to identify how much time is spent in change detection, rendering and the custom pipes. I'd also inspect the WebSocket handler to see whether every update triggers a full list refresh.

For the Friday release, I'd focus on low-risk improvements.

First, I'd add `trackBy` using the order ID to avoid unnecessary DOM recreation. Then I'd review the relative-time pipe to ensure it's pure and avoid recalculating values unnecessarily. I'd also make sure WebSocket updates only modify the affected orders instead of recreating the entire collection.

With two developers, I'd have one investigate profiling and WebSocket updates, while the other focuses on the template, pipe and rendering improvements. I'd coordinate the changes and review the results before merging.

I'd postpone a full migration to OnPush, virtualization or a state management library until profiling confirms they're necessary. I'd also avoid rewriting the screen just before the release.

After each change, I'd compare performance on a mid-range laptop and run regression tests.

I'd change the plan if profiling showed that DOM rendering, rather than change detection, was the main bottleneck. In that case, I'd evaluate virtual scrolling or reducing the number of rendered rows.

My priority is to fix the measured bottleneck without introducing new risks before Friday.

---

## Q15
*About 250 words.*

The main conflict is between **avoiding code duplication and reducing dependencies between services**.

The DRY principle (Don't Repeat Yourself) encourages us to avoid duplicating the same logic in multiple places. However, sharing too much code can create tight coupling, meaning that a change in one package affects several services, even when they don't need that change.

I'd start by reviewing the 120 methods to identify which are genuinely common, which belong to specific business domains, and which are creating unnecessary dependencies.

With seven developers, I'd split the work between dependency analysis, package review and regression testing. I'd coordinate the approach and prioritize changes that reduce deployment dependencies without putting the upcoming release at risk.

I'd introduce smaller, focused packages where there is a clear reason, use semantic versioning and maintain backward compatibility so each service can upgrade independently.

I'd postpone a complete restructuring until after the release in three weeks. We only have two weeks of sprint capacity, so I'd avoid introducing a large migration without enough time to validate it.

I'd deliberately accept some code duplication when two services have similar logic but different business needs. Maintaining a small amount of duplicated code can be better than forcing unrelated services to share the same dependency.

I'd change my approach if the review showed that most utilities are stable, cohesive and genuinely shared. In that case, I'd keep the common package but improve ownership, versioning and compatibility rules.

The goal is not to eliminate duplication at all costs, but to make services independently maintainable and deployable.

---

## Q16
*Write the message itself, 120-200 words.*

**Subject: Recommendation on AI Coding Assistant Adoption**

After a six-week pilot with our six developers, I would recommend continuing the use of AI coding assistants, but not making them mandatory yet.

The pilot showed some positive results: developers created 30% more pull requests, suggesting the tool helped them produce code faster. However, reviewing that code took 25% longer, two defects were caused by generated code that was not properly reviewed, and test coverage did not improve.

This tells us that producing more code does not necessarily mean delivering more value. We need to consider the time spent reviewing, fixing defects and maintaining the software, not just how much code is produced.

The vendor's promised 40% improvement has not been demonstrated by our results.

My recommendation is to allow voluntary use under clear guidelines: AI-generated code must go through the same review, testing and approval process as any other code.

I'd also propose extending the evaluation with measurable targets for delivery time, review effort, defect rates and overall quality.

**Decision requested:** Approve continued voluntary use and a further evaluation period before deciding whether wider adoption makes sense.

The goal should be to improve delivery speed without compromising software quality or increasing operational costs.
