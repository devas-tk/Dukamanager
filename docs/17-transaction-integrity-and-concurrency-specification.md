# 17 — Transaction Integrity and Concurrency Specification (Design Draft)

**Status:** Milestone 2.5 engineering design draft. This document defines proposed consistency, locking, retry and recovery rules across documents 10, 13, 14 and 15. It is not an implementation migration, a selected accounting-ledger design or authorization to deploy production changes.

## 1. Consistency principles

1. PostgreSQL is the authoritative source for posted business state.
2. A business operation either commits all required database effects or commits none.
3. Every stock change has a source document and an append-only inventory movement.
4. Posted sales, payments, receipts, refunds, stock movements and audit history are not silently edited or deleted.
5. A retry must not create a second business effect.
6. Concurrent commands must not oversell stock, over-return a sale line, double-allocate a receipt number or inconsistently close a shift.
7. External calls are not part of a database transaction. Persist intent first, call the provider outside the transaction, then persist verified results.
8. Browser state, client timestamps, totals, stock and payment claims are never authoritative.

## 2. Transaction boundary catalogue

| Command | Atomic database effects |
|---|---|
| Complete cash sale | Sale state, sale-line snapshots, confirmed cash tender, stock balance changes, inventory movements, official receipt allocation, idempotency outcome, audit record and outbox events. |
| Initiate M-Pesa | Payment attempt and provider-request intent, idempotency outcome and durable worker/outbox record. Sale remains pending; initiation alone does not complete sale or decrement stock. |
| Confirm M-Pesa | Verified provider event, payment confirmation, sale completion effects when fully funded, stock movements and receipt allocation as applicable, idempotency outcome and outbox event. |
| Accept goods receipt | Receipt state, accepted quantities, landed-cost allocations, weighted-average balance updates, inventory movements, idempotency outcome, audit record and outbox events. |
| Post inventory adjustment | Approval state, balance update, inventory movement, idempotency outcome and audit record. |
| Approve return / restock | Return approval, accepted disposition, stock restoration at original cost snapshot, inventory movement and audit record. |
| Process refund | Refund instruction/status linked to original payment; external confirmation is recorded separately. Accepted local state changes and their source-linked operational financial activity record commit atomically where both are local writes. No double-entry journal posting occurs in Phase 1. |
| Close cashier shift | Closing state, expected-cash snapshot, counted cash, variance and audit record. |
| Offline sync operation | Durable operation identity/hash and outcome in the same transaction as any accepted business effect. |

This table defines logical atomicity. In Phase 1, the relevant financial effect is a source-linked operational financial activity record as specified in document 21. Double-entry journal rows are deferred to Phase 2.

## 3. PostgreSQL transaction and isolation strategy

### Baseline
- Use explicit EF Core database transactions for multi-record commands.
- Use PostgreSQL constraints as the final invariant enforcement layer; application validation alone is insufficient.
- Proposed default: READ COMMITTED with explicit row locks and constraints for known aggregates. Use stronger isolation only where a documented invariant cannot be safely enforced with locks and constraints.
- Treat serialization failures, deadlocks and transient connection loss as retryable only when the command is idempotent and the outcome is known or can be safely recovered.
- Keep transactions short. Do not make HTTP calls to Daraja, KRA, email or other external services while holding database locks.
- Use UTC timestamps and database-authoritative posting times; client timestamps are informational only.
- Every transaction must be scoped to the authenticated business and location and must re-check permissions at command execution.

### Locking pattern
- Lock affected rows with SELECT FOR UPDATE before computing and applying stock, returnable quantity, shift or receipt-sequence changes.
- For a new inventory balance row, use a unique scoped key plus an insert-on-conflict/re-read pattern so concurrent first-time receipts cannot create duplicate balances.
- Where one command touches multiple products/batches, acquire locks in deterministic order: business, location, product UUID, batch UUID.
- After acquiring locks, re-read authoritative values and validate the command again.
- Use row-version/ETag checks for mutable master data. A stale version returns a conflict; never overwrite a newer edit silently.
- Do not rely on an in-memory mutex or a single API instance for correctness; multiple application instances must remain safe.

### Retry policy
- Retry only recognized transient database failures, with bounded attempts and backoff.
- Re-run the complete command transaction from the beginning after a confirmed rollback.
- Do not retry validation, permission, stock, state-transition or idempotency conflicts.
- If connection loss occurs during commit and the client cannot know whether commit succeeded, resolve by querying the durable idempotency record using the same key before attempting any new command.
- Exhausted retries return a retryable error with correlation ID; the client reuses the same idempotency key.

## 4. Inventory concurrency and no-negative-stock guarantee

