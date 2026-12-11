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


## Offline synchronization ordering and interruption (DEC-019)

**Owner-approved direction:** Synchronization validates the authenticated user session and enrolled device before processing queued business operations. It then performs required catalog/configuration/version checks and processes queued operations in dependency order. Sales and their dependent records must be treated as coherent logical operations; payment evidence, stock effects and receipt assignment must follow the applicable server-side transaction and verification rules rather than being independently replayed into inconsistent states.

Each operation retains its stable identity and is idempotent. An exact replay returns its previously recorded outcome. If synchronization is interrupted, already committed outcomes remain durable; uncommitted operations remain queued or visibly pending and can be retried safely. A failed operation must not cause later dependent operations to be silently discarded or accepted out of order. Independent operations may proceed only where doing so cannot violate their dependencies or business invariants.

Synchronization must preserve queued records and expose their state (for example accepted, pending, blocked, conflict or rejected) to authorized users. It must not treat a client-side success indicator as proof of server acceptance.

**Still open:** exact queue envelope/schema, dependency representation, whether independent queue branches may proceed after a failure, retry/backoff and expiry policy, batch sizing, progress UX, and detailed payment-provider reconciliation behavior. These require further technical design.


## Offline queue prioritization (DEC-020)

**Owner-approved direction:** Queue scheduling uses three priority classes:
1. **Critical:** sales, payments and inventory-affecting operations.
2. **Operational:** stock counts, purchase receipts and other operational updates.
3. **Informational:** non-critical notifications and analytics updates.

Priority is a scheduling preference only; it never overrides dependency order, authorization, idempotency, transaction atomicity or server-side business rules. A dependent operation cannot run before its prerequisite merely because it has a higher nominal priority. For example, a payment operation cannot be processed before the sale operation it belongs to. Where an operation is blocked or in conflict, dependent operations remain blocked until the prerequisite reaches a valid terminal state. Independent operations may proceed only when safe under the approved synchronization rules.

**Still open:** exact operation-to-class mapping, fairness/starvation prevention, priority aging, queue capacity and backpressure, batch limits, and whether particular critical operations require sub-priorities. These remain technical-design items.


## Retry and failure handling (DEC-021)

**Owner-approved direction:** Temporary/transient failures (for example network interruption or temporary service unavailability) receive automatic retries with increasing delays. Permanent validation or business-rule failures are not repeatedly retried unchanged; the operation is marked with a clear failure reason. Conflicts are routed to an authorized review workflow.

Record retry attempts, timestamps, failure categories and outcomes. When an operation reaches its configured retry limit, stop automatic retries and quarantine it for authorized review; retain the operation and its evidence rather than deleting or silently abandoning it. The exact retry limit and delay schedule remain technical-design settings, not fixed values approved by this decision.

Every retry must retain the original stable operation/idempotency identity. If the server committed the operation but the response was lost, a retry must return the original durable result and must not create another sale, payment, refund, receipt or inventory movement.

**Still open:** exact transient/permanent error taxonomy, retry limit, delay schedule and jitter, quarantine permissions and resolution workflow, alert thresholds and retention of retry diagnostics.


## Synchronization monitoring and alerting (DEC-022)

**Owner-approved direction:**
- Provide queue visibility for pending, accepted, blocked, failed and quarantined operations.
- Warn when operations remain pending beyond configurable age thresholds.
- Notify authorized staff about repeated failures and unresolved conflicts.
- Show each POS device's last successful synchronization.
- Provide an owner-facing dashboard with business-wide synchronization health.
- Enforce role-based visibility for operational details.
- Monitoring and alerts are informational: they must not independently alter sales, payments, inventory or other financial records.
- Suppress duplicate/noisy alerts and allow thresholds to be configured.

**Still open:** exact age thresholds, notification channels, alert grouping/escalation, retention, detailed role-to-field visibility, dashboard refresh strategy and offline presentation.

## Unresolved-operation retention and preservation (DEC-023)

**Owner-approved direction:** Unresolved offline operations and their supporting evidence must remain durably preserved for controlled investigation and recovery. Quarantined sales, payments and inventory-affecting operations must never be automatically deleted. Retention periods may differ by record category, but must be defined through a later legal, privacy and operational review; this decision does not approve numeric retention periods or indefinite retention of every diagnostic record. Approaching retention limits must be escalated to the owner rather than silently deleting unresolved evidence. Archival, resolution and any authorized disposal must be attributable and auditable. Access to retained payloads and personal data must follow data-minimization and role-based access controls.

**Still open:** record-category retention schedules, legal holds, archival format, privacy minimization/redaction rules, access roles, disposal authorization and evidence-preservation requirements. No automatic deletion of unresolved financial or inventory operations is permitted.

## Offline conflict investigation and resolution authority (DEC-024)

**Owner-approved direction:** Cashiers may view the status of their own submitted operations and provide explanations or supporting information; they may not approve or execute conflict resolutions. Managers may investigate ordinary operational conflicts and propose or execute resolutions only within explicitly granted permissions and established business rules. The owner may review all business cases, approve elevated resolutions and authorize exceptional recovery actions. The system may classify, retry and preserve evidence automatically, but must never bypass required human approval or financial/security controls.

