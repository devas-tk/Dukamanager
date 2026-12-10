# 05 — Security and Offline POS

## Security controls
- Strong password hashing and secure session lifecycle.
- Secure, HTTP-only cookies; CSRF protection where applicable; rate limiting.
- Server-side RBAC and resource/business isolation.
- Validate all inputs and enforce transaction invariants in the backend.
- Keep Daraja/eTIMS credentials in managed server-side secrets.
- Verify provider callbacks; use idempotency and replay protection.
- Audit payment, stock, refund, receipt, tax, user and shift actions.
- Do not log secrets, full payment credentials or unnecessary personal data.

## Offline POS operating model
- PWA shell and approved product/price data are cached deliberately.
- IndexedDB stores durable queued transaction records.
- Each offline transaction has a stable unique device-scoped ID and payload hash.
- Queue expiry target: 24 hours. Expired or stale items are not silently discarded; they are surfaced for controlled resolution.
- On reconnect, synchronize automatically and show accepted, rejected or review-required outcomes.
- Server remains authoritative for stock, price, payment, permissions and official receipt numbers.

## Conflict and replay rules
- Same transaction ID + same payload: return original outcome.
- Same transaction ID + different payload: reject as conflict.
- Revalidate stock and price on synchronization.
- Do not silently change quantity, price, discount or tax.
- Preserve rejected/conflicted records for review and audit.
- Offline M-Pesa is pending until provider verification; never infer success from a client screen or customer message.

## Receipts and eTIMS
Use provisional offline references until server acceptance. Official sequential receipt numbers are allocated server-side and never reused. eTIMS integration is planned for production, subject to KRA applicability, onboarding and approved integration method. Record submission state and make failures/retries visible.

## Returns and refunds
Inspect returned items before restocking. Record accepted, damaged or rejected disposition. Link refunds to original sales/payments. Preserve original records and audit reversals.

## Backups and recovery
- Daily encrypted database backups.
- Retention target: 30 days.
- Monthly restoration test.
- RPO target: 24 hours.
- RTO target: 4 hours.
- Monitor backup completion and document restore procedures. Targets are not considered achieved until tests demonstrate them.

## Cashier shift controls
Record opening float, cash sales/refunds and authorized cash movements. Calculate expected closing cash server-side. Capture actual counted cash separately. Flag variances for manager review and audit all adjustments.