For each sale:
1. Validate business/location scope and product/unit status.
2. Resolve the applicable stock pool and conversion snapshot.
3. Lock applicable inventory balance rows in deterministic order.
4. Re-read quantity and validate sufficient available stock.
5. Compute base-unit quantity and immutable cost snapshot.
6. Apply decrement and append the corresponding inventory movement in the same transaction.
7. Enforce a database constraint that posted on-hand quantity cannot be negative.
8. Commit sale and all associated effects atomically.

For simultaneous sales competing for the last units, only a transaction that can satisfy the locked/current balance may commit. A losing transaction receives an explicit insufficient-stock conflict. Do not allow a negative balance and repair it later.

For goods receipt:
- Lock the same stock pool before calculating weighted-average cost.
- Re-read quantity and inventory value after lock acquisition.
- Add only accepted base quantity and accepted fully allocated cost.
- Update balance and append receipt movement atomically.
- Supplier invoice payment does not change stock quantity or average cost.

For stocktake/adjustment:
- Preserve the count snapshot and variance.
- Approval and posting must verify the balance version or reconcile the approved delta against the latest balance under lock.
- Do not replace a current balance with a stale count result without a documented adjustment calculation and approval.

## 5. Approved costing pool, batch traceability and price concurrency

The owner approved one moving weighted-average valuation pool per product/location, with batch quantity/expiry traceability separate from valuation (DEC-002).

- Lock the single `inventory_balances` row for the business/location/product before receipt, sale, return or value adjustment calculations.
- Maintain batch quantities in separate quantity-only `inventory_batch_balances` rows. Batch rows do not hold independent average costs.
- Where a movement references a batch, update the batch quantity projection and the product/location valuation projection in the same transaction.
- Validate that batch quantities plus the explicitly recorded unbatched quantity reconcile to the product/location total; do not silently create or discard either quantity class.
- Sale COGS uses the product/location average snapshot at posting. Physical sale allocation follows Hybrid FEFO: lock and re-read eligible batch balances, allocate earliest-expiring eligible batches first, then later-expiring batches as needed; use oldest-received-first for products without expiry dates. Exclude batches whose expiry date is on or before the business-local sale date, and exclude quarantined, damaged and otherwise non-saleable stock. Authorized overrides require a reason and explicit selected allocation, and must pass the same eligibility and non-negative-stock checks. Batch allocation and the product/location quantity/valuation projection commit atomically. FEFO affects physical traceability, not the shared moving-average COGS calculation.

### Expiry disposition posting
- Expiry detection/quarantine is a status/eligibility change only; it does not decrement on-hand quantity or inventory value.
- Inspection, supplier acceptance and write-off approval do not post inventory movements.
- For supplier returns, lock the product/location valuation row, batch quantity row and disposition action; verify supplier acceptance evidence, physical dispatch confirmation and remaining disposition quantity. Then atomically append one negative supplier-return movement and update both quantity projections. Supplier credit is not recognized solely because the supplier accepted the return.
- For write-offs, lock the same rows; revalidate dedicated approval, mandatory reason, batch non-saleable status and remaining quantity. Atomically append one negative expiry-write-off movement, update batch and product/location quantity/value projections, and create one linked Phase 1 operational loss record with stable source identity. No Phase 2 journal is created.
- Use the product/location moving-average cost snapshot at posting for the inventory value reduction; retain the original receipt cost snapshots unchanged. The operational loss amount must reconcile to the posted inventory value reduction under the approved calculation/rounding rules.
- Case/action state, movement, balance projections, operational financial source record, audit event and outbox event commit in one database transaction. External notification publication occurs after commit.
- Replays with the same idempotency key return the original result. Concurrent actions lock and re-read remaining batch quantity; combined posted quantities cannot exceed available quantity. A failed transaction leaves no partial movement, quantity update, loss record or posted state.

### Price-version concurrency
- Serialize normal price creation per business/location/product using a database-backed lock or equivalent concurrency-safe mechanism.
- Under that lock, validate that the proposed effective period does not overlap another normal price version.
- Use idempotency keys and expected version checks; concurrent conflicting price changes return a conflict rather than creating ambiguous current prices.
- Sale completion resolves the effective price version on the server and snapshots its ID/version and price with the completed sale.
- A stale client-displayed price/version produces an explicit conflict. Never silently reprice an in-progress or replayed offline sale.
- Price history and accepted goods-receipt cost history are append-only; corrections use explicit audited state transitions, not updates to historical amounts.

## 6. Receipt numbering concurrency

