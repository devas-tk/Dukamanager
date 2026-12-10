# 2. System Architecture

## 2.1 Architectural style

Use a **modular monolith** for the first release. This keeps deployment
and operations manageable while enforcing clear business boundaries.
Modules should communicate through application services and domain
events rather than directly manipulating each other's persistence
internals.

## 2.2 Logical architecture

``` text
Browser / installed PWA
  ├── Next.js + TypeScript UI
  ├── Service worker and cached application shell
  └── IndexedDB offline transaction queue
             |
             | HTTPS / JSON
             v
ASP.NET Core Web API
  ├── Identity and access control
  ├── Product catalog
  ├── Inventory and costing
  ├── POS and sales
  ├── Purchasing and suppliers
  ├── Payments and finance
  ├── Expenses and reporting
  ├── Audit and notifications
  └── Background processing
             |
             v
PostgreSQL
  ├── Transactional business data
  ├── Inventory ledger and balances
  ├── Payment and financial records
  ├── Audit and synchronization records
  └── Migration history

External adapters (as approved)
  ├── M-Pesa provider
  ├── Card/payment provider
  ├── Email/SMS provider
  └── Optional tax/accounting services
```

## 2.3 Technology baseline

  -----------------------------------------------------------------------
  Area                                Proposed technology
  ----------------------------------- -----------------------------------
  Frontend                            Next.js, React, TypeScript

  UI                                  Responsive component system;
                                      Tailwind CSS is suitable

  PWA                                 Web app manifest, service worker,
                                      IndexedDB

  Backend                             ASP.NET Core Web API

  Persistence                         Entity Framework Core

  Database                            PostgreSQL

  API contract                        OpenAPI

  Tests                               xUnit plus integration tests

  Local environment                   Docker and Docker Compose

  File storage                        Local development adapter;
                                      production object storage where
                                      needed
  -----------------------------------------------------------------------

Versions should be selected and pinned when implementation begins. Avoid
adding Redis or microservices unless measured requirements justify them.

## 2.4 Backend module boundaries

-   **Identity:** Login, logout, password recovery, session lifecycle.
-   **Access control:** Roles, permissions, authorization policies.
-   **Business:** Business profile, shop location, currency,
    configuration.
-   **Catalog:** Products, categories, units, barcodes, images.
-   **Inventory:** Balances, movements, receipts, adjustments,
    valuation.
-   **Sales/POS:** Cart validation, sale completion, receipts, returns.
-   **Purchasing:** Suppliers, purchase orders, goods receipts, supplier
    payments.
-   **Payments:** Payment initiation, callbacks, verification,
    reconciliation.
-   **Expenses:** Expense records and categories.
-   **Finance/reporting:** Financial transactions and reporting
    projections.
-   **Audit:** Immutable records of sensitive business actions.
-   **Notifications:** Low-stock and operational notifications.

Each module should expose application-level operations. Cross-module
workflows should be coordinated by explicit application services and
database transactions.

## 2.5 Data ownership and tenancy

The initial deployment serves one shop location. Business-owned tables
should still carry `business_id`; shop-specific stock and transactions
should carry `shop_location_id` where relevant. This establishes data
isolation and a path to future branches without exposing multi-branch
workflows in the first release.

The API must derive the active business and user permissions from the
authenticated context. It must not trust a client-supplied business
identifier as proof of access.

## 2.6 Authentication and authorization

-   Store passwords using a modern, established password-hashing
    implementation.
-   Prefer secure, HTTP-only, same-site cookies for browser sessions,
    with CSRF protection where applicable.
-   Rotate and revoke refresh/session credentials.
-   Support logout from the current session and administrative session
    revocation.
-   Apply rate limits to authentication and sensitive endpoints.
-   Authorize every protected operation on the server.
-   Use permission keys such as `products.view`, `products.manage`,
    `inventory.receive`, `inventory.adjust`, `sales.create`,
    `sales.refund`, `expenses.create`, `reports.view`, `users.manage`,
    and `settings.manage`.

## 2.7 Inventory costing

Use perpetual moving weighted-average costing. After a valid receipt:

\[ `\text{New average cost}`{=tex} =
`\frac{(Q_o \times C_o)+(Q_r \times C_r)}{Q_o+Q_r}`{=tex} \]

Where (Q_o) is existing quantity, (C_o) existing average cost, (Q_r)
received quantity, and (C_r) accepted receipt unit cost.

Example: 10 units at KSh 100 plus 10 units at KSh 120 produce 20 units
at an average cost of KSh 110. Selling 3 units records KSh 330 cost of
goods sold, subject to the agreed rounding policy.

Lock or version the inventory balance during receipt and sale posting.
Define explicit treatment for zero stock, returns, purchase returns, and
rounding before implementation. Do not silently rewrite historical sale
cost snapshots.

## 2.8 Sale completion transaction

The backend sale-completion operation should: 1. Validate cashier,
device/session, products, quantities, prices, discounts, and sale
status. 2. Lock or version-check affected inventory balances. 3. Confirm
sufficient available stock. 4. Validate that confirmed payments equal
the sale total. 5. Snapshot product details and current weighted-average
costs. 6. Insert the sale and sale lines. 7. Insert payment and
financial records. 8. Insert inventory movements and update balances. 9.
Mark the sale completed and allocate a receipt number. 10. Commit all
database changes atomically.

Any failure must roll back the complete operation.

## 2.9 Background processing

Use hosted background services for retryable tasks such as payment
reconciliation, queued notifications, offline-sync follow-up, and
low-stock alerts. Background tasks must be idempotent, observable, and
safe to retry. Do not introduce a message broker until there is a
concrete need.

## 2.10 Deployment architecture

Use Docker Compose for local development with frontend, API, and
PostgreSQL services. Production deployment must include HTTPS, managed
secrets, database migrations, health checks, structured logs, backups,
restore testing, and a documented upgrade/rollback procedure. Production
file storage should not depend on an ephemeral container filesystem.

## 2.11 Observability

-   Structured logs with request/correlation IDs.
-   Health endpoints for application readiness and database
    connectivity.
-   Audit records for financial, inventory, access, and configuration
    changes.
-   Metrics for request failures, payment verification, sync queue age,
    and background-job failures.
-   Never log passwords, session tokens, provider secrets, or full
    sensitive payment data.
