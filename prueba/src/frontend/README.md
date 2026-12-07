# Northgate Cover — Angular SPA

## Run locally

1. Start the ASP.NET Core API on `http://localhost:5000`:

   ```bash
   cd src/backend/NorthgateCover.Api
   dotnet run --urls http://localhost:5000
   ```

2. In another terminal, install and run the Angular 21 SPA:

   ```bash
   cd src/frontend
   npm install
   npm start
   ```

3. Open the URL printed by Angular CLI (normally `http://localhost:4200`).

The Angular dev-server proxy forwards `/api` and `/health` to `http://localhost:5000`, avoiding browser CORS during local development. If the API uses another URL/port, update `proxy.conf.json`.

## Implemented screens and flows

- Quote creation with premium and review-required status.
- Approve/reject manual review and issue an approved quote.
- Policy register with business/policy search, status filter and pagination.
- Policy details with version history and premium movements.
- Endorsement and cancellation actions, including refreshed policy/history.
- Consistent display of API Problem Details, validation details, business code and trace ID.

The SPA does not calculate authoritative premiums or maintain mock business data; all business actions and data are sent to the API.

## Notes

- The review request uses the backend's implemented contract: `{ approved: boolean, reason: string }`.
- API enums are sent as strings (for example `RetailShop`, `PendingReview`, `Active`).
- The frontend is a standalone Angular application using `HttpClient`, template-driven forms and a small typed API service.