- Allocate official receipt numbers only on the server as part of the accepted sale-completion transaction.
- Serialize allocation per business/receipt series using a locked sequence row or equivalent database-safe mechanism.
- Never accept an official receipt number from the browser.
- A committed/issued receipt number is immutable and never reused.
- Gaps are permitted and must be explainable; do not renumber later receipts to fill a gap.
- If a transaction rolls back before the receipt is committed/issued, that number was not issued. If a number has been committed and exposed, preserve its audit trail even if the sale is later reversed.
- Offline receipt references remain provisional and do not consume the official sequence until server acceptance.
- Test concurrent issuance across multiple API instances and transaction rollback behavior.
- Statutory numbering, cancellation and reprint rules remain subject to validation against the approved Kenya tax/eTIMS route.

## 7. Idempotency and durable command outcomes

For each retryable command, persist authenticated business scope, actor/device scope where relevant, operation/route, idempotency key or client operation ID, canonical request hash and schema version, processing status, final result reference, timestamps and correlation ID.

Rules:
- Enforce a unique database constraint over the documented idempotency scope.
- Create the idempotency record and business effects in the same transaction wherever the command is synchronous.
- Same key and same canonical request returns the original durable outcome.
- Same key and different canonical request returns a conflict and must not execute.
- For long-running provider workflows, persist a pending command outcome and process it through a durable worker; status queries return persisted state.
- Do not treat an HTTP timeout as proof that a command failed.
- Idempotency retention must cover the supported retry/replay window and applicable audit needs; exact retention remains a review gate.

## 8. Payment and provider event consistency

- Create a pending internal payment attempt before initiating an external provider request.
- Persist an outbox/provider-request intent in the same transaction; a worker performs the external call after commit.
- Store provider event identity and payload digest; verify authenticity and correlate merchant/account, amount, currency, reference and expected payment attempt before confirmation.
- Enforce uniqueness for provider event/transaction identifiers in the relevant provider-account scope.
- A duplicate verified callback returns the original outcome and cannot confirm twice or create duplicate tender.
- An invalid, unmatched or amount-mismatched callback is quarantined/reviewed and does not confirm payment.
- A pending M-Pesa attempt never completes the sale.
- Provider timeout is an unknown outcome. Reconcile/query using a supported provider mechanism before initiating a second charge.
- Provider refund/reversal requests use a separate durable state machine and idempotency identity; do not overwrite original payment confirmation.
- Exact Daraja callback verification and reconciliation mechanics remain subject to provider documentation and merchant onboarding.

## 9. Returns, refunds and shift concurrency

### Returns
- Lock the original sale line or dedicated returnable-quantity aggregate before checking cumulative accepted return quantity.
- Compute remaining returnable quantity from posted original quantity minus previously accepted returns.
- Reject a concurrent return that would exceed remaining quantity.
- Restock accepted resaleable quantity using the original sale cost snapshot and append a linked movement atomically.
- Damaged/write-off/no-stock-effect disposition must not increase saleable stock.
- Refund execution is separately linked to original tender and follows provider confirmation where electronic.

### Cashier shifts
- Lock the shift row before accepting cash movements or closing.
- Reject new shift movements once closing begins, except a separately authorized correction workflow.
- Calculate expected cash from persisted movements while the shift is locked.
- Persist counted amount, expected amount and variance as distinct values.
- A second close request returns the original close result or a state conflict; it cannot create a second close.
- Manager review records an additional decision and cannot overwrite the original count.

## 10. Transactional outbox and background work

- Insert outbox events in the same database transaction as the business state change they describe.
- Publish only after commit. Consumers must be idempotent because delivery can be repeated.
- Claim pending outbox rows with database-safe locking (for example, skip-locked claiming) and a bounded lease.
- A worker crash after publish but before marking published can cause redelivery; consumers must deduplicate by stable event ID.
- Record attempt count, next availability, last safe error code and dead-letter status. Do not store secrets or sensitive provider payloads in error fields.
- Dead-lettering must be visible and recoverable through an authorized operational procedure; never silently discard events.
- Worker processing must be bounded, observable and safe across multiple worker instances.
- External side effects use durable intent, idempotency and reconciliation rather than a database transaction held open across the network.

## 11. Failure and recovery matrix

| Failure point | Required behavior |
|---|---|
| Before transaction begins | No business effect; client may retry with same key. |
| During validation | No business effect; return stable validation/business error. |
| During transaction before commit | Roll back all database effects; same key may safely retry. |
| Commit succeeds but response is lost | Client retries same key; server returns original committed outcome. |
| Database deadlock/serialization abort | Retry complete transaction within bounded policy and same idempotency identity. |
| Provider request times out | Keep payment/provider operation pending or unknown; reconcile before another charge. |
| Provider callback repeats | Return stored event outcome; no duplicate tender or sale completion. |
| Outbox publish succeeds but acknowledgement persistence fails | Event may be delivered again; consumer deduplicates by event ID. |
| Device disconnects during sync | Query/replay same operation ID and payload; never create a new sale identity. |
| Process crashes during receipt acceptance | Transaction commits wholly or rolls back wholly; no partial inventory posting. |

