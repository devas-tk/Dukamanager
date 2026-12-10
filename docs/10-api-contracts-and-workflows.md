# API Contracts and Critical Workflows

**Status:** Proposed API baseline — request/response schemas and validation rules to be finalized during implementation planning.

## 1. API conventions

- Base path: `/api/v1`.
- JSON request and response bodies use camelCase.
- UUIDs identify resources.
- Timestamps use ISO 8601 with UTC offset/Z.
- Monetary values are decimal strings in API contracts to avoid binary floating-point ambiguity.
- Errors use a consistent problem-details shape with a stable application error code and correlation ID.
- Protected endpoints require authenticated identity, business scope and explicit permission.
- List endpoints support bounded pagination and documented filtering/sorting.
- Mutating requests accept an idempotency key where retry/replay is possible.

Example error:

```json
{
  "type": "https://example.invalid/problems/validation",
  "title": "Validation failed",
  "status": 400,
  "code": "sale.invalid_payment_total",
  "correlationId": "00000000-0000-0000-0000-000000000000",
  "errors": {
    "payments": ["Payment total must equal the amount due."]
  }
}
```

## 2. Endpoint inventory

| Module | Representative routes |
|---|---|
| Authentication | `POST /auth/login`, `POST /auth/logout`, `POST /auth/refresh`, `GET /auth/me` |
| Users and roles | `GET/POST /users`, `PATCH /users/{id}`, `GET /roles`, `PUT /users/{id}/roles` |
| Catalog | `GET/POST /products`, `GET/PATCH /products/{id}`, `GET/POST /categories` |
| Inventory | `GET /inventory/balances`, `GET /inventory/movements`, `POST /inventory/adjustments` |
| Purchasing | `GET/POST /purchase-orders`, `POST /goods-receipts` |
| Sales | `POST /sales`, `GET /sales/{id}`, `POST /sales/{id}/void` |
| Payments | `POST /sales/{id}/payments`, `GET /payments/{id}`, `POST /payments/reconciliation` |
| Returns | `POST /sales/{id}/returns`, `POST /returns/{id}/approve` |
| POS and offline | `POST /pos/sync`, `GET /pos/sync/{operationId}` |
| Shifts | `POST /shifts/open`, `POST /shifts/{id}/close`, `GET /shifts/{id}` |
| Expenses and reports | `POST /expenses`, `GET /reports/sales`, `GET /reports/inventory` |
| Receipts and tax | `GET /sales/{id}/receipt`, `GET /tax/submissions`, `POST /tax/submissions` |
| Health | `GET /health/live`, `GET /health/ready` |

## 3. Critical workflows

### Goods receipt
1. Validate the purchase order, business/location scope, product lines and accepted quantities.
2. Begin a database transaction and lock/version-check affected inventory balances.
3. Persist the goods receipt and item snapshots.
4. Recalculate moving weighted-average cost using accepted quantity and allocated eligible cost.
5. Append inventory movements and update balances.
6. Commit atomically; publish downstream notifications through an outbox after commit.

### Online cash sale
1. Validate cashier permission, open shift, product status, current price and available stock.
2. Lock/version-check inventory balances.
3. Calculate totals and required payment amount on the server.
4. Record cash tender and change according to the configured cash policy.
5. Persist sale, immutable item/cost snapshots, payment, stock movements, financial postings and receipt allocation atomically.
6. Return the completed sale and official receipt number.

### M-Pesa payment
1. Create a pending payment attempt and provider request using a unique internal reference.
2. Treat the payment as pending until an authenticated provider response/callback is verified.
3. Validate callback authenticity and correlate the provider reference and amount to the pending attempt.
4. Persist provider event ID and processing result idempotently.
5. Reconcile provider status before marking payment confirmed.
6. Complete the sale only when the required payment total is confirmed. Never trust a client assertion or screenshot as payment proof.

### Offline POS synchronization
1. Store an operation locally with a stable UUID and the price/stock context shown to the cashier.
2. On reconnection, submit queued operations with their idempotency keys.
3. Server checks whether the operation has already been processed.
4. Validate current business rules and stock; accept or return an explicit conflict.
5. Never silently rewrite a stale price or oversell stock.
6. Return the durable server result so the device can mark the operation synchronized.
7. Provisional offline identifiers are not official receipt numbers. Electronic payments remain pending until provider verification.

### Return and refund
1. Locate the original completed sale and validate remaining returnable quantities.
2. Record inspection and disposition for each returned item.
3. Require approval according to role/threshold policy.
4. Restock only accepted resaleable goods; use the original sale cost basis for the stock return.
5. Link the refund to the original payment and return; record provider confirmation for electronic refunds where supported.
6. Preserve original sale/payment records and post linked reversal entries.

### Cashier shift close
1. Stop new sales against the shift once closing begins.
2. Calculate expected cash from opening float, cash tenders, refunds and authorized cash movements.
3. Record actual counted cash and calculate variance.
4. Require explanation and manager review for configured discrepancies.
5. Persist close data and audit the action; never overwrite the original movement history.

## 4. Idempotency and concurrency

- Idempotency keys are scoped to business, device/user and operation type as appropriate.
- Repeated requests return the original durable outcome, not a second sale/payment/receipt.
- Use database transactions and row-level locking or optimistic concurrency for stock and receipt allocation.
- Use an outbox for reliable publication of events after database commit.
- Provider callbacks and offline sync requests must be safe to replay.

## 5. Contract tests

Before release, test authorization failures, cross-business access denial, duplicate idempotency keys, concurrent stock deductions, receipt sequence concurrency, provider callback replay, offline conflict behavior, partial returns, refund reconciliation and shift cash variance.
