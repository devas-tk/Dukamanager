# 15 — Exact API Contracts and State Transitions (Design Draft)

**Status:** Milestone 2 API design draft. These contracts refine documents 04 and 10. They describe intended behavior and example payloads; they are not evidence that endpoints exist or are implemented. Provider-specific Daraja and KRA/eTIMS payloads are deliberately excluded until the relevant integration route is validated.

## 1. API-wide contract

### 1.1 Transport and naming
- Base path: `/api/v1`; HTTPS required outside local development.
- JSON bodies use camelCase. Resource identifiers are UUID strings.
- Timestamps are ISO 8601 UTC strings, e.g. `2026-12-11T10:30:00Z`.
- Money and quantity values are decimal strings, never JSON floating-point numbers. Currency is an ISO 4217 code; launch default is `KES`.
- API responses include a request correlation identifier. Do not expose stack traces, SQL details, secrets, password hashes or raw provider credentials.
- Authenticated requests derive business and user scope from the authenticated session. A client-supplied business ID is never trusted as authorization.
- Collection endpoints use bounded pagination. Proposed shape: `pageSize` (default 25, maximum 100) and opaque `cursor`; responses include `items` and `nextCursor`.
- Unknown JSON properties should be rejected for financial/transaction commands, or explicitly ignored only for documented forward-compatible read models. Contract version changes must be deliberate.

### 1.2 Standard response envelope
Successful resource response:
```json
{
  "data": {
    "id": "8e1a0b7e-3b4e-4a91-9e26-8b2db2b44a10"
  },
  "meta": {
    "correlationId": "6b8e3b72-7a40-4e5a-a2b5-5d3fbe8e40b0"
  }
}
```

Collection response:
```json
{
  "data": [],
  "meta": {
    "correlationId": "6b8e3b72-7a40-4e5a-a2b5-5d3fbe8e40b0",
    "nextCursor": null
  }
}
```

Error response (RFC 9457-inspired application envelope):
```json
{
  "type": "https://api.dukamanager.example/problems/validation",
  "title": "Request validation failed",
  "status": 400,
  "code": "VALIDATION_FAILED",
  "detail": "One or more fields are invalid.",
  "correlationId": "6b8e3b72-7a40-4e5a-a2b5-5d3fbe8e40b0",
  "fieldErrors": [
    { "field": "lines[0].quantity", "code": "MUST_BE_POSITIVE", "message": "Quantity must be greater than zero." }
  ]
}
```
The example host is illustrative, not a live API URL.

### 1.3 HTTP status mapping
- `200 OK`: successful read or command returning an existing/current representation.
- `201 Created`: resource created; include `Location` where applicable.
- `202 Accepted`: asynchronous operation accepted but not yet completed (e.g. M-Pesa initiation, provider refund, tax submission).
- `204 No Content`: successful operation with no response body, only where explicitly documented.
- `400 Bad Request`: malformed JSON or validation failure.
- `401 Unauthorized`: missing, invalid or expired authentication.
- `403 Forbidden`: authenticated user lacks required permission.
- `404 Not Found`: resource absent or outside caller's authorized business scope; avoid cross-tenant existence disclosure.
- `409 Conflict`: stale version, invalid state transition, stock conflict, idempotency key reused with a different payload, or duplicate business reference.
- `422 Unprocessable Content`: syntactically valid request that fails a documented business rule, where distinct from 409.
- `429 Too Many Requests`: rate limit exceeded; include retry guidance.
- `503 Service Unavailable`: temporary dependency/service unavailability; safe retry only with the same idempotency key.

## 2. Authentication and identity

### `POST /auth/login`
Request:
```json
{ "identifier": "cashier@example.test", "password": "user-supplied-secret" }
```
Success: `200`; establish the configured secure session cookie. Response body contains only the safe user and business context:
```json
{
  "data": {
    "user": { "id": "UUID", "displayName": "Shop Cashier" },
    "business": { "id": "UUID", "displayName": "Example Shop", "currencyCode": "KES" },
    "permissions": ["sales.create", "inventory.read", "shifts.manage_own"]
  }
}
```
Do not return access/refresh secrets in JSON when using an HTTP-only cookie session design. Exact cookie, CSRF and identity-recovery policies belong to the security review.