## 12. Observability and operational safeguards

For each command record correlation ID, operation type, aggregate/resource IDs, outcome, elapsed time and safe error code. Avoid logging personal data, tokens, payment secrets or full provider payloads.

Monitor deadlocks, lock wait and transaction duration; stock conflict rates; idempotency replay and payload mismatch counts; provider pending duration and reconciliation backlog; outbox oldest-pending age, retries and dead-letter count; receipt allocation conflicts and unexplained gaps; offline sync backlog and conflicts; failed shift closes and return-quantity conflicts.

Alert thresholds and operational ownership are to be set during deployment design.

## 13. Required concurrency and fault-injection tests

1. Two concurrent sales for the last available unit: exactly one succeeds.
2. Concurrent receipts for the same product/location, including different batches: accepted quantities and the single weighted-average pool reconcile correctly.
3. Concurrent price changes for the same product/location: no overlapping effective normal prices can commit.
4. Concurrent first receipts for a product with no balance row: exactly one scoped valuation balance row exists.
5. Concurrent sale and receipt: final quantity/value equals a valid serial business outcome and never becomes negative.
6. Concurrent returns against the same original line: accepted total never exceeds sold quantity.
7. Concurrent receipt-number allocation: every committed receipt number is unique within its series.
8. Rollback during sale: no orphan payment, movement, receipt or outbox event.
9. Lost response after commit: same idempotency key returns original sale without duplication.
10. Same key with altered payload: conflict and no second effect.
11. Duplicate provider callback: one provider event outcome and one payment confirmation.
12. Provider timeout: no blind duplicate charge; reconciliation remains available.
13. Worker crash after event publish: redelivery is harmless to idempotent consumer.
14. Concurrent shift movement and close: movement is either included before close or rejected after closing begins.
15. Concurrent stocktake approval and sale: stale count cannot overwrite a newer stock movement.
16. Multi-instance execution: correctness does not depend on process-local locks.
17. Tenant isolation: cross-business identifiers cannot be used to lock or mutate another business's rows.
18. Expiry quarantine: expiry processing changes eligibility/status but leaves on-hand quantity and valuation unchanged.
19. Supplier return: no stock decrement before supplier acceptance and physical dispatch; duplicate dispatch replay creates exactly one movement.
20. Write-off: approval is mandatory; posting creates one movement and one Phase 1 loss record atomically, without rewriting receipt or sale history.
21. Partial disposition: multiple actions cannot exceed remaining batch quantity; remainder stays quarantined.
22. Concurrent supplier-return/write-off actions: row locks prevent combined disposition quantities exceeding the batch balance.
23. Rejected or cancelled action: no inventory or financial side effects; new action required for a later attempt.
24. Tenant isolation: cross-business identifiers cannot be used to inspect or mutate another business's disposition case.

## 14. Unresolved decisions and implementation gates

1. **Financial model:** Phase 1 source-linked operational financial activity is owner-approved. Operational source state and its normalized financial activity must commit atomically where both are local writes, with stable source-event identity, idempotency and linked reversals. Future Phase 2 double-entry journal posting is deferred and requires separate owner authorization plus accountant review; see documents 20 and 21.
2. **Batch and expiry disposition:** product/location moving-average valuation with batch traceability, Hybrid FEFO physical batch selection and the expired-stock disposition policy (DEC-015) are approved. Offline batch-selection/disposition behavior remains open.
3. **Offline risk policy:** which sale types may be accepted offline, queue expiry, stale price/stock conflict and device-loss recovery. Requires explicit owner/security approval.
4. **Receipt semantics:** statutory numbering, cancellation and reprint rules must be validated for the approved Kenya tax/eTIMS route.
5. **Tax and refund accounting:** partial returns, tax reversals, rounding and provider refund semantics require qualified Kenya-specific validation.
6. **Idempotency/audit retention:** exact durations and deletion/archive behavior require privacy/legal and owner review.
7. **Operational thresholds:** deadlock retry count, lock timeout, worker concurrency, alert thresholds and recovery objectives require load testing and deployment planning.

**No implementation authorization:** This design draft does not authorize application code changes, production database migrations, provider calls or deployment. Phase 1 financial records must follow document 21. Double-entry journal implementation is deferred to Phase 2 and is not implied by this specification. The next design work remains subject to owner review of unresolved privacy and offline-risk decisions; expiry disposition mechanics are specified in this revision.

## Expiry-warning integrity

