# 06 — Development Roadmap

## Gate 0 — Architecture review and approval (current)
Review the complete architecture package as one consistent baseline:
- `README.md` and requirements, architecture, database, API, security/offline and roadmap specifications.
- Role-permission matrix (`docs/07-role-permission-matrix.md`).
- Logical ERD (`docs/08-entity-relationship-diagram.md`).
- Core data dictionary (`docs/09-data-dictionary.md`).
- API contracts and critical workflows (`docs/10-api-contracts-and-workflows.md`).
- Decision register and owner sign-off record (`docs/11-architecture-decisions-and-signoff.md`).
- Validate M-Pesa Daraja merchant onboarding, supported payment flows and callback requirements.
- Confirm KRA tax obligations, eTIMS applicability and approved integration route.
- Confirm receipt issuance rules and legally required receipt content.
- Validate offline queue expiry, device recovery and conflict procedures.
- Approve backup/recovery targets and restore-test plan.
- Resolve open data-model decisions, including landed-cost and discount allocation.
- No application implementation or production migrations before explicit owner sign-off.

## Gate 1 — Engineering foundation
Repository conventions, environments, CI, configuration/secrets, logging, health checks, database migrations and test infrastructure.

## Gate 2 — Identity and business setup
Authentication, sessions, owner/manager/staff roles, authorization policies, business settings and audit foundation.

## Gate 3 — Catalog and inventory
Products, categories, units, inventory balances/movements, weighted-average costing, adjustments and low-stock visibility.

## Gate 4 — Suppliers and purchasing
Suppliers, purchase orders, goods receipts, atomic stock receipt and average-cost updates.

## Gate 5 — POS and cash sales
Product lookup, cart, approved pricing/discount rules, cash payment, sale completion, server-issued receipts and cashier shifts.

## Gate 6 — M-Pesa
Daraja adapter, merchant onboarding, payment initiation, callback verification, idempotency, reconciliation and failure handling. Do not mark payment successful without trusted confirmation.

## Gate 7 — Offline POS
PWA caching, IndexedDB queue, device identity, 24-hour target, replay protection, synchronization outcomes, conflict review and offline testing.

## Gate 8 — Returns, refunds, tax/eTIMS and reporting
Inspection workflow, refund linkage, stock disposition, tax snapshots, eTIMS adapter based on validated integration route, receipts and financial reports.

## Gate 9 — Hardening and launch readiness
Security review, accessibility, performance, backup/restore exercises, monitoring, UAT, operational runbooks and controlled release.

## Definition of done
Requirements traced to tests; server-side permissions enforced; data changes transactional; idempotency covered; failures observable; audit records present; automated tests pass; documentation updated; restore process tested; owner accepts the workflow.

## Release caveats
The 24-hour offline queue, 30-day backup retention, RPO 24 hours and RTO 4 hours are design targets and must be verified operationally. Daraja and eTIMS production activation depends on external onboarding and current provider/KRA requirements. Architecture approval does not itself establish regulatory compliance or production readiness.
