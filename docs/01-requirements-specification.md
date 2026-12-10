# 01 — Requirements Specification

## Product scope
Dukamanager is a general-retail management system for one shop at launch. It serves owners, managers and staff through responsive web/mobile interfaces. The POS must continue accepting eligible cash sales during temporary connectivity loss.

## Confirmed decisions
- Currency and initial market context: Kenya / KES.
- No customer credit sales.
- Inventory valuation: moving weighted-average.
- Payments at launch: cash and M-Pesa. Card is deferred.
- M-Pesa integration direction: Safaricom Daraja API, subject to merchant onboarding and validation.
- Offline queue target: up to 24 hours; transactions synchronize when connectivity returns.
- eTIMS: architecture must support integration; integration is planned before initial production launch, subject to the business's KRA obligations and the applicable approved route.
- Receipt numbering: sequential unique server-issued numbers, e.g. `DM-000001`; never reuse an issued number. Offline transactions carry provisional IDs until accepted by the server.
- Returns: inspect returned goods before restocking. Refunds link to the original sale and payment.
- Cashier shifts: opening float, tracked cash movements, expected/actual close and discrepancy review.
- Backups: daily encrypted backups, 30-day retention, monthly restore tests; RPO target 24 hours and RTO target 4 hours.

## User roles
- Owner: full business configuration, users, reports, audit visibility and approvals.
- Manager: operational oversight, inventory/purchases, refunds/adjustments and shift discrepancy review according to permissions.
- Staff/cashier: permitted POS, shift and routine operational tasks.

## Functional requirements
### Products and inventory
- Create and maintain products, categories, units, SKUs and barcodes.
- Track on-hand quantity by shop and product.
- Record every stock change as an attributable movement.
- Calculate moving weighted-average cost on accepted goods receipts.
- Prevent negative stock at launch.
- Preserve historical cost snapshots on completed sale lines.

### Purchasing
- Record suppliers, purchase orders, goods receipts and supplier payments.
- Update inventory only on accepted receipt, not merely on purchase-order creation.
- Recalculate weighted-average cost atomically when a receipt is accepted.

### POS and sales
- Search/scan products, calculate totals and accept cash or M-Pesa.
- A completed sale must be fully paid with confirmed payment.
- M-Pesa remains pending until verified through the trusted integration.
- Offline sales receive unique idempotency identifiers and provisional references.
- Queue offline sales for synchronization within the 24-hour target.
- Detect duplicate submissions and stale price/stock conflicts; surface conflicts for authorized review.
- Do not silently alter a sale during synchronization.

### Receipts and tax
- Produce printable and digital receipts.
- Assign sequential official receipt numbers on server acceptance; never reuse issued numbers.
- Keep provisional offline transaction references distinct from official receipt numbers.
- Store tax category/rate snapshots used at transaction time.
- Design an eTIMS adapter and reconciliation workflow. Confirm actual tax obligations, registration status, tax treatment and integration route with KRA or a qualified tax professional before production configuration.

### Returns and refunds
- Inspect returned goods before they are accepted back into stock.
- Record accepted return quantities and condition.
- Link refund records to the original sale and original payment allocation.
- Restore inventory using the original sale's recorded cost for accepted resaleable goods, with explicit handling for damaged/non-resaleable goods.
- Never delete the original sale, receipt or refund history.

### Cashier shifts
- Record opening cash float.
- Track cash sales, cash refunds and authorized cash movements.
- Calculate expected closing cash.
- Require actual closing cash entry.
- Flag discrepancies for manager review.
- Audit shift opening, closing and adjustments.

### Finance and reporting
- Distinguish sales revenue, cash received, M-Pesa received, purchases, COGS and operating expenses.
- Unsold inventory remains an asset; purchases are not automatically treated as COGS.
- Gross profit = net sales − COGS.
- Operating profit = gross profit − operating expenses.
- Provide sales, inventory, payment, shift, expense and profitability reports.

## Offline acceptance rules
- Offline queue target is 24 hours, not a guarantee that every queued transaction will be accepted.
- Each transaction has a stable unique ID.
- Same ID + same payload returns the original result; same ID + different payload is rejected.
- Offline electronic payments cannot be treated as confirmed before provider verification.
- Conflicts are visible and auditable; no silent stock, price or payment changes.

## Non-functional requirements
Security by default, business-data isolation, auditability, accessible responsive UI, reliable synchronization, observable integrations, tested backups and recoverable deployment.

## Acceptance criteria
- Duplicate offline replay never creates a second sale.
- An M-Pesa sale cannot complete before trusted confirmation.
- Receipt numbers are unique and never reused.
- A returned item is not restocked before inspection/acceptance.
- Refunds retain a link to the original sale and payment.
- Shift discrepancies are visible to authorized managers.
- Restore drills demonstrate the stated RPO/RTO targets before those targets are treated as achieved.