- Evaluate expiry warnings using the configured shop/business-local calendar date and the batch expiry date; store event timestamps in UTC.
- Generate warnings at each configured threshold (initial defaults: 30, 14 and 7 calendar days) without creating duplicate alerts for the same batch and threshold.
- Recheck batch status and remaining quantity before dispatching an alert so depleted, closed or otherwise ineligible records are not represented as available stock.
- Warning generation must be idempotent and safe under concurrent background workers.
- Warning delivery must not mutate inventory quantity, valuation, selling price, batch eligibility or financial records.
- Expiry status and sale eligibility remain enforced transactionally at sale completion; a warning is never a substitute for the server-side expiry check.
- Expired-stock disposition must follow DEC-015: sale-ineligible quarantine, manager inspection, linked supplier return where accepted, or authorized reasoned write-off with consistent inventory and Phase 1 operational financial postings. No silent deletion or automatic write-off.


## Lost-device queue recovery integrity (DEC-017)

- Revocation blocks new sync acceptance from the revoked device; it does not delete operations already committed on the server.
- Every offline operation is bound to its original business, shop, device and stable operation/idempotency identity. A replacement device must use its own identity and cannot impersonate the revoked device.
- Recovery of locally queued operations requires owner-authorized review and server-side validation of business scope, operation identity, payload integrity, state-transition eligibility and duplicate effects.
- Exact replay of an already committed operation returns its original durable outcome; altered content under the same idempotency identity is rejected as a conflict.
- Recovery must never bypass current authorization, payment verification, stock/expiry rules, receipt sequencing or transaction invariants.
- Unverifiable or unrecoverable operations remain explicitly unresolved with an auditable status and reason. They must not be silently discarded or recreated as new transactions.
- Recovery acceptance, rejection or unresolved classification must be persisted atomically with its audit evidence. A crash/retry must not produce a second sale, payment, stock movement or receipt.
- Replacement-device enrollment is independent of recovery review and does not confer trust on data imported from the old device.


## Offline/server conflict resolution integrity (DEC-018)

- Do not apply last-write-wins to sales, payments, inventory quantities, valuation, stock movements, refunds or receipt identity.
- The server is authoritative for accepted business state. Client timestamps and cached state are evidence/context, not authority to overwrite server records.
- An exact replay with the same stable operation/idempotency identity and same canonical content returns the original durable result and creates no additional sale, payment, stock movement, refund or receipt.
- Reuse of an operation identity with different content is a conflict and must be rejected or quarantined; it must never be interpreted as an update.
- Conflicts against current server state are classified and routed for controlled review. No resolution may bypass authorization, business/location isolation, payment verification, stock availability, expiry eligibility, receipt sequencing or transaction atomicity.
- Manager review is limited to ordinary operational conflicts and explicitly granted permissions. Managers cannot override financial-integrity or security controls. Elevated conflicts require appropriate elevated authorization; the exact permission matrix remains a design item.
- Preserve original submitted and authoritative records. Resolve through linked, auditable actions; do not mutate completed source transactions in place.
- Persist conflict classification, evidence references, reviewer, reason, decision and outcome. Resolution and its business effects must be atomic and idempotent.


## Offline synchronization ordering and interruption integrity (DEC-019)

- Validate authenticated user session, current authorization and enrolled device status before accepting queued business operations. Revoked or suspended devices cannot submit new operations for acceptance.
- Perform required catalog/configuration/version checks before processing operations that depend on those versions. Cached client state is advisory; server rules remain authoritative.
- Represent dependencies explicitly and process operations in dependency order. A sale and its dependent records must be applied as a coherent logical operation under the applicable sale/payment/inventory transaction boundaries; do not independently replay dependent records in a way that creates partial business effects.
- Preserve each operation's stable identity and idempotency scope. Exact replay returns its durable prior outcome; altered content under the same identity is a conflict.
- On interruption, retain committed server outcomes and leave uncommitted operations visibly pending/queued for safe retry. Retrying must not duplicate sale, payment, stock movement or receipt effects.
- A failed operation must not silently discard dependent queued records or allow them to be accepted out of order. Independent operations may continue only when their dependency graph and business invariants permit it.
- Expose durable server outcomes and distinguish accepted, pending, blocked, conflict and rejected states. Client-side status alone never proves server commitment.
- Keep payment-provider verification and official receipt assignment within their authoritative server workflows.
- Exact queue schema, branch scheduling, retry/backoff/expiry and batch limits remain design items.


## Offline queue priority integrity (DEC-020)