### Other authentication routes
- `POST /auth/logout`: revoke current session; `204`.
- `POST /auth/refresh`: rotate session according to the approved session policy; `200`.
- `GET /auth/me`: current safe identity, business context and permission codes; `200`.
- `POST /auth/password/change`: requires current authentication and reauthentication; sensitive security policy is defined separately.

## 3. Catalog and inventory

### Products
- `GET /products?query=&categoryId=&active=&pageSize=&cursor=`: `200` paginated product summaries.
- `POST /products`: owner/manager permission `products.create`; `201`.
- `GET /products/{productId}`: `200`.
- `PATCH /products/{productId}`: owner/manager permission `products.update`; requires `If-Match` row version or explicit `expectedVersion`; stale writes return `409 VERSION_CONFLICT`.
- Product command fields: `sku`, `barcode?`, `name`, `categoryId?`, `baseUnitId`, `reorderLevel` (decimal string), `trackBatch`, `trackExpiry`. Normal selling price is managed through the versioned pricing endpoints, not by mutating the product row.
- SKU is required and unique within the business. Barcode, if present, is unique within the business. Reorder level and all prices cannot be negative.

### Pricing and price history
- `GET /products/{productId}/prices`: returns paginated normal price versions, effective periods, status, currency, reason and audit attribution.
- `POST /products/{productId}/prices`: creates a new immediate or scheduled normal price version; requires `unitSellingPrice`, `currencyCode`, `effectiveFrom`, optional `effectiveTo`, `changeReason`, expected product/pricing version and idempotency key.
- `POST /products/{productId}/prices/{priceVersionId}/cancel`: cancels a future version that has not become effective; requires a reason. Active historical price versions cannot be deleted or rewritten.
- `GET /products/{productId}/pricing-preview`: returns the currently effective normal price and an explicitly labelled estimated margin using current product/location moving-average cost; it does not create a price or block a sale.
- Price commands are owner/manager protected and audited. Server rejects overlapping effective periods and conflicting concurrent versions.
- Promotions use a separate model and endpoint group; promotion stacking/eligibility/approval rules remain an open design gate. Promotions never overwrite normal price versions.

### Inventory reads and adjustments
- `GET /inventory/balances?productId=&pageSize=&cursor=`: returns quantity, average cost, inventory value and optional batch breakdown.
- `GET /inventory/movements?productId=&from=&to=&pageSize=&cursor=`: append-only movement history.
- `POST /inventory/adjustments`: manager permission `inventory.adjustments.request`; creates pending adjustment, not an immediate stock change.
- `POST /inventory/adjustments/{id}/approve`: distinct approval permission; approver cannot approve their own request unless a separately approved policy explicitly permits it.
- `POST /inventory/adjustments/{id}/reject`: records reason; no stock movement.
- Adjustment request: `productId`, `batchId?`, `quantityDelta` (non-zero decimal string), `reason`.
- Only posting an approved adjustment creates an inventory movement. No negative balance is allowed.

## 4. Purchasing and goods receipts

### Purchase orders
- `POST /purchase-orders`: create draft order; `201`.
- `GET /purchase-orders/{id}`: `200`.
- `POST /purchase-orders/{id}/submit`: `200`; draft to submitted.
- `POST /purchase-orders/{id}/cancel`: `200`; allowed only before any accepted receipt, otherwise review/close workflow is required.
- Purchase order line fields: `productId`, `quantity`, `unitId`, `unitCost`, `discountAmount?`.
- All amounts/quantities are decimal strings; line totals are server-calculated and never accepted as authoritative input.

