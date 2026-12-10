# 01 — Requirements Specification

## Product scope
Dukamanager is a general-retail management system for one shop at launch. It serves owners, managers and staff through responsive web/mobile interfaces. The POS must continue accepting eligible cash sales during temporary connectivity loss.

## Confirmed product decisions
- Market and currency: Kenya / KES.
- Roles: owner, manager and cashier/staff. Managers may create staff accounts, approve refunds and stock adjustments, and view business-wide financial reports. Owner-role assignment remains owner-controlled.
- No customer credit sales.
- Inventory valuation: moving weighted-average, including eligible landed costs allocated proportionally by accepted receipt line value.
- Payments: cash and M-Pesa; card payments deferred. Daraja is the M-Pesa integration direction, subject to onboarding and validation.
- Offline queue target: up to 24 hours; automatic synchronization when connectivity returns, with duplicate protection and conflict review.
- eTIMS: integration planned before initial production launch, subject to applicable KRA obligations and approved route.
- Receipt numbering: sequential unique server-issued numbers, e.g. `DM-000001`; never reuse an issued number. Offline transactions carry provisional IDs until accepted by the server.
- Returns: inspect goods before restocking. Refunds link to the original sale and payment; electronic refunds remain pending until provider verification.
- Backups: daily encrypted backups, 30-day retention, monthly restore tests; RPO target 24 hours and RTO target 4 hours.
- Optional product batch/expiry tracking and configurable purchase/sale units with a base inventory unit.
- Configurable tax-inclusive/exclusive pricing and item-level tax snapshots.
- Configurable low-stock thresholds, stocktaking and reasoned/approved inventory adjustments.
- Purchase orders and direct purchases supported; stock enters inventory only on accepted goods receipt.

## User roles
- Owner: full business configuration, users, reports, audit visibility and approvals.
- Manager: create cashier/staff accounts; manage daily operations; approve refunds and stock adjustments; view business-wide financial reports. Sensitive actions are audited and subject to owner-configured limits.
- Staff/cashier: permitted POS, shift and assigned routine operational tasks.

## Functional requirements

### Products and inventory
- Create and maintain products, categories, SKUs, barcodes and units.
- Each product has a base inventory unit; configured conversion factors support purchasing/selling in alternate units.
- Support optional batch numbers and expiry dates for products that need them.
- Track on-hand quantity by shop/product and by batch where batch tracking is enabled.
- Record every stock change as an attributable movement.
- Calculate moving weighted-average cost on accepted goods receipts, including eligible proportionally allocated landed costs.
- Prevent negative stock at launch.
- Preserve historical cost, unit, price, discount and tax snapshots on completed sale lines.
- Support stocktakes; variances require a reason and authorized approval.
- Support configurable minimum stock levels, alerts and informational reorder suggestions. Suggestions do not create purchase orders automatically.

### Purchasing
- Record suppliers, purchase orders, direct purchases, goods receipts and supplier payments.
- Support partial deliveries and separately track ordered, received, accepted and rejected quantities.
- Update inventory only on accepted receipt, not merely on purchase-order creation.
- Allocate eligible freight, delivery and handling costs proportionally by accepted receipt line purchase value.
- Recalculate weighted-average cost atomically when a receipt is accepted.
- Track supplier invoices and settlements separately from physical goods receipt.

### POS and sales
- Search/scan products, calculate totals and accept cash or M-Pesa.
- Cashier discounts are bounded by owner-configured limits; managers approve exceptions.
- Allocate order-level discounts proportionally by each sale line's pre-discount value.
- Configure prices as tax-inclusive or tax-exclusive; calculate and snapshot tax per item, including applicable exempt/zero-rated treatment.
- A completed sale must be fully paid with confirmed payment.
- M-Pesa remains pending until verified through the trusted integration.
- Offline sales receive unique idempotency identifiers and provisional references.
- Queue offline sales for synchronization within the 24-hour target.
- Detect duplicate submissions and stale price/stock conflicts; surface conflicts for authorized review.
- Do not silently alter a sale during synchronization.
- A sale may be voided before completion with a recorded reason. Completed sales are not edited/deleted.

### Receipts and tax
- Produce printable and digital receipts with the configured required information.
- Assign sequential official receipt numbers on server acceptance; never reuse issued numbers.
- Keep provisional offline transaction references distinct from official receipt numbers.
- Store tax category/rate and calculation snapshots used at transaction time.
- Design an eTIMS adapter and reconciliation workflow. Confirm actual tax obligations, registration status, tax treatment and integration route with KRA or a qualified tax professional before production configuration.

### Returns and refunds
- Inspect returned goods before they are accepted back into stock.
- Record accepted return quantities and condition.
- Link refund records to the original sale and original payment allocation.
- Cash refunds require authorization; supported M-Pesa refund/reversal flows require provider verification.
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
- Provide daily/weekly/monthly sales, gross and operating profit, COGS, inventory valuation, cash flow/payment summaries, expenses, supplier purchases, refunds/discounts, shift reconciliation, low-stock and stock-movement reports.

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