- Assign queued operations to Critical (sales, payments, inventory-affecting), Operational (stock counts, purchase receipts and other operational updates), or Informational (non-critical notifications and analytics) scheduling classes.
- Priority is not permission to bypass dependencies. A dependent operation cannot execute before its prerequisite, even if it has a higher priority class.
- A payment operation cannot be processed before its associated sale prerequisite. If a prerequisite is pending, blocked or in conflict, dependent operations remain blocked until the prerequisite reaches a valid terminal state.
- Priority never overrides authorization, idempotency, atomic transaction boundaries, payment verification, stock/expiry checks, receipt sequencing or any other server-side business invariant.
- Independent operations may be scheduled separately only where doing so cannot violate dependency or business-integrity rules.
- Scheduling must not silently discard lower-priority records. Fairness/starvation prevention and queue backpressure are required design considerations; exact mechanisms remain open.


## Retry and failure integrity (DEC-021)

- Classify failures so transient infrastructure/connectivity failures can be retried, while unchanged permanent validation or business-rule failures are not retried indefinitely.
- Apply automatic retries to transient failures with increasing delays. Exact delay schedule, jitter and maximum attempt count remain configurable design decisions.
- Route detected transaction conflicts to authorized review; do not treat a conflict as a transient failure or blindly replay it.
- Persist attempt count, timestamps, failure category and outcome for each operation.
- At the configured retry limit, stop automatic retries and quarantine the operation for authorized review. Preserve the operation and diagnostic evidence; never silently delete or abandon it.
- Reuse the original stable operation/idempotency identity and canonical payload on every retry. A changed payload under the same identity is a conflict.
- If the server committed an operation but its response was lost, an exact retry returns the original durable result and creates no duplicate sale, payment, refund, receipt or inventory movement.
- Retry state changes and accepted business effects must remain durable and safe across process restarts and interrupted connections.


## Synchronization observability (DEC-022)

Synchronization monitoring must expose the durable state of queued operations: pending, accepted, blocked, failed and quarantined. Age-based warnings use configurable thresholds. Repeated failures and unresolved conflicts are surfaced to authorized staff. Each POS device exposes its last successful synchronization timestamp, and the owner receives a business-wide health view.

Observability and alert processing must remain separate from transaction execution: alerts cannot create, modify, reverse or approve sales, payments, refunds, inventory movements or other financial effects. Alert deduplication and configurable thresholds are required design properties. Monitoring must not weaken authorization, idempotency, dependency ordering or audit requirements.

## Unresolved offline-operation retention (DEC-023)

Unresolved offline operations and supporting evidence must remain durably available for controlled investigation and recovery. Quarantined sales, payments and inventory-affecting operations are never automatically deleted. Retention periods by record category, legal holds, archival format, privacy minimization, access permissions and authorized disposal criteria require further review. Approaching an approved retention limit must be escalated to the owner before any permitted archival or disposal. All archival, resolution and disposal actions must be attributable and auditable. Retention must preserve stable operation identity and evidence needed for idempotency, duplicate checks and transaction reconciliation.

## Offline conflict investigation and resolution authority (DEC-024)

Cashiers may view the status of their own submitted operations and provide explanations, but cannot approve or execute conflict resolutions. Managers may investigate ordinary operational conflicts and act only within explicitly granted permissions and established business rules. Owners may review all cases, approve elevated resolutions and authorize exceptional recovery. Automated classification, retry and evidence-preservation processes must not bypass required human approval or financial/security controls. Elevated financial, payment-verification, inventory-integrity, security or privacy exceptions require owner authorization unless an explicit delegation policy is separately approved. Preserve original operations and evidence; use linked, auditable corrective actions. Every investigation and resolution step must be attributable.

## Offline conflict evidence package and resolution trace (DEC-025)

**Owner-approved direction:** Each conflict case must retain a traceable evidence package containing, as applicable: original stable operation ID and device ID; original submitted transaction/envelope and payload hash; server-side rejection/conflict reason; authoritative stock/payment/transaction records relevant to the disputed state; investigator identity, explanation, supporting evidence and proposed resolution; approver identity and decision where required; timestamps; and final outcome with references to any linked corrective action.

The original operation and payload evidence are immutable. A resolution must not rewrite the submitted operation or authoritative transaction history; it is represented by a separately attributable decision and, where applicable, a linked corrective transaction. Evidence capture and resolution must preserve idempotency, transaction atomicity, payment verification and inventory invariants. Evidence is limited to the minimum relevant information, with unnecessary customer/payment details masked or excluded.

**Still open:** case/evidence schema, payload-hash algorithm and canonicalization, evidence integrity protection, field-level authorization, redaction, retention and attachment handling. This decision does not authorize implementation.

## Evidence integrity and verification (DEC-026)

**Owner-approved direction:** Original submitted operations and evidence are immutable. For each original payload, calculate a SHA-256 digest from a deterministic canonical representation and retain the digest with algorithm/canonicalization version metadata. Recompute the digest during later verification. A mismatch must be recorded as an integrity incident and routed for controlled investigation; it must never trigger silent replacement of the original evidence.