### Goods receipts
- `POST /goods-receipts`: create draft receipt referencing `purchaseOrderId?`, supplier and received lines; `201`.
- `POST /goods-receipts/{id}/inspect`: record accepted/rejected quantities and inspection result; `200`.
- `POST /goods-receipts/{id}/accept`: authorized posting command; `200` or `409` if stale/invalid.
- Acceptance atomically posts accepted quantities, eligible landed-cost allocations, weighted-average cost changes and inventory movements.
- Each receipt line includes `productId`, `receivedQuantity`, `acceptedQuantity`, `rejectedQuantity`, `unitId`, `unitCost`, and optional batch/expiry data. Enforce accepted + rejected <= received.
- Landed costs are supplied as typed cost entries with category and amount. The server calculates line allocations; clients cannot submit authoritative allocation totals.

## 5. Sales and tender

### `POST /sales`
Creates a sale draft or pending-payment sale; it does not by itself assert payment or issue an official receipt.
Request example:
```json
{
  "clientOperationId": "2ccf6e14-8d54-44f5-a7ac-2f0c9aeb46cb",
  "deviceId": "e48d3a1d-5b38-4ed2-a10b-88d89b6b0b9d",
  "cashierShiftId": "6c67cc91-0d74-46bb-ae39-c5f9fbe13e3e",
  "customerId": null,
  "lines": [
    {
      "productId": "8e1a0b7e-3b4e-4a91-9e26-8b2db2b44a10",
      "quantity": "2.0000",
      "unitId": "ea",
      "unitPrice": "150.0000"
    }
  ],
  "orderDiscount": "0.0000",
  "currencyCode": "KES"
}
```
Contract notes:
- The client may send the displayed normal price version ID and displayed unit price for stale-price detection. The server resolves the effective version and any authorized promotion. A stale version/price returns an explicit conflict requiring cashier/customer resolution; the server does not silently replace it. Completed sale lines snapshot the normal price version, normal price, promotion version/discount (if any), actual charged price, tax and product/location cost version.
- The server recalculates discounts, tax, totals and COGS using the effective price version, approved promotion rules and product/location moving-average cost. Client-supplied totals, tax amounts, cost values and receipt numbers are rejected as authoritative fields.
- `clientOperationId` is stable for offline replay. `deviceId` must be an enrolled device in the authenticated business.
- Success returns `201` with sale ID, state, server-calculated totals and provisional/official receipt reference as applicable.

### Sale state model
- `draft -> pending_payment -> completed`.
- `draft -> voided` where no payment/stock posting occurred.
- `pending_payment -> voided` only after payment attempts are safely cancelled/expired and no confirmed tender remains.
- `completed -> reversed` only through an authorized linked reversal/return workflow; never by deleting or editing the completed sale.
- A sale is completed only when the required tender amount is confirmed and inventory/receipt posting succeeds atomically.

### Sale reads and void
- `GET /sales/{saleId}`: authorized sale detail.
- `POST /sales/{saleId}/void`: requires reason and permission; cannot void a completed sale as a shortcut around return/reversal rules.

### Payments
- `POST /sales/{saleId}/payments/cash`: records cash tender by an authorized cashier; request includes `amountTendered` and optional `cashReceived` representation needed to calculate change. Server returns confirmed cash tender and change due.
- `POST /sales/{saleId}/payments/mpesa`: initiates provider request; `202` with internal payment ID and state `pending`. No provider credentials or secrets are accepted from the client.
- `GET /payments/{paymentId}`: returns safe status and masked reference.
- M-Pesa status transitions: `pending -> confirmed|failed|cancelled`; a confirmed provider transaction may later have a separately recorded reversal/refund event. Do not rewrite the original confirmation.
- Daraja callback endpoint is provider-facing, not a cashier endpoint. It verifies provider authenticity, correlates amount/reference/account and deduplicates provider event IDs. Exact callback schema remains blocked on current Daraja documentation and merchant onboarding.
- A pending M-Pesa payment does not complete a sale. A callback retry with identical provider event identity returns the stored processing outcome.

## 6. Returns and refunds