Elevated financial, payment-verification, inventory-integrity, security or privacy exceptions require owner authorization unless a separate, explicitly approved delegation policy states otherwise. Every investigation, proposal, approval, rejection and resolution must be attributable and auditable. Original submitted operations and evidence remain preserved; corrections use linked, auditable actions rather than silent edits.

**Still open:** exact permission keys, case assignment and escalation, separation-of-duties rules, approval thresholds, evidence requirements, response time targets and emergency handling. This decision does not authorize unrestricted manager overrides or implementation.

## Evidence required for offline conflict resolution (DEC-025)

**Status: Approved by owner on 11 December 2026.** A conflict case must retain a proportionate evidence package sufficient to explain what was submitted, why the server held or rejected it, what was investigated and how the final decision was reached. As applicable, capture:
- Original stable operation ID and enrolled POS device ID.
- Original submitted transaction/envelope and its payload hash, preserving the original rather than silently editing it.
- Server-side rejection/conflict reason and relevant validation or state-version information.
- Relevant authoritative stock, payment or transaction records needed to assess the case.
- Investigator identity, explanation, supporting evidence and proposed resolution.
- Approver identity and decision where approval is required.
- Event timestamps and final resolution outcome, including any linked corrective action.

Evidence access is role-controlled. Collect only information relevant to the conflict; mask or exclude unnecessary customer personal data and payment details. Evidence must not be treated as authority to bypass payment verification, inventory invariants or approval requirements. Exact evidence schema, retention, redaction and access rules remain detailed-design items. This approval does not authorize implementation.

## Evidence integrity protection (DEC-026)

**Status: Approved by owner on 11 December 2026.** Preserve original submitted operations and evidence as immutable records. Compute and store a SHA-256 digest for each original submitted payload using a defined, deterministic canonical serialization; later verification recomputes the digest and compares it with the stored value. A mismatch must raise an integrity alert and route the case for controlled investigation rather than silently accepting altered evidence.

Record attributable, timestamped audit events for evidence receipt, investigation, supporting-information additions, proposals, approvals/rejections and final resolution. Corrections remain separate linked records; they never replace the original submission. Enforce role-based access and data minimization. Hashes detect payload changes but do not authenticate the submitter or independently prevent a privileged database actor from changing both data and hash. Authentication, device controls, access controls and audit protection remain necessary. Periodic verification is approved in principle; exact cadence, canonicalization, storage and independent tamper-evidence controls remain open. This decision does not authorize implementation.

## Audit log protection (DEC-027)

**Status: Approved by owner on 11 December 2026.** Audit records are append-only for ordinary application workflows. Corrections are represented by new linked events; the original event is not edited or deleted through normal business functions. Database permissions and application architecture must prevent ordinary application accounts from updating or deleting audit records; a UI-only restriction is insufficient.

The initial design retains operational audit records in PostgreSQL so business actions and their audit events can be coordinated. A separately controlled protected backup/archive provides an additional recovery and tamper-resistance layer. Periodic cryptographic integrity verification and protected checkpoints are required design elements. Sensitive audit access, exports, permission changes, integrity checks and unauthorized modification attempts must themselves be monitored and attributable.

**Limitations and open design:** Separate storage/backup ownership, archive provider, checkpoint mechanism, verification cadence, retention, privileged-administrator controls, monitoring response and restore procedures require detailed design and deployment risk/cost evaluation. This approval does not authorize implementation or production deployment.

## Audit failure and business-action consistency (DEC-028)

**Status: Approved by owner on 11 December 2026.** For critical actions that require an audit event, failure to persist that required event must prevent the business action from committing. The business action and required audit event should be written within the same database transaction wherever they share a transaction boundary. If the required audit write fails, the transaction must roll back; the system must not silently bypass the audit requirement.

A failure of the separate archive or backup destination after the operational audit event has committed must not undo an otherwise valid committed business action. Preserve the local audit event, mark archival as pending/failed, retry safely and alert the owner when failures persist. Ordinary users cannot disable audit requirements. Exact critical-action classification, retry schedule, alert thresholds, degraded-mode behavior and recovery procedures remain detailed-design items. This approval does not authorize implementation or production deployment.



## Independent audit archive and recovery (DEC-029)

**Status: Approved — owner explicitly selected Option B on 11 December 2026.** PostgreSQL remains the operational audit store. Dukamanager will use a separately controlled protected archive, durable/idempotent asynchronous delivery, periodic cryptographic integrity checkpoints with separately protected signing-key custody, and a documented owner-authorized recovery/reconciliation process. Archive failure after the operational audit transaction commits does not reverse the valid business action; pending archival is retained, retried and monitored under DEC-028.

The archive must be separated from ordinary application/database permissions. Stable event identities and deterministic versioned canonical representations support duplicate detection and integrity verification. A repeated event ID with altered content is an integrity incident, not an overwrite. Signed checkpoints and chained manifests provide evidence of archive batch integrity and continuity, but do not make the system absolutely tamper-proof or replace authentication, access controls and independent backups.

