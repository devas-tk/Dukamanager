# Architecture Decision Register and Owner Sign-off

**Status:** Architecture baseline formally approved by the owner on 11 December 2026 for detailed technical design. External validation and engineering gates remain before implementation/production. This document is not evidence of regulatory certification.

## 1. Accepted product direction

| Decision | Current direction | Status |
|---|---|---|
| Business type | General retail | Confirmed |
| Platform | Responsive web/mobile PWA | Confirmed |
| User groups | Owner/manager and staff | Confirmed |
| Launch locations | One shop location | Confirmed |
| Inventory costing | Moving weighted-average | Confirmed |
| Customer credit | Disabled at launch | Confirmed |
| Offline POS | Required; 24-hour queue target | Confirmed |
| Payments | Cash and M-Pesa | Confirmed |
| Card payments | Deferred | Confirmed |
| Frontend | Next.js + TypeScript | Proposed baseline |
| Backend | ASP.NET Core Web API | Proposed baseline |
| Database | PostgreSQL + EF Core | Proposed baseline |
| Architecture | Modular monolith | Proposed baseline |
| Local environment | Docker Compose | Proposed baseline |

## 2. Owner-approved operating decisions (11 December 2026)

The owner approved the following during the architecture review:

1. Managers may create cashier/staff accounts, approve refunds, approve stock adjustments and view business-wide financial reports. Owner-role assignment remains owner-controlled; sensitive manager actions are audited and subject to configured limits.
2. Eligible freight, delivery and handling costs are included in inventory cost and allocated proportionally by received line purchase value.
3. Cashier discounts are bounded by owner-configured limits; managers approve discounts above cashier limits. Completed sales are not edited/deleted; pre-completion voids require a reason; refunds reference the original sale.
4. Tax rates and tax-inclusive/exclusive price treatment are configurable. Tax is snapshotted per sale item; exempt/zero-rated treatment is supported where applicable. eTIMS integration is planned subject to KRA applicability and approved route.
5. M-Pesa uses the Safaricom Daraja integration direction. Provider confirmation/reconciliation, duplicate protection and distinct pending/successful/failed states are required. Cash is also supported.
6. Offline POS uses durable IndexedDB queueing, automatic synchronization, idempotency, conflict review and provisional references. Offline electronic payments remain pending until verified; official receipt numbers are assigned by the server after acceptance.
7. Security and recovery baseline: HTTPS, protected sessions, server-side RBAC, audit logging, daily encrypted backups, 30-day retention, monthly restore tests, RPO target 24 hours and RTO target 4 hours. Targets require validation.
8. Optional product batch and expiry tracking is supported.
9. Products have a base inventory unit with fixed/configured conversion factors for purchase and sale units.
10. Cash refunds and supported M-Pesa refund/reversal flows are linked to original sale/payment; electronic refunds remain pending until provider verification.
11. Customer profiles are optional; supplier records and purchase history are supported; customer credit remains disabled; collect only necessary personal data.
12. Posted financial/stock history is retained; corrections use linked reversals; inactive customer/supplier records may be archived; legal retention and privacy requirements govern retention periods; authorized exports are supported.
13. Sale prices may be tax-inclusive or tax-exclusive according to business configuration; tax and final amounts are snapshotted per line.
14. Order-level discounts are allocated proportionally by pre-discount line value, preserving original and allocated values.
15. Configurable low-stock thresholds trigger alerts and informational reorder suggestions; suggestions do not automatically create purchase orders.
16. Stocktakes compare physical counts with system balances; discrepancies require reasons and authorized approval, with full audit history.
17. Planned purchases may use purchase orders; direct purchases are also supported. Stock is added only on accepted goods receipt. Ordered, received, accepted and rejected quantities, supplier invoices and supplier settlements are tracked separately; partial deliveries are supported.

The owner also approved the routine financial reporting set: daily/weekly/monthly sales, gross and operating profit, COGS, inventory valuation, cash flow/payment summaries, expenses and supplier purchases, refunds/discounts, cashier shift reconciliation, low-stock and stock movement reports. Reports must distinguish revenue, cash received, purchases, COGS, expenses and profit.

