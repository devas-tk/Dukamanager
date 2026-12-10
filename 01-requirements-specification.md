# 1. Requirements Specification

## 1.1 Purpose

Dukamanager is a general retail shop management application. It should
give the owner reliable visibility into stock, purchases, sales, money
received and spent, and business performance. The first release targets
one physical shop in Kenya and supports desktop, tablet, and mobile
browser use.

## 1.2 Confirmed product decisions

  Decision                Agreed direction
  ----------------------- ------------------------------------
  Business type           General retail
  Platform                Web-mobile
  Intended users          Business owners/managers and staff
  Shop locations          Single location at launch
  Inventory costing       Moving weighted-average
  Customer credit sales   No
  Offline POS             Yes

The initial data model should not assume that multiple branches are
operational at launch, but should include a shop-location abstraction so
a future multi-branch release does not require a complete redesign.

## 1.3 User roles

-   **Owner:** Full business oversight, financial reports,
    configuration, user administration, and audit access.
-   **Manager:** Operational administration, products, stock,
    purchasing, expenses, and permitted reports.
-   **Cashier:** POS operations, payment recording, receipts, and
    permitted shift functions.

Permissions should be configurable and checked by the API. Hiding a
button in the frontend is not authorization.

## 1.4 Functional requirements

### Dashboard

-   Show sales totals for selectable periods.
-   Summarize payments by method and status.
-   Show expenses and cash movement.
-   Show gross profit and operating profit using clearly documented
    definitions.
-   Show inventory quantity and valuation.
-   Highlight low-stock products and recent activity.
-   Provide best-selling and slow-moving product views.

### Products and catalog

-   Create, view, update, deactivate, and search products.
-   Maintain SKU, optional barcode, name, description, category, unit,
    purchase-cost information, selling price, and reorder level.
-   Support product images and product status.
-   Prevent duplicate active SKU or barcode within the same business
    where applicable.
-   Preserve product-name and SKU snapshots on historical sale lines.

### Inventory

-   Record goods received, sales, approved returns, adjustments, damage,
    expiry, and other stock movements.
-   Display on-hand quantity and weighted-average cost.
-   Provide movement history with source, actor, timestamp, and reason.
-   Support stock counts and reconciliation.
-   Alert users when stock reaches its reorder threshold.
-   Prevent negative stock in the initial release unless a contrary
    policy is explicitly approved.

### Point of sale

-   Search by product name, SKU, or barcode.
-   Build and edit a cart before completion.
-   Apply discounts only with suitable permission and record the
    authorizing user.
-   Accept configured payment methods.
-   Require the full sale amount to be paid before a sale is completed.
-   Issue a uniquely numbered receipt.
-   Support controlled voids, refunds, and returns through auditable
    reversal workflows.
-   Associate transactions with a cashier and, where useful, a cashier
    shift.
-   Support offline checkout subject to the synchronization rules in
    document 05.

### Customers

-   Optionally record customer details for receipts and transaction
    history.
-   Do not provide customer credit accounts, credit limits, debt
    balances, or credit-sale workflows in the initial release.

### Suppliers and purchasing

-   Maintain supplier contact and account details.
-   Create purchase orders.
-   Record goods received separately from orders.
-   Record supplier invoices and payments.
-   Support purchase returns using an approved valuation policy.
-   Do not increase stock merely because a purchase order was created;
    only accepted goods receipts change stock.

### Expenses

-   Configure expense categories.
-   Record amount, date, payment method/account, reference, description,
    creator, and optional attachment.
-   Provide expense summaries and audit history.

### Finance and reporting

-   Report sales, payments, expenses, purchases, inventory valuation,
    stock movements, and cash flow separately.
-   Provide gross-profit and operating-profit views.
-   Provide payment reconciliation and cashier activity reports.
-   Clearly disclose report period, included statuses, discounts, taxes,
    and costing basis.

### Users, settings, and audit

-   Manage users, roles, and permissions.
-   Configure business details, currency, receipt settings, and
    operational preferences.
-   Record important actions in an append-only audit trail.
-   Preserve historical records when users or products are deactivated.

## 1.5 Business rules

1.  A completed sale must be fully paid; credit sales are excluded.
2.  An electronic payment is confirmed only after trusted provider
    verification or an approved reconciliation process.
3.  Cash payments may be recorded by an authorized cashier, with actor
    and shift attribution.
4.  Only accepted goods-receipt quantities increase stock.
5.  Every stock change must have a traceable inventory movement.
6.  Historical sale cost snapshots must not change when product cost
    changes later.
7.  Completed sales and posted stock movements must not be hard-deleted;
    use reversals or adjustments.
8.  Repeated offline submissions must be idempotent.
9.  Reusing an idempotency key with a different payload must be
    rejected.
10. Business-owned records must be isolated by business identifier.

## 1.6 Non-functional requirements

-   **Security:** Strong password hashing, secure sessions,
    least-privilege authorization, rate limiting, and protected secrets.
-   **Integrity:** Transactional stock and payment updates, database
    constraints, idempotency, and auditability.
-   **Reliability:** Durable offline queue, retry-safe synchronization,
    backups, and tested restoration.
-   **Performance:** Common POS searches and dashboard queries should
    remain responsive under the agreed launch workload.
-   **Usability:** Responsive layouts, clear validation, accessible
    controls, and understandable error messages.
-   **Maintainability:** Modular backend boundaries, automated tests,
    migrations, API documentation, and reproducible deployment.
-   **Observability:** Structured logs, correlation identifiers, health
    checks, and operational alerts.

## 1.7 Acceptance criteria

The release is not ready until an authorized user can create products,
receive stock, complete fully paid sales, see stock reduce correctly,
inspect weighted-average costing, record expenses, reconcile payment
records, produce core reports, and recover queued offline transactions
without duplicate processing. Security, backup restoration, and audit
tests must also pass.

## 1.8 Items requiring product-owner confirmation

-   Exact M-Pesa and card providers and their integration contracts.
-   Applicable tax treatment, receipt requirements, and eTIMS
    obligations.
-   Receipt layout, numbering, and printer support.
-   Backup retention and recovery objectives.
-   Purchase-return and sale-return valuation policies.
-   Offline queue maximum age and stale-price handling.
-   Whether stock counts require a formal approval workflow.