**Still open:** provider/region and protection features, retention/legal holds, event envelope and sequence scope, canonicalization and batch-digest construction, signature format and key lifecycle, administrator separation, verification cadence, retry/alert settings, recovery targets, cost and operational runbooks. DEC-029 approves architecture direction only; no implementation, production migration, provider selection or deployment is authorized. See [Audit Archive and Recovery Specification](23-audit-archive-and-recovery-specification.md).


## Offline operation lifecycle and state transitions (DEC-030)

**Status: Approved by owner on 11 December 2026.** Offline operations use distinct synchronization states: `queued`, `submitting`, `pending`, `accepted`, `retry_wait`, `blocked`, `conflict`, `rejected` and `quarantined`. Synchronization state is separate from sale, payment, receipt and other business states. Server acceptance is reported only after the authoritative transaction commits; local queueing or a client success indicator is not server acceptance.

Every retry preserves the original operation identity and content. For an uncertain outcome, the client/server checks the server's durable result before retrying. Identical identity/content returns the original result; altered content under the same identity is rejected/held as an integrity conflict. Dependencies are respected, and unresolved prerequisites keep dependent operations blocked. Permanent validation failures are not retried unchanged; conflicts and quarantined evidence follow controlled investigation. Electronic payments remain unconfirmed until trusted provider verification. See [Offline Synchronization State Machine](24-offline-synchronization-state-machine.md).

**Still open:** exact queue envelope/schema, dependency graph, API status/error mapping, retry limits and schedules, queue capacity/expiry, local storage protection, conflict workflow details and implementation tests. DEC-030 approves design principles only; it does not authorize implementation or production deployment.


## Offline queue record structure (DEC-031)

**Status: Approved by owner on 11 December 2026.** The queue uses four logical record groups: (1) immutable original operation envelope and business payload, (2) explicit dependency records, (3) mutable synchronization-processing metadata, and (4) server outcome and linked resolution records. The envelope identifies the stable operation, originating device/user/business context, operation type, creation time, schema version and payload digest. The payload preserves the exact original submitted business content. Processing metadata such as attempts and retry scheduling must not mutate the original submission. Dependencies reference stable operation identities. Server outcomes and corrections remain separately attributable. Diagnostics must minimize customer/payment personal data. See [Offline Queue and Dependency Design](25-offline-queue-and-dependency-design.md).

**Still open:** exact field names and uniqueness scope, IndexedDB and server persistence schemas, payload canonicalization, local encryption/key custody, access controls, retention, queue capacity/expiry, dependency graph rules and implementation tests. DEC-031 approves logical structure only; it does not authorize implementation or production deployment.


## Dependency architecture (DEC-032)

**Status: Approved by owner on 11 December 2026.** Offline operations use explicit directed dependency relationships referencing stable operation IDs. The server validates dependency identity, scope, allowed relationship and prerequisite outcome; cycles are prohibited. Dependents remain blocked until prerequisites reach an allowed accepted outcome. Atomic business effects remain coordinated inside their domain transaction rather than being split into independently replayed queue operations. Independent branches may proceed only when safe. Payment-provider verification remains separate from sale synchronization. See [document 26](26-offline-dependency-types-and-enforcement.md). Exact dependency types, graph limits, cycle handling, safe parallelism and physical constraints remain open. No implementation is authorized.


## Approved dependency types and database enforcement (DEC-033)

**Status: Approved by owner on 11 December 2026.** The approved queue dependency types are:
- `requires_accepted_operation`: a prerequisite operation must be accepted before the dependent operation can proceed.
- `requires_domain_record`: an authoritative domain record must exist before the dependent operation can proceed.
- `requires_resolution`: a required investigation or authorization must be completed before proceeding.

Atomic domain workflows are a separate concept, not a queue dependency type. A dedicated relational dependency table is the approved direction, with foreign keys, uniqueness, self-reference prevention, valid-type constraints, business-scope enforcement and concurrency-safe cycle prevention. Rejected prerequisites do not automatically satisfy or release dependents. Exact physical names and implementation strategy remain detailed-design items. This approval does not authorize implementation.

## DEC-035 — Dependency failure, cancellation and recovery (approved 11 Dec 2026)

- A failed or rejected prerequisite does not automatically delete or cancel dependent operations. Dependents remain blocked and their original records and evidence are preserved.
- Corrections are submitted as new, explicitly linked operations; the original rejected submission is immutable.
- A corrected prerequisite does not automatically release dependents. Each dependent is revalidated against the accepted prerequisite and current authoritative business state.
- Cancellation is an explicit, attributable, auditable action. It changes lifecycle status through a separate record/event and never erases the original operation or evidence.
- Submitted dependency declarations cannot be silently rewritten. Any authorized correction to dependency relationships is separately recorded and validated.
- Existing investigation and approval boundaries remain in force: cashiers may explain; managers act only within granted permissions; elevated payment, financial, inventory-integrity, security and privacy exceptions require owner authorization unless separately delegated.
