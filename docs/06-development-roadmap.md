# 06 — Development Roadmap

## Gate 0 — Architecture approval (current)
- Review README and all six specification documents as one consistent baseline.
- Confirm role-permission matrix, ERD/data dictionary, API contracts and high-risk sequence diagrams.
- Validate M-Pesa Daraja onboarding and callback requirements.
- Confirm KRA tax obligations, eTIMS applicability and approved integration route.
- Confirm receipt issuance rules and legal receipt content.
- Validate offline queue expiry/conflict procedures.
- Approve backup/recovery targets and test plan.
- No application implementation before owner sign-off.

## Gate 1 — Engineering foundation
Repository conventions, environments, CI, configuration/secrets, logging, health checks, database migrations and test infrastructure.

## Gate 2 — Identity and business setup
Authentication, sessions, owner/manager/staff roles, authorization policies, business settings and audit foundation.

## Gate 3 — Catalog and inventory
Products, categories, units, inventory balances/movements, weighted-average costing, adjustments and low-stock visibility.

## Gate 4 — Suppliers and purchasing
Suppliers, purchase orders, goods receipts, atomic stock receipt and average-cost updates.

## Gate 5 — POS and cash sales
Product lookup, cart, discounts/approved pricing, cash payment, sale completion, server-issued receipts and cashier shifts.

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
The 24-hour offline queue, 30-day backup retention, RPO 24 hours and RTO 4 hours are approved design targets and must be verified operationally. Daraja and eTIMS production activation depends on external onboarding and current provider/KRA requirements.