- `POST /sales/{saleId}/returns`: create return request; request includes original sale line IDs, requested quantities and reason. `201`.
- `POST /returns/{returnId}/inspect`: record per-line condition and disposition (`restock`, `write_off`, `supplier_return`, `no_stock_effect`).
- `POST /returns/{returnId}/approve`: permission-controlled approval; `200`.
- `POST /returns/{returnId}/refund`: creates refund instruction linked to original payment; may return `202` while provider confirmation is pending.
- Return states: `requested -> inspected -> pending_approval -> approved|rejected`; approved returns proceed to `refund_pending` and then `completed`, or remain under review if external refund status is unresolved.
- Only accepted resaleable quantities restore saleable stock. Restored cost is the original sale cost snapshot.
- Cumulative accepted quantity is checked under transaction lock. A return cannot exceed the unreturned quantity of the original sale line.
- M-Pesa refund/reversal behavior is not finalized until the provider-supported flow is verified.

## 6A. Expired-batch inspection and disposition (DEC-015)

These endpoints are online-only. They require authenticated business/location scope, server-side permission checks and an `Idempotency-Key` on every mutating command. Client-supplied business IDs are never trusted.

- `GET /inventory/batches/{batchId}/expiry-disposition`: returns batch status, original goods receipt/line, current non-saleable quantity, prior actions, inspection state and remaining quantity eligible for disposition.
- `POST /inventory/batches/{batchId}/expiry-inspections`: manager records inspection outcome, notes and condition; creates or updates the case. Inspection does not reduce quantity or valuation. Response `201` or existing case on idempotent replay.
- `POST /expiry-disposition-cases/{caseId}/supplier-returns`: records a proposed supplier return with quantity, reason and supplier reference; status `awaiting_supplier_acceptance`. Does not reduce inventory.
- `POST /expiry-disposition-actions/{actionId}/supplier-acceptance`: records supplier acceptance reference/evidence and `supplier_accepted_quantity`, which must be positive and no greater than the proposed quantity; status `supplier_accepted`. Does not reduce inventory until dispatch. If the supplier accepts only part, the unaccepted remainder stays quarantined and requires a separate action if resubmitted.
- `POST /expiry-disposition-actions/{actionId}/dispatch`: confirms physical handover/dispatch of exactly the recorded accepted quantity, then atomically posts the negative supplier-return movement and updates quantity/value projections. One action represents one dispatch posting. Supplier credit/settlement is recorded separately if and when supported evidence exists.
- `POST /expiry-disposition-cases/{caseId}/write-offs`: creates a write-off proposal with quantity and mandatory reason; status `pending_approval`.
- `POST /expiry-disposition-actions/{actionId}/approve-write-off`: requires dedicated `inventory.expired_stock.write_off.approve` permission, records approver/time and status `approved`. Permission assignment is owner-controlled; do not assume every manager has it until the owner configures the role matrix.
- `POST /expiry-disposition-actions/{actionId}/post-write-off`: revalidates approval and remaining quantity under lock, then atomically posts the negative inventory movement, updates batch/product-location quantity and value, and creates the linked Phase 1 operational loss record.
- `POST /expiry-disposition-actions/{actionId}/reject`: records actor and reason; does not change stock. The batch remains quarantined pending a new authorized action or closure with a documented no-action outcome.

Case states: `pending_inspection -> under_review -> awaiting_supplier_decision|awaiting_action -> partially_disposed|completed|closed_no_action`. Action states: supplier return `proposed -> awaiting_supplier_acceptance -> supplier_accepted -> dispatched -> posted`; write-off `proposed -> pending_approval -> approved -> posted`. Rejection/cancellation are terminal for that action; create a new action rather than rewriting a rejected one. A posted action is immutable; corrections require a linked reversal/recovery workflow and must not silently restore expired stock to saleable status.

A batch remains non-saleable throughout inspection, supplier acceptance and write-off approval. A supplier-return movement occurs only on physical dispatch; a write-off movement occurs only on authorized posting. Partial actions preserve the remaining non-saleable quantity. These endpoints are not available through offline POS sync.

## 7. POS offline synchronization

