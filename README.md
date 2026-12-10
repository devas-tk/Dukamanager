# Dukamanager

Dukamanager is a general-retail shop management system for Kenya, designed for web and mobile use by owners, managers and staff. The launch scope is one shop location, with an offline-capable point of sale.

## Confirmed product decisions
- Business type: general retail; launch footprint: one shop.
- Users: owner, manager and staff.
- Platform: responsive web/mobile application.
- Inventory costing: moving weighted-average cost.
- Customer credit sales: not supported.
- POS: supports offline operation with a 24-hour synchronization queue target.
- Payments: cash and M-Pesa; card payments deferred.
- M-Pesa integration direction: Safaricom Daraja API, subject to merchant onboarding and technical validation.
- Tax and receipts: tax-configurable design, printable/digital receipts, and eTIMS integration planned for initial production launch subject to applicable KRA requirements and approved integration route.
- Receipt numbering: sequential unique numbers (illustrative format `DM-000001`); issued numbers are never reused. Offline transactions use provisional identifiers until server acceptance assigns the official receipt number.
- Returns: inspect goods before restocking; refunds remain linked to the original sale and payment.
- Backups: daily encrypted backups, 30-day retention, monthly restore tests; targets RPO 24 hours and RTO 4 hours.
- Cashier shifts: opening float, tracked cash movements, expected/actual closing cash and discrepancy review.

## Architecture at a glance
- Frontend: Next.js, TypeScript, responsive PWA.
- Backend: ASP.NET Core Web API.
- Database: PostgreSQL with EF Core.
- Structure: modular monolith.
- Offline storage: service worker and IndexedDB durable queue.
- Local development: Docker Compose.
- External integrations: provider adapters; credentials remain server-side.

## Core financial and inventory rules
- Moving weighted-average cost is recalculated on accepted receipts.
- Historical sale cost snapshots are immutable.
- Completed sales require full confirmed payment.
- Cash may be recorded by authorized staff; M-Pesa is not confirmed until trusted provider verification succeeds.
- Offline M-Pesa records remain pending until verified online.
- Revenue, cash received, purchases, cost of goods sold and operating expenses remain distinct.
- No negative stock at launch unless explicitly reconsidered and approved.

## Documentation
1. [Requirements specification](docs/01-requirements-specification.md)
2. [System architecture](docs/02-system-architecture.md)
3. [Database specification](docs/03-database-specification.md)
4. [API specification](docs/04-api-specification.md)
5. [Security and offline POS](docs/05-security-and-offline-pos.md)
6. [Development roadmap](docs/06-development-roadmap.md)
7. [Role and permission matrix](docs/07-role-permission-matrix.md)
8. [Entity relationship diagram](docs/08-entity-relationship-diagram.md)
9. [Core data dictionary](docs/09-data-dictionary.md)
10. [API contracts and workflows](docs/10-api-contracts-and-workflows.md)
11. [Architecture decisions and sign-off](docs/11-architecture-decisions-and-signoff.md)

## Project status
The proposed architecture package is now documented across eleven specification and planning documents. Detailed review and explicit owner sign-off remain required before implementation. Provider onboarding, legal/tax applicability, the eTIMS route, and operational targets must be validated before production release.
