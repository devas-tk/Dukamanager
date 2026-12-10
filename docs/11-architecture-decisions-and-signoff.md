# Architecture Decision Register and Owner Sign-off

**Status:** Proposed architecture baseline. This document is not evidence of owner approval or regulatory certification.

## 1. Accepted product direction

| Decision | Current direction | Status |
|---|---|---|
| Business type | General retail | Confirmed |
| Platform | Responsive web/mobile PWA | Confirmed |
| User groups | Owner/manager and staff | Confirmed |
| Launch locations | One shop location | Confirmed |
| Inventory costing | Moving weighted-average | Confirmed |
| Customer credit | Disabled at launch | Confirmed |
| Offline POS | Required | Confirmed |
| Payments | Cash and M-Pesa | Confirmed |
| Card payments | Deferred | Confirmed |
| Frontend | Next.js + TypeScript | Proposed baseline |
| Backend | ASP.NET Core Web API | Proposed baseline |
| Database | PostgreSQL + EF Core | Proposed baseline |
| Architecture | Modular monolith | Proposed baseline |
| Local environment | Docker Compose | Proposed baseline |

## 2. Important architecture decisions

### ADR-001: Modular monolith
Use a modular monolith for the first release. It keeps deployment and operational complexity manageable while preserving module boundaries for future extraction if justified.

### ADR-002: Server-authoritative business rules
The API owns pricing validation, authorization, inventory integrity, payment state, receipt allocation and financial posting. The browser is not trusted as the source of truth.

### ADR-003: Offline-first POS queue
Use a service worker and IndexedDB for the application shell and durable queued operations. Synchronization is idempotent and conflict-aware. Offline electronic payments are not considered confirmed.

### ADR-004: Moving weighted-average inventory cost
Maintain a current weighted-average cost per product/location and immutable cost snapshots on sale items. Stock ledger movements explain every quantity/value change.

### ADR-005: Payment confirmation
Cash tender is recorded through the POS workflow. M-Pesa confirmation requires trusted provider verification and reconciliation. Do not complete a sale on an unverified client claim.

### ADR-006: Audit and reversals
Preserve posted financial and inventory history. Use linked reversal, void and adjustment records instead of destructive edits.

### ADR-007: Tenant-ready data ownership
Include business scope from the beginning and location scope on operational records, even though the launch configuration has one location.

## 3. External and operational validation gates

The following must be validated before production launch; the architecture does not claim these are already approved or complete:

- Safaricom Daraja merchant onboarding, credentials, supported payment flows, callback security and reconciliation behavior.
- KRA tax obligations for the business and applicable eTIMS integration route, receipt content and submission/reconciliation requirements.
- Legal and accounting treatment of taxes, refunds, discounts, expenses and inventory valuation.
- Hosting region, data protection obligations, privacy notice, retention and access controls.
- Offline queue expiry and recovery policy, device loss handling and maximum acceptable unsynchronized duration.
- Backup and restore evidence. Current targets are daily encrypted backups, 30-day retention, RPO 24 hours and RTO 4 hours; validate with restore exercises.
- Landed-cost allocation, discount allocation, product batch/expiry needs and unit conversions.
- Refund rails and provider support for electronic refunds.

## 4. Proposed release gates

1. Requirements and architecture review completed.
2. Owner signs off the requirements, database model, API contracts and permission matrix.
3. External payment and tax integration routes are validated.
4. Threat model, backup/restore plan and offline failure scenarios are reviewed.
5. Only then begin implementation and migrations.

## 5. Sign-off record

| Area | Reviewer | Decision | Date | Notes |
|---|---|---|---|---|
| Requirements | Business owner | Pending | — | |
| System architecture | Business owner / technical reviewer | Pending | — | |
| Database specification | Business owner / technical reviewer | Pending | — | |
| API and workflows | Business owner / technical reviewer | Pending | — | |
| Roles and permissions | Business owner | Pending | — | |
| Payment integration | Technical / provider validation | Pending | — | |
| Tax and eTIMS | Qualified tax / KRA route validation | Pending | — | |
| Security, offline and recovery | Technical reviewer | Pending | — | |

**Implementation remains gated on review and explicit owner sign-off.**