### `POST /pos/sync`
Request:
```json
{
  "deviceId": "e48d3a1d-5b38-4ed2-a10b-88d89b6b0b9d",
  "operations": [
    {
      "clientOperationId": "2ccf6e14-8d54-44f5-a7ac-2f0c9aeb46cb",
      "operationType": "sale",
      "schemaVersion": 1,
      "payloadHash": "sha256-hex-digest",
      "createdAtClient": "2026-12-11T10:30:00Z",
      "payload": {
        "lines": [
          { "productId": "8e1a0b7e-3b4e-4a91-9e26-8b2db2b44a10", "quantity": "1.0000", "unitId": "ea", "displayedUnitPrice": "150.0000" }
        ],
        "cashTendered": "150.0000"
      }
    }
  ]
}
```
Response contains one durable result per operation:
```json
{
  "data": [
    {
      "clientOperationId": "2ccf6e14-8d54-44f5-a7ac-2f0c9aeb46cb",
      "status": "accepted",
      "serverResourceId": "8e1a0b7e-3b4e-4a91-9e26-8b2db2b44a10",
      "officialReceiptNumber": "DM-000123",
      "reasonCode": null
    }
  ],
  "meta": { "correlationId": "6b8e3b72-7a40-4e5a-a2b5-5d3fbe8e40b0" }
}
```
- Allowed result statuses: `accepted`, `review_required`, `rejected`, `retryable_failure`.
- Same business/device/operation ID and same canonical payload hash returns the original durable outcome.
- Same idempotency identity with a different payload hash returns `409 IDEMPOTENCY_KEY_REUSED`.
- Server recalculates current stock, price, permissions and business rules. A stale price, insufficient stock, revoked device or closed shift returns an explicit reason; no silent alteration.
- An offline cash sale may be accepted only under the explicitly approved offline cash policy and available local controls. This draft does not authorize offline credit or treat offline M-Pesa as confirmed.
- The 24-hour queue is a target, not a promise that every queued transaction can be accepted after 24 hours. Queue expiry, stale-price resolution and device-loss policy remain owner/security review gates.
- The client-supplied payload hash is recomputed by the server over a canonical representation; never trust the supplied hash alone.

## 8. Cashier shifts

- `POST /shifts/open`: cashier opens own shift with `openingFloat`, cash account and device; server validates no other open shift for that cashier/location.
- `GET /shifts/{id}`: own shift or manager-authorized shift.
- `POST /shifts/{id}/movements`: cash-in, cash-out, cash-drop or authorized correction with amount and mandatory reason where applicable.
- `POST /shifts/{id}/close`: submit `countedClosingCash`; server calculates expected amount and variance.
- `POST /shifts/{id}/review`: manager records review outcome and notes; does not overwrite counted or expected cash.
- Shift state: `open -> closing -> closed|under_review`. A closed shift is not edited; corrections use an audited reopen/adjustment workflow.

## 9. Users, roles and permissions

- `POST /users`, `PATCH /users/{id}`, `PUT /users/{id}/roles`: owner/manager according to the approved role matrix; owner-role assignment remains owner-controlled.
- `GET /roles`, `GET /permissions`: return allowed role and permission catalogue.
- Every command checks permission server-side and business scope. UI hiding is not authorization.
- Expired-stock inspection requires `inventory.expired_stock.inspect`; supplier-return proposal/dispatch requires the corresponding supplier-return permissions; write-off approval requires dedicated `inventory.expired_stock.write_off.approve`. The owner controls assignment of these sensitive permissions. Until explicitly configured, write-off approval is owner-only by default.
- Manager permissions previously approved include staff account creation, refund approval, stock-adjustment approval and business-wide financial report access.
- Sensitive owner-controlled changes (owner assignment, security policy, provider credentials, retention/export settings) require owner-only permissions and audit records.

## 10. Expenses and reports

- `POST /expenses`: create expense draft with category, description, amount, currency, incurred date and payment details; amount must be positive.
- `POST /expenses/{id}/approve` and `POST /expenses/{id}/pay`: separate approval/payment transitions where configured.
- `GET /reports/sales`, `/reports/inventory`, `/reports/profitability`, `/reports/cash-flow`, `/reports/shifts`: require report permissions and bounded date ranges.
- Report responses identify period, currency, generation time and calculation version. Revenue, cash received, purchases, COGS, operating expenses and cash flow remain distinct measures.
- Do not expose reports across business scope. Exports are audited and follow data-minimization rules.