Evidence receipt, investigation, additions, proposals, approvals/rejections and resolution outcomes produce attributable, timestamped audit events. Corrections are new linked actions; the original operation and its hash remain unchanged. Hash verification does not replace operation idempotency, authenticated user/device checks, server-side authorization, transaction atomicity or payment/inventory invariants.

A plain hash does not independently protect against a privileged database actor changing both payload and digest. Protected audit checkpoints or independently controlled storage must be evaluated as a separate control. **Still open:** canonicalization/versioning, digest metadata, verification triggers/cadence, mismatch handling, hash agility, audit storage separation and recovery. This decision does not authorize implementation.

## Audit event integrity and protection (DEC-027)

**Owner-approved direction:** Audit events are append-only through ordinary application workflows. Existing events cannot be edited or deleted by normal business functions; corrections are represented by separately attributable linked events. Database roles and application architecture must deny ordinary application accounts update/delete privileges on audit records. This is a database-enforced control, not merely a UI convention.

Business actions and their required audit events should be coordinated transactionally where they share the same database transaction boundary, so a committed action does not silently lack its required audit evidence. PostgreSQL is the initial operational audit store. Separately controlled protected backups/archive, periodic cryptographic verification and protected checkpoints provide additional resilience. Sensitive audit views/exports, permission changes, integrity checks and unauthorized modification attempts must be attributable and monitored.

**Still open:** exact transaction boundaries and failure policy for audit-write failure, archive/checkpoint architecture, independent control of archive credentials, verification cadence, privileged-administrator controls, monitoring/escalation, retention and recovery testing. This decision does not authorize implementation or production migrations.

## Audit-write failure semantics (DEC-028)

**Owner-approved direction:** A critical business action whose completion requires an audit event must not commit unless that event is durably persisted. When both records are handled within one PostgreSQL transaction, the business change and required audit event commit atomically; failure to write the audit event causes rollback. Application roles and workflows must not offer an ordinary-user bypass.

The independent archive/backup is asynchronous protection, not a prerequisite for each business transaction. If archival fails after the operational audit event commits, retain the operational record, record retry state, retry idempotently and alert the owner on persistent failure. Do not roll back the already committed business action merely because the separate archive is temporarily unavailable.

**Still open:** exact critical-action inventory, cross-boundary transactional-outbox semantics, failure classification, retry/backoff, alert thresholds, degraded-mode behavior and recovery testing. This decision does not authorize implementation or production migrations.



## Audit archive delivery and reconciliation (DEC-029)

The owner approved Option B: PostgreSQL operational audit records are copied to a separately controlled protected archive through durable asynchronous delivery. Where possible, the archive-outbox work item is committed in the same transaction as the operational audit event. External archive calls must not be part of the business transaction. Acknowledgement loss is an unknown outcome and must be resolved using the same stable event identity, never by creating a replacement event.

Delivery is at-least-once with archive-side idempotency. The same event ID and same canonical digest return the original receipt; the same event ID with altered content is quarantined as an integrity incident. Archive backlog, retries, acknowledgements and verification state are durable and observable. Archive outage after operational audit commit does not reverse the valid business action (DEC-028).

Periodic signed manifests/checkpoints cover defined ordered archive batches. The exact sequence scope, canonicalization, digest construction and signature/key lifecycle remain detailed-design items. Recovery combines database backup restoration with archive verification and identity-based reconciliation. It must not replay audit events as business commands or duplicate sales, payments, refunds or inventory movements.

**Still open:** transactional outbox schema and cross-service boundaries, event ordering scope, idempotency/acknowledgement contracts, failure taxonomy, retry/backoff, checkpoint construction, verification and recovery acceptance criteria. Option B is an approved architecture direction only; implementation and production migrations remain gated.


## Offline operation lifecycle and idempotent synchronization (DEC-030)

The owner approved synchronization states `queued`, `submitting`, `pending`, `accepted`, `retry_wait`, `blocked`, `conflict`, `rejected` and `quarantined`. These do not replace domain transaction states. Server acceptance occurs only after the authoritative transaction commits. Stable operation identity and canonical payload digest are retained across retries. Same identity/same content returns the original result; same identity/altered content is rejected or quarantined for integrity investigation. On uncertain response, resolve the server outcome by identity before retrying. Dependencies prevent out-of-order application; no last-write-wins for financial or inventory operations. Corrections use separate linked records and preserve original evidence.

Concurrency acceptance tests must cover simultaneous duplicate submissions, commit followed by lost response, altered-content replay, dependent operation ordering, stock conflicts and atomic sale/payment/inventory effects. See document 24 for the complete planned test set and open design items. Tests remain planned, not executed; implementation is not authorized.


