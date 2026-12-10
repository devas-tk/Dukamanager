# 04 — API Specification

## Standards
- Base path: `/api/v1`.
- JSON request/response bodies.
- Server-side validation and authorization on every protected action.
- Consistent error envelope with stable error code, message, correlation ID and field errors where applicable.
- Pagination for collections.
- Idempotency keys for retry-prone operations.
- Never expose secrets, stack traces or raw provider credentials.

## Endpoint groups
- `/auth/*`, `/users/*`, `/roles/*`
- `/products/*`, `/categories/*`
- `/inventory/*`, `/inventory/adjustments/*`
- `/suppliers/*`, `/purchase-orders/*`, `/goods-receipts/*`
- `/sales/*`, `/sales/{id}/payments/*`, `/sales/{id}/returns/*`
- `/payments/mpesa/*`, `/webhooks/daraja/*`
- `/pos/sync/*`, `/pos/devices/*`
- `/receipts/*`, `/tax/submissions/*`
- `/cashier-shifts/*`, `/expenses/*`, `/reports/*`
- `/audit-logs/*`, `/health/*`

## Payment and Daraja rules
Payment initiation and callback handling must be separate from sale completion. Verify callback authenticity and reconcile provider transaction details before marking M-Pesa as confirmed. Enforce unique provider transaction/event identifiers. Duplicate callbacks return a safe idempotent result. Offline M-Pesa remains pending until confirmed.

## POS synchronization
A sync request includes device identity, stable client transaction ID, payload hash/version and transaction payload. The same ID and same payload returns the original result. Same ID with a different payload returns a conflict. Return explicit accepted, rejected or review-required states with stable reason codes. Do not silently modify submitted sale details.

## Receipt and tax endpoints
Receipt issuance must be server-authoritative and sequential. Offline client references are provisional only. Tax submission endpoints expose status and reconciliation; retries must be idempotent and failures visible. eTIMS-specific request contracts must be based on the confirmed KRA-approved integration route, not invented in advance.

## Returns and refunds
Return requests reference the original sale and line items. Inspection outcome and accepted quantity are explicit. Refunds reference the original sale and payment allocation. Permission checks and audit records are mandatory.

## Cashier shifts
Provide shift open, cash movement, expected-close preview, close submission and manager discrepancy review operations. The server calculates expected cash from persisted movements.

## Authorization
Owner, manager and staff permissions are enforced on the server. Cashier access is limited to permitted POS/shift operations. Refund approvals, inventory adjustments, user administration, exports and discrepancy resolution require appropriate permissions.