## 11. Idempotency, concurrency and retries

- Mutating commands that may be retried require an `Idempotency-Key` UUID header. POS operations use `clientOperationId` plus enrolled `deviceId`.
- Persist the key, authenticated business, operation/route, canonical request hash, outcome status and response reference in the same transaction as the business effect.
- Same key + same canonical request returns the original outcome; same key + different request returns `409 IDEMPOTENCY_KEY_REUSED`.
- Provider callback idempotency is separately scoped by provider, provider account/shortcode and provider event/transaction identifier.
- Use row locks or optimistic version checks for inventory balances, receipt sequences, returnable quantities and shift state.
- Do not automatically retry non-idempotent requests. A client may retry only with the same key after network uncertainty.
- Outbox events are created in the same transaction as the state change; external publication occurs after commit and is independently retryable.

## 12. Stable application error codes

| Code | HTTP | Meaning / expected client behavior |
|---|---:|---|
| `VALIDATION_FAILED` | 400 | Show field errors; user must correct input. |
| `AUTHENTICATION_REQUIRED` | 401 | Reauthenticate. |
| `PERMISSION_DENIED` | 403 | Do not retry; explain access restriction. |
| `RESOURCE_NOT_FOUND` | 404 | Refresh authorized resource list. |
| `VERSION_CONFLICT` | 409 | Reload current resource and resolve edits. |
| `IDEMPOTENCY_KEY_REUSED` | 409 | Stop; same key was submitted with different content. |
| `INSUFFICIENT_STOCK` | 409 | Refresh stock; require explicit resolution. |
| `PRICE_CHANGED` | 409 | Display current price and require cashier confirmation. |
| `INVALID_STATE_TRANSITION` | 409 | Refresh resource; do not force transition. |
| `DUPLICATE_REFERENCE` | 409 | Choose a unique business reference. |
| `PAYMENT_PENDING` | 202 | Show pending; do not mark sale paid. |
| `PROVIDER_VERIFICATION_FAILED` | 422 | Keep payment unconfirmed; reconcile/review. |
| `RETURN_QUANTITY_EXCEEDED` | 409 | Refresh returnable quantity. |
| `DEVICE_REVOKED` | 403 | Stop sync; owner/manager device recovery process. |
| `BUSINESS_RULE_VIOLATION` | 422 | Show safe explanation and required action. |
| `RATE_LIMITED` | 429 | Retry only after server-provided delay. |
| `DEPENDENCY_UNAVAILABLE` | 503 | Retry with same idempotency key if operation is retry-safe. |

## 13. State transition reference

| Aggregate | Allowed states | Key rule |
|---|---|---|
| Sale | draft, pending_payment, completed, voided, reversed | Completed only with confirmed tender and atomic stock/receipt posting. |
| M-Pesa attempt | pending, confirmed, failed, cancelled | Only verified provider evidence confirms. |
| Goods receipt | draft, inspected, partially_accepted, accepted, rejected, cancelled | Accepted stock posts atomically. |
| Inventory adjustment | pending, approved, rejected, posted, cancelled | Approved posting creates movement; no direct balance edit. |
| Return | requested, inspected, pending_approval, approved, rejected, refund_pending, completed, cancelled | Inspection, approval and refund/stock effects remain linked. |
| Cashier shift | open, closing, closed, under_review | Closed shift is immutable except audited correction process. |
| Offline operation | received, processing, accepted, review_required, rejected, retryable_failure | Durable result and payload hash are retained for replay safety. |

## 14. Contract test requirements

- Validate all examples against generated OpenAPI schemas and JSON schema tests.
- Reject numeric JSON values for money/quantity fields where decimal strings are required.
- Verify permission and tenant isolation for every endpoint group.
- Verify all state transitions, including forbidden transitions.
- Verify idempotent replay and same-key/different-payload conflicts.
- Verify concurrent sale stock reservation, receipt acceptance, return quantity and receipt number allocation.
- Verify pending M-Pesa cannot complete a sale and duplicate provider events do not double-confirm.
- Verify offline sync returns explicit accepted/review/rejected outcomes and never silently changes prices or line details.
- Verify error codes and status mappings are stable and documented.
- Verify API logs and errors never disclose credentials, tokens, raw provider secrets or unnecessary personal data.