## Offline queue record integrity (DEC-031)

The owner approved separate logical groups for immutable operation envelope/payload, dependency records, mutable synchronization metadata and server outcomes/linked resolutions. Stable operation IDs and deterministic payload digests bind retries to the original submission. Retry counters, timestamps and processing state must not alter the canonical original payload. Dependency references must use stable operation identities and be validated server-side. Duplicate delivery and concurrent submissions must be idempotent; altered content under an existing identity is an integrity conflict. Exact persistence schema, uniqueness constraints, digest envelope and dependency graph constraints remain open. See document 25. No migration or implementation is authorized.


## Dependency graph integrity and atomic domain effects — DEC-032

The owner approved server-validated directed dependencies keyed by stable operation IDs, acyclic graphs, scope validation and prerequisite gating. A dependent operation cannot be applied before its prerequisite reaches an allowed accepted outcome. Graph validation must be safe under concurrent submissions; two simultaneous inserts must not create a cycle through a check-then-insert race. Atomic domain effects remain one server-side transaction with required stock/financial/audit records; queue dependency edges are for separately submitted operations, not a substitute for transaction atomicity. Independent branches may run concurrently only when shared-resource and invariant checks prove safety. Exact locking/serialization strategy, graph limits and database constraints remain open. See document 26.


## Dependency type and database enforcement decision — DEC-033

The owner approved `requires_accepted_operation`, `requires_domain_record` and `requires_resolution` as the queue dependency types. Atomic domain workflows remain transaction boundaries, not queue dependency edges. A dedicated relational edge table with foreign keys, unique edge constraints, self-reference prevention, valid-type constraints and business-scope enforcement is approved in principle. Concurrent graph changes must be serialized or otherwise protected so two individually valid inserts cannot jointly introduce a cycle. A rejected prerequisite never silently releases dependents. Exact PostgreSQL locking, isolation, graph limits and deadlock handling remain open. See document 27.


## Dependency graph limits and launch concurrency — DEC-034

The owner approved maximum 20 direct prerequisites per operation, maximum dependency-chain depth 25, maximum 100 new operations per sync batch and maximum 500 new dependency edges per batch. Initial launch concurrency is one active mutating synchronization operation per POS device and up to two independent mutating operations per business across devices. Mutations contending for shared resources (including stock valuation/batches, payments/refunds, receipt sequences, cash shifts and purchasing balances) must be serialized or coordinated by domain-aware database locking/version controls. No direct dependency edge does not prove resource independence. The scheduler must preserve dependency order, fairness and backpressure; it must not truncate or discard queued operations. Over-limit submissions receive explicit validation outcomes while original queue evidence is retained. Any increase in limits/concurrency requires load, concurrency, recovery and security validation. See document 27.

## DEC-035 — Dependency failure, cancellation and recovery

- A failed prerequisite must not trigger cascade deletion or automatic cancellation of dependent operations.
- Original operation envelopes, payload digests, dependency declarations and evidence remain immutable.
- Corrections are new linked operations with distinct stable identities; the original rejected operation remains available for audit and investigation.
- Dependents remain blocked until each one is independently revalidated against the corrected prerequisite and current authoritative domain state.
- Explicit cancellation is a separate authorized, auditable state transition; it does not erase source records.
- Dependency corrections must be represented as separate validated records/events rather than in-place mutation of submitted declarations.
- Transactions must preserve idempotency and atomicity when recording resolution and applying any resulting business effects. Exact locking and transaction boundaries remain part of detailed implementation design.

## DEC-036 — Cancellation and accepted transaction integrity

- Never treat a client timeout or lost response as proof that an operation was not accepted. Resolve unknown outcomes through durable server lookup using the original stable identity.
- Only eligible not-yet-accepted operations may enter an explicit cancellation workflow.
- Accepted business operations are immutable; corrections are separate linked domain transactions and must preserve the original transaction and audit evidence.
- Cancellation must not cascade to dependent operations. Preserve and independently resolve each dependent.
- Authorization, idempotency, audit persistence and atomicity requirements apply to cancellation and corrective workflows.


## DEC-037 — Cancellation integrity constraints

The owner approved the operation-specific cancellation eligibility direction. Cancellation must apply only to eligible not-yet-accepted operations after unknown outcomes are resolved by durable server lookup. Accepted operations remain immutable and require linked domain corrections. Payment/refund status must be authoritatively verified. Cancellation and any dependent-impact handling must preserve original evidence, enforce authorization/idempotency, coordinate required audit persistence and never cascade automatically. See [Document 30](30-operation-specific-cancellation-eligibility-matrix.md). Detailed subtype rules and API/state contracts remain open.
