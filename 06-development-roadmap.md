# 6. Development Roadmap

## 6.1 Delivery rule

Do not begin application implementation until the product owner reviews
and approves the requirements, architecture, database design, API
contract, and foundational policies. This roadmap is a proposed
sequence, not authorization to start coding.

## 6.2 Architecture sign-off gates

Resolve or explicitly defer with documented owner approval: 1. M-Pesa
and card providers, credentials model, callback and reconciliation
contracts. 2. Tax treatment, receipt requirements, and eTIMS
applicability. 3. Negative-stock policy (recommended: prohibited). 4.
Offline queue age, stale-price behavior, and manual review policy. 5.
Receipt format, numbering scope, and printer expectations. 6. Backup
retention, RPO, and RTO. 7. Purchase-return and sale-return valuation
and stock disposition. 8. Cash-shift opening, closing, and variance
approval rules. 9. Required reports and precise financial definitions.

## 6.3 Proposed implementation milestones

### Milestone 0 --- Specification approval

-   Review all six documents.
-   Resolve foundational decisions.
-   Confirm scope and acceptance criteria.
-   Approve architecture and database model.

**Exit:** Written approval and a prioritized release backlog.

### Milestone 1 --- Foundation

-   Repository structure and coding standards.
-   Docker development environment.
-   ASP.NET Core API and PostgreSQL connection.
-   EF Core migrations and health checks.
-   Next.js PWA shell.
-   CI build and test pipeline.

**Exit:** Reproducible local environment and passing baseline checks.

### Milestone 2 --- Identity and business setup

-   Business profile and single shop location.
-   Authentication and session lifecycle.
-   Roles, permissions, and audit foundation.

**Exit:** Authorized users can securely access the business workspace.

### Milestone 3 --- Catalog and inventory

-   Categories, units, products, SKU/barcode search.
-   Inventory ledger and balance projection.
-   Goods receipts and weighted-average costing.
-   Adjustments and low-stock alerts.

**Exit:** Stock received and adjusted with correct valuation and
traceable movements.

### Milestone 4 --- POS and sales

-   Cart, pricing, discounts, cashier shifts.
-   Payment records and verification abstraction.
-   Atomic sale completion and receipt numbering.
-   Void and return workflows.

**Exit:** Fully paid sales update inventory and financial records
exactly once.

### Milestone 5 --- Purchasing and expenses

-   Suppliers and purchase orders.
-   Goods receipt workflow.
-   Supplier payment records.
-   Expense categories and expense posting.

**Exit:** Purchases, receipts, supplier payments, and expenses are
traceable.

### Milestone 6 --- Offline POS

-   Service worker and IndexedDB queue.
-   Device/cashier authorization policy.
-   Idempotent synchronization.
-   Conflict and stale-data handling.
-   Offline payment safeguards.

**Exit:** Offline queue replay is safe, observable, and does not
duplicate sales.

### Milestone 7 --- Reports and reconciliation

-   Sales and payment reports.
-   Inventory valuation and movement reports.
-   Gross-profit and operating-profit reports.
-   Expense and cash-flow reports.
-   Payment reconciliation.

**Exit:** Reports reconcile to underlying sales, payment, inventory, and
expense records.

### Milestone 8 --- Hardening and release

-   Security review and automated tests.
-   Performance and usability checks.
-   Backup and restore drill.
-   Deployment and monitoring.
-   User acceptance testing and operational documentation.

**Exit:** Release checklist approved and recovery procedure
demonstrated.

## 6.4 Testing strategy

-   Unit tests for domain rules, weighted-average calculations,
    rounding, and permissions.
-   Integration tests for database transactions, constraints, and
    migrations.
-   API tests for authorization, validation, and error contracts.
-   Concurrency tests for simultaneous sales and receipts.
-   Idempotency tests for repeated online/offline requests.
-   End-to-end tests for purchase-to-stock, sale-to-payment, return, and
    reporting flows.
-   Offline tests for stale catalog, duplicate replay, network
    interruption, and rejected transactions.
-   Backup restoration and deployment smoke tests.

## 6.5 Definition of done

A feature is complete only when its business rules are documented,
authorization is enforced, audit requirements are met, validation and
error states are clear, automated tests pass, database migrations are
included, API documentation is updated, and relevant operational
instructions exist.