## 15. Open review gates

1. Final cash tender/change representation and any cash denomination rounding require owner/accounting review.
2. Offline cash-sale acceptance limits, queue expiry, stale-price policy and device-loss recovery require explicit owner/security approval.
3. Exact Daraja request/callback/refund schemas require current provider documentation and merchant onboarding.
4. eTIMS/tax request/response schemas require confirmation of applicability and approved KRA integration route.
5. Identity fields, session cookie/CSRF behavior, account recovery, audit retention and export policy require privacy/security review.
6. **Financial model:** Phase 1 source-linked operational financial activity is owner-approved and must follow document 21; Phase 2 double-entry posting is deferred and requires separate owner authorization and accountant review.
7. **Pricing and stock allocation:** normal price versioning, product/location moving-average costing, Hybrid FEFO batch selection and online expired-stock disposition (DEC-015) are approved and specified in documents 13, 15 and 17. Promotion stacking/eligibility, offline batch-selection/disposition behavior and offline stale-price acceptance remain open gates. Tax/refund rounding still requires qualified Kenya-specific validation.

**Next design package:** security/privacy threat model, offline-device trust and recovery specification, then transaction/concurrency test matrix and OpenAPI consolidation. This draft does not authorize implementation or production migrations.


## Offline synchronization operation lifecycle — DEC-030

**Owner-approved lifecycle:** `queued` → `submitting` → server validation → one of `accepted`, `pending`, `retry_wait`, `blocked`, `conflict`, `rejected` or `quarantined`, subject to the transition rules in document 24. These values describe synchronization state only; they do not replace sale, payment, refund, receipt or inventory domain states.

API contract requirements:
- Every operation carries a stable operation ID, originating device/business context, canonical payload digest and canonicalization version; final field names and uniqueness scope remain open.
- Server validates session, device status, authorization, scope, dependency and business rules before acceptance.
- An accepted response is returned only after durable commit of the authoritative transaction.
- Provide an outcome lookup by stable operation identity so a client can resolve a lost/uncertain response before retrying.
- Same identity and same content returns the original durable outcome. Same identity and different content is an integrity conflict and must not overwrite the original.
- Responses must distinguish transient/retryable failures from permanent rejection, dependency blocking, conflict and quarantine. Exact HTTP status codes and response schema remain open.
- Retries preserve original identity and content. Corrections use new linked operations.
- Synchronization acceptance must not imply M-Pesa confirmation, payment settlement or sale completion unless the relevant domain workflow independently confirms those conditions.

See [document 24](24-offline-synchronization-state-machine.md) for lifecycle, dependency, evidence and planned acceptance-test detail. This section records design requirements, not a finalized OpenAPI contract or implementation authorization.


## Dependency validation requirements — DEC-032

The owner approved explicit directed dependencies between stable operation IDs. Synchronization APIs must carry or reference dependency identities and the server must validate that each prerequisite exists, belongs to the permitted business/device/user scope, is an allowed dependency type, and has reached an outcome that permits the dependent operation. Cycles are prohibited. A dependent operation remains blocked until its prerequisite is accepted as required by the domain workflow. API responses must expose blocked/dependency status and a stable reason/reference. Exact request/response fields, error codes, dependency type enumeration and graph limits remain open. Atomic domain workflows remain server transactions, not separate queue dependencies. See document 26. No implementation is authorized.


## Approved dependency API semantics — DEC-033

The approved dependency types are `requires_accepted_operation`, `requires_domain_record` and `requires_resolution`. Atomic domain workflows are not queue dependency types. API requests may reference dependency operation identities, but the server validates permitted type, operation compatibility, business scope, authorization, prerequisite state and graph acyclicity. Responses must identify blocked dependents and a stable reason/reference. Rejected prerequisites do not automatically satisfy dependencies or release dependents; correction/cancellation requires an explicit domain workflow. Exact field names, error codes and API shapes remain open. See document 27. No implementation is authorized.