## 3. Important architecture decisions

### ADR-001: Modular monolith
Use a modular monolith for the first release. It keeps deployment and operational complexity manageable while preserving module boundaries for future extraction if justified.

### ADR-002: Server-authoritative business rules
The API owns pricing validation, authorization, inventory integrity, payment state, receipt allocation, tax submission state and transaction integrity. The browser is not trusted as the source of truth.

### ADR-003: Offline-first POS queue
Use a service worker and IndexedDB for the application shell and durable queued operations. Synchronization is idempotent and conflict-aware. Offline electronic payments are not considered confirmed.

### ADR-004: Moving weighted-average inventory cost
Maintain a current weighted-average cost per product/location and immutable cost snapshots on sale items. Include approved eligible landed costs in accepted receipt valuation. The stock ledger explains every quantity/value change.

### ADR-005: Payment confirmation
Cash tender is recorded through the POS workflow. M-Pesa confirmation requires trusted provider verification and reconciliation. Do not complete a sale on an unverified client claim.

### ADR-006: Audit and reversals
Preserve posted financial and inventory history. Use linked reversal, void and adjustment records instead of destructive edits.

### ADR-007: Tenant-ready data ownership
Include business scope from the beginning and location scope on operational records, even though the launch configuration has one location.

## 4. External and operational validation gates

These must be validated before production launch; owner approval of the product direction does not mean the external route is already approved or technically complete:

- Safaricom Daraja merchant onboarding, credentials, supported payment/refund flows, callback security and reconciliation behavior.
- KRA tax obligations for the business, applicable eTIMS requirement, receipt content, registration and approved integration route.
- Legal/accounting treatment of taxes, refunds, discounts, expenses and inventory valuation.
- Hosting region, data protection obligations, privacy notice, retention and access controls.
- Offline queue expiry/recovery policy, device loss handling and maximum acceptable unsynchronized duration.
- Backup and restore evidence. Current targets are daily encrypted backups, 30-day retention, RPO 24 hours and RTO 4 hours; validate with restore exercises.
- Detailed rounding rules for landed-cost allocations, discounts and tax; batch-level costing and unit-conversion versioning.
- Provider-supported electronic refund/reversal process and exception handling.

## 5. Consolidated review status

- Product and operating decisions listed in Section 2: owner-approved in the review conversation.
- Logical role, workflow and data-model baselines: updated to reflect those approvals.
- Exact physical schema, API payload contracts, monetary rounding and technical acceptance tests: require engineering design before implementation.
- External legal, tax, provider and operational validations: remain production-release gates.
- Overall architecture package: awaiting explicit final owner sign-off.

## 6. Final sign-off record

| Area | Review status | Final sign-off |
|---|---|---|
| Requirements and operating rules | Reviewed; decisions recorded | Pending |
| System architecture | Reviewed baseline | Pending |
| Database logical model | Reviewed; physical design remains | Pending |
| API and workflows | Reviewed; exact contracts remain | Pending |
| Roles and permissions | Manager permissions approved | Pending |
| Payment integration direction | Daraja approved as direction; provider validation outstanding | Pending |
| Tax and eTIMS direction | Approved as architecture direction; KRA route validation outstanding | Pending |
| Security, offline and recovery | Baseline approved; technical tests outstanding | Pending |

**Formal owner decision — 11 December 2026:** The owner approved the architecture baseline and authorized progression to detailed technical design. This is conditional architecture approval, not authorization to begin application implementation or production database migrations.

**Next authorized phase:** Detailed technical design, including physical schema, exact API contracts, rounding/allocation rules, threat/privacy review, offline recovery design, and test/acceptance criteria.

**Implementation gate:** Application implementation and production migrations remain prohibited until the detailed technical design is reviewed and separately authorized by the owner. Daraja, KRA/eTIMS, legal/tax, privacy and operational validation gates remain mandatory before production release. Architecture approval does not establish regulatory compliance or production readiness.
