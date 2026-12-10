# 06 — Development Roadmap

## Gate 0 — Architecture review and approval (current)
Review the complete architecture package as one consistent baseline:
- Requirements, architecture, database, API, security/offline and roadmap specifications.
- Role-permission matrix, logical ERD, data dictionary, API contracts and decision register.
- Owner-reviewed decisions now recorded: manager permissions; landed-cost and discount allocation; tax/pricing configuration; batch/expiry tracking; unit conversions; returns/refunds; stocktakes; low-stock alerts; supplier purchasing/receiving; reporting; security and recovery.
- Validate M-Pesa Daraja merchant onboarding, supported payment/refund flows and callback requirements.
- Confirm KRA tax obligations, eTIMS applicability and approved integration route.
- Confirm receipt issuance rules and legally required receipt content.
- Finalize detailed rounding, batch-costing, unit-conversion and offline recovery behavior.
- Validate backup/recovery targets and restore-test plan.
- Obtain explicit consolidated owner sign-off.
- No application implementation or production migrations before explicit owner sign-off.

## Gate 1 — Engineering foundation
Repository conventions, environments, CI, configuration/secrets, logging, health checks, database migrations and test infrastructure.

## Gate 2 — Identity and business setup
Authentication, sessions, owner/manager/staff roles, authorization policies, business settings and audit foundation.

## Gate 3 — Catalog and inventory
Products, categories, base/alternate units, optional batches/expiry, inventory balances/movements, weighted-average costing, stocktakes, adjustments and low-stock visibility.

## Gate 4 — Suppliers and purchasing
Suppliers, purchase orders, direct purchases, goods receipts, partial deliveries, landed-cost allocation, atomic stock receipt and average-cost updates.

## Gate 5 — POS and cash sales
Product lookup, cart, approved pricing/discount rules, tax calculation, cash payment, sale completion, server-issued receipts and cashier shifts.

## Gate 6 — M-Pesa
Daraja adapter, merchant onboarding, payment initiation, callback verification, idempotency, reconciliation, supported refund flow and failure handling. Do not mark payment successful without trusted confirmation.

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