## DEC-035 — Dependency failure, cancellation and recovery

- A prerequisite failure leaves dependent operations blocked; the API must not cascade-delete or silently cancel them.
- A correction is a new operation linked to the original operation and must retain its own stable identity and idempotency scope.
- A dependent operation may proceed only after server-side revalidation confirms that its prerequisites and current domain conditions are satisfied.
- Cancellation must be an explicit command with authorization, reason/evidence as required, and an auditable outcome. It must not mutate or erase the original submitted payload.
- Submitted dependency edges are immutable in ordinary processing. Any permitted correction must be separately represented and validated.
- Exact endpoint names, request/response fields, cancellation eligibility and domain-specific revalidation rules remain open for contract design.

## DEC-036 — Cancellation eligibility and accepted-operation reversal

- Cancellation is considered only for operations not yet accepted by the server and only after eligibility, authorization and dependency-impact checks.
- An unknown submission outcome must be resolved by querying the durable server result with the original operation identity before any cancellation decision.
- Accepted operations remain immutable. Corrective actions use linked domain workflows such as returns, refunds, reversals or inventory adjustments.
- Cancellation must not cascade to dependent operations.
- Exact endpoints, states, event names, request/response fields and operation-specific correction mapping remain open.


## DEC-037 — Cancellation eligibility contract constraints

The owner approved the operation-specific eligibility direction in [Document 30](30-operation-specific-cancellation-eligibility-matrix.md). API/state design must distinguish eligible unaccepted cancellation, ineligible/unauthorized cancellation, unresolved outcome requiring durable lookup, and already-accepted operations requiring linked domain correction. Payment/refund cancellation decisions require authoritative provider-state handling. Cancellation must preserve the original operation and must not cascade to dependents. Exact state names, event names, endpoints, request/response fields and permission keys remain open; no API implementation is authorized.


## DEC-038 — Cancellation request workflow constraints

The owner approved the request-and-approval workflow in [Document 31](31-cancellation-request-and-approval-workflow.md). API design must represent request submission separately from final cancellation; a request alone never changes the operation outcome. The workflow must support status/eligibility checks, dependency-impact assessment, authorization and approval where required, immediate pre-execution revalidation, and attributable final outcomes. Changed facts stop execution and require review. Exact endpoint names, state/event names, payload fields, permission keys and approval contracts remain open; no implementation is authorized.


## DEC-039 — Request withdrawal and expiry constraints

The owner approved the withdrawal/expiry policy in [Document 32](32-cancellation-request-withdrawal-and-expiry.md). API/state design must represent request withdrawal and expiry separately from cancellation of the underlying operation. Neither action may cancel the operation or automatically alter dependent operations. New requests require fresh checks and approvals; old approvals cannot be reused. Concurrent withdrawal, expiry and execution must be serialized or otherwise made race-safe so only one durable terminal outcome wins. Exact states/events, permissions, expiry configuration and API contracts remain open.


## DEC-040 — Cancellation notification contract constraints

The owner approved the notification events and safeguards in [Document 33](33-cancellation-workflow-notifications-and-reminders.md). Notification delivery state must remain separate from cancellation request and business-operation state. Notification actions cannot approve, reject, withdraw or execute cancellation. Delivery must be idempotent and safely retryable; access is rechecked when a linked request is opened. Exact event contracts, APIs, channel selection and recipient mapping remain open.


## DEC-041 — Notification channel API constraints

The owner approved the staged channel direction in [Document 34](34-notification-channel-architecture.md): Phase 1 in-app notifications; possible Phase 2 email after validation and separate channel design; and possible Phase 3 SMS/push only if justified by observed usage. API design must keep notification state and delivery status separate from business/cancellation state, enforce current recipient authorization and business scope, and ensure channel actions cannot execute business decisions. Exact notification resources, event contracts, read/acknowledgement semantics, refresh behavior, preferences and external-channel contracts remain open. No provider integration or API implementation is authorized.
