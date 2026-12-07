# Backend unit tests

Run from the `prueba` directory. Stop the API process before building/testing on Windows so the running executable does not lock the build output:

```bash
dotnet test tests/NorthgateCover.UnitTests/NorthgateCover.UnitTests.csproj -p:UseAppHost=false
```

Coverage includes:
- Rating by business type, minimum premium and the strict EUR 500,000 loading boundary.
- Insured-value lower and upper limits.
- Quote start-date window, quote expiry boundary and manual-review eligibility.
- Policy term end-date rules and leap-year day counts.
- Endorsement and cancellation proration, including first/last-day and invalid effective-date cases.

These are domain unit tests. They do not replace HTTP/API integration tests or Angular component tests; those are not part of the current suite.
