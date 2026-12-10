# 4. API Specification

## 4.1 API conventions

-   Base path: `/api/v1`.
-   Transport: HTTPS in deployed environments.
-   Request and response bodies: JSON.
-   IDs: UUID.
-   Dates: ISO 8601 timestamps in UTC.
-   Money: decimal values with documented currency and precision; avoid
    binary floating-point arithmetic.
-   Use consistent validation and error response formats.
-   Support pagination, filtering, and stable sorting for collection
    endpoints.
-   Use idempotency keys for sale creation and other retry-sensitive
    operations.

## 4.2 Authentication and users

  -------------------------------------------------------------------------
  Method                  Endpoint                  Purpose
  ----------------------- ------------------------- -----------------------
  POST                    `/auth/login`             Authenticate user

  POST                    `/auth/logout`            Revoke current session

  POST                    `/auth/refresh`           Rotate session/refresh
                                                    credential if
                                                    applicable

  POST                    `/auth/password/forgot`   Start password recovery

  POST                    `/auth/password/reset`    Complete password
                                                    recovery

  GET                     `/users`                  List authorized users

  POST                    `/users`                  Create user

  PATCH                   `/users/{id}`             Update user

  GET                     `/roles`                  List roles and
                                                    permissions

  PUT                     `/users/{id}/roles`       Assign roles
  -------------------------------------------------------------------------

## 4.3 Catalog

  Method     Endpoint                      Purpose
  ---------- ----------------------------- --------------------------
  GET        `/products`                   Search and list products
  POST       `/products`                   Create product
  GET        `/products/{id}`              Get product
  PATCH      `/products/{id}`              Update product
  POST       `/products/{id}/deactivate`   Deactivate product
  GET/POST   `/categories`                 List/create categories
  GET        `/units`                      List units of measure

## 4.4 Inventory and purchasing

  Method     Endpoint                             Purpose
  ---------- ------------------------------------ -----------------------------
  GET        `/inventory/balances`                Current stock and valuation
  GET        `/inventory/movements`               Stock ledger search
  POST       `/inventory/adjustments`             Create adjustment request
  POST       `/inventory/adjustments/{id}/post`   Approve/post adjustment
  GET/POST   `/suppliers`                         List/create suppliers
  GET/POST   `/purchase-orders`                   List/create orders
  POST       `/goods-receipts`                    Record received goods
  GET        `/goods-receipts/{id}`               Inspect receipt

## 4.5 Sales, POS, and payments

  -------------------------------------------------------------------------
  Method                  Endpoint                  Purpose
  ----------------------- ------------------------- -----------------------
  POST                    `/sales`                  Create/complete an
                                                    online sale using the
                                                    approved workflow

  GET                     `/sales`                  Search sales

  GET                     `/sales/{id}`             Sale details and
                                                    receipt data

  POST                    `/sales/{id}/void`        Authorized
                                                    void/reversal

  POST                    `/sales/{id}/returns`     Start a return

  POST                    `/payments`               Initiate or record a
                                                    payment

  POST                    `/payments/{id}/verify`   Verify payment through
                                                    trusted provider
                                                    adapter

  POST                    `/pos/sync`               Submit queued offline
                                                    transactions

  GET                     `/pos/bootstrap`          Retrieve authorized
                                                    offline
                                                    catalog/configuration
                                                    snapshot
  -------------------------------------------------------------------------

## 4.6 Expenses and reports

  -----------------------------------------------------------------------------------
  Method                  Endpoint                            Purpose
  ----------------------- ----------------------------------- -----------------------
  GET/POST                `/expenses`                         List/create expenses

  GET/PATCH               `/expenses/{id}`                    Read/update permitted
                                                              unposted expense

  GET                     `/reports/sales`                    Sales report

  GET                     `/reports/profit`                   Profit and COGS report

  GET                     `/reports/inventory`                Inventory valuation and
                                                              movement

  GET                     `/reports/expenses`                 Expense report

  GET                     `/reports/cash-flow`                Cash inflow/outflow

  GET                     `/reports/payment-reconciliation`   Payment reconciliation
  -----------------------------------------------------------------------------------

## 4.7 Error handling

Use a consistent problem-details response with: - machine-readable error
code, - human-readable message, - request/correlation ID, - field
validation errors where relevant, - retryability indicator where safe.

Do not expose stack traces, SQL details, secrets, or internal provider
credentials to clients.

## 4.8 Authorization

Every endpoint must enforce server-side permission checks and business
isolation. Example permissions include `products.view`,
`products.manage`, `inventory.view`, `inventory.receive`,
`inventory.adjust`, `sales.create`, `sales.refund`, `expenses.create`,
`reports.view`, `users.manage`, and `settings.manage`.

## 4.9 Versioning and compatibility

Keep the `/api/v1` contract stable within the first release. Introduce a
new API version for breaking changes. Offline clients must declare their
client schema/version so the server can reject unsupported payloads
safely and return a clear upgrade requirement.
