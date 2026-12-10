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
Identity and access; business settings; catalog; inventory and costing; suppliers and purchasing; goods receiving; POS and sales; payments; returns/refunds; tax/eTIMS integration; cashier shifts; expenses and finance; reporting; notifications; audit; offline synchronization.

## Trust boundaries
The browser is untrusted. The server owns authorization, price validation, inventory decisions, payment status, official receipt numbering, tax submission status and transaction integrity. Provider secrets stay server-side.

## Inventory costing
Moving weighted-average cost:
`new average = ((old quantity × old average cost) + (received quantity × received unit cost)) / (old quantity + received quantity)`.
Apply receipt and average-cost update atomically. Preserve immutable cost snapshots on sale lines. Lock or version inventory balances during concurrent updates. Negative stock is prohibited at launch.

## Sales and payments
Complete a sale only when the full amount is covered by confirmed payment records. Cash can be recorded by authorized cashier workflows. M-Pesa must be confirmed by a trusted Daraja callback/query or approved reconciliation mechanism; validate authenticity and transaction details. Use idempotency for callbacks. Offline M-Pesa remains pending until verified.

## Offline POS
Use a durable IndexedDB queue and stable client-generated transaction IDs. Queue target is 24 hours. Synchronize automatically when connectivity returns. Server replay is idempotent. The server revalidates price, stock, permissions, payment and business rules. Conflicts enter a visible review workflow; never silently rewrite transaction facts. Provisional offline references are not official receipt numbers.

## Receipts and eTIMS
Assign sequential official receipt numbers on the server after the sale is accepted under the configured issuance workflow. Never reuse an issued number. Isolate eTIMS behind an adapter with submission state, retry, reconciliation and failure visibility. Confirm KRA applicability, onboarding and approved integration route before production launch.

## Returns and refunds
Use explicit inspection and acceptance states. Only accepted resaleable goods return to available stock. Link refunds to original sale/payment. Preserve original transaction and cost history; record reversals rather than deleting.

## Cashier shifts
Track opening float, cash movements, expected closing cash and actual counted cash. Record discrepancy and manager review. All adjustments are permission-checked and audited.

## Background processing
Payment reconciliation, eTIMS submission/reconciliation, offline sync follow-up, low-stock alerts, notifications, backup monitoring and reporting jobs. All jobs must be retry-safe and observable.

## Deployment and recovery
HTTPS, separated environments, managed secrets, migrations, health checks, structured logs, encrypted daily backups, 30-day retention and monthly restore tests. RPO 24 hours and RTO 4 hours are targets that require validation through restore exercises.
