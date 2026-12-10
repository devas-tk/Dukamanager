# 02 — System Architecture

## Architecture style
Use a modular monolith. Keep domain boundaries explicit and split services only when scale or team boundaries justify the operational cost.

## Technology baseline
- Frontend: Next.js + TypeScript responsive PWA.
- Backend: ASP.NET Core Web API.
- Persistence: PostgreSQL + EF Core.
- Local development: Docker Compose.
- Offline browser storage: service worker + IndexedDB durable queue.
- Optional Redis only if later justified by measured needs.

## Modules
Identity and access; business settings; catalog and units; inventory, batches and costing; stocktaking; suppliers and purchasing; goods receiving and landed costs; POS and sales; payments; returns/refunds; tax/eTIMS integration; cashier shifts; expenses and finance; reporting; notifications; audit; offline synchronization.

## Trust boundaries
The browser is untrusted. The server owns authorization, price validation, inventory decisions, payment status, official receipt numbering, tax submission status and transaction integrity. Provider secrets stay server-side.

## Inventory costing and stock
Moving weighted-average cost:
`new average = ((old quantity × old average cost) + (received quantity × fully landed received unit cost)) / (old quantity + received quantity)`.
Eligible freight, delivery and handling costs are allocated proportionally by accepted receipt line purchase value. Apply receipt, landed-cost allocation and average-cost update atomically. Preserve immutable cost snapshots on sale lines. Lock or version inventory balances during concurrent updates. Negative stock is prohibited at launch.
Each product has a base inventory unit. Alternate purchase/sale units use explicit conversion factors. Optional batch/expiry tracking is supported for relevant products; physical stock counts are reconciled through reasoned, approved adjustment movements.

## Purchasing
Support both purchase orders and direct purchases. Goods may be partially delivered. Record ordered, received, accepted and rejected quantities separately. Stock and weighted-average cost change only for accepted goods receipt. Supplier invoices and supplier settlements are tracked separately from goods receipt.

## Sales, discounts, tax and payments
Complete a sale only when the full amount is covered by confirmed payment records. Cash can be recorded by authorized cashier workflows. M-Pesa must be confirmed by a trusted Daraja callback/query or approved reconciliation mechanism; validate authenticity and transaction details. Use idempotency for callbacks. Offline M-Pesa remains pending until verified.
Cashier discounts are limited by owner-configured thresholds; managers approve exceptions. Order-level discounts are allocated proportionally across sale lines by pre-discount value. Tax-inclusive/exclusive price mode is configurable; preserve item-level tax snapshots and applicable exempt/zero-rated treatment.

## Offline POS
Use a durable IndexedDB queue and stable client-generated transaction IDs. Queue target is 24 hours. Synchronize automatically when connectivity returns. Server replay is idempotent. The server revalidates price, stock, permissions, payment and business rules. Conflicts enter a visible review workflow; never silently rewrite transaction facts. Provisional offline references are not official receipt numbers.

## Receipts and eTIMS
Assign sequential official receipt numbers on the server after the sale is accepted under the configured issuance workflow. Never reuse an issued number. Isolate eTIMS behind an adapter with submission state, retry, reconciliation and failure visibility. Confirm KRA applicability, onboarding and approved integration route before production launch.

## Returns and refunds
Use explicit inspection and acceptance states. Only accepted resaleable goods return to available stock. Link refunds to original sale/payment. Cash refunds require authorization; electronic refunds follow provider-supported refund/reversal flow and remain pending until verified. Preserve original transaction and cost history; record reversals rather than deleting.

## Stocktaking and alerts
Support count sessions, physical quantities, variance calculation, reason capture and approval before adjustment posting. Configurable minimum stock thresholds drive low-stock alerts and informational reorder suggestions; suggestions do not automatically create purchase orders.

## Cashier shifts
Track opening float, cash movements, expected closing cash and actual counted cash. Record discrepancy and manager review. All adjustments are permission-checked and audited.

## Background processing
Payment reconciliation, eTIMS submission/reconciliation, offline sync follow-up, low-stock alerts, notifications, backup monitoring and reporting jobs. All jobs must be retry-safe and observable.

## Deployment and recovery
HTTPS, separated environments, managed secrets, migrations, health checks, structured logs, encrypted daily backups, 30-day retention and monthly restore tests. RPO 24 hours and RTO 4 hours are targets that require validation through restore exercises.
