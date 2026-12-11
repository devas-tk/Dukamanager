# 12 — Architecture Review Decision Log

**Project:** Dukamanager  
**Review date:** 11 December 2026  
**Status:** Architecture baseline formally approved by the owner on 11 December 2026 for detailed technical design; implementation remains gated.

This log records the owner's approvals during the architecture review. It supplements, and does not replace, the requirements, database, API, role and architecture specifications.

## Approved decisions

| # | Area | Approved decision |
|---:|---|---|
| 1 | Manager permissions | Managers may create cashier/staff accounts, approve refunds, approve stock adjustments and view business-wide financial reports. Owner-role assignment remains owner-controlled. |
| 2 | Landed costs | Eligible freight, delivery and handling costs are included in inventory cost and allocated proportionally by accepted receipt line purchase value. |
| 3 | Discounts and voids | Cashier discounts are subject to owner-configured limits; managers approve exceptions. Completed sales cannot be edited/deleted. Pre-completion voids require a reason. Refunds reference the original sale. |
| 4 | Tax and eTIMS | Configurable tax rates and tax-inclusive/exclusive pricing; item-level tax snapshots; exempt/zero-rated treatment where applicable. eTIMS planned subject to KRA applicability and approved route. |
| 5 | Payments | Cash and M-Pesa supported; Daraja is the integration direction. Provider verification, reconciliation, idempotency and explicit payment states are required. |
| 6 | Offline POS | Durable IndexedDB queue, automatic synchronization, stable IDs, duplicate protection, conflict review and provisional offline references. Offline electronic payments remain pending until verified. |
| 7 | Security and recovery | HTTPS, protected sessions, API-enforced permissions, audit logs, daily encrypted backups, 30-day retention, monthly restore tests, RPO 24-hour and RTO 4-hour targets. |
| 8 | Batch/expiry | Optional batch numbers and expiry dates supported for applicable products. |
| 9 | Units | Configurable units and conversion factors; each product has a base inventory unit. |
| 10 | Refund methods | Cash refunds and supported M-Pesa refund/reversal flows; all linked to original sale/payment. Provider refunds remain pending until verified. |
| 11 | Customer/supplier records | Customer profiles optional; supplier records and purchase history supported; no customer credit; collect only necessary personal data. |
| 12 | Retention | Preserve posted financial and stock history; use linked reversals; archive inactive customer/supplier records; legal retention/privacy rules govern retention; authorized exports supported. |
| 13 | Tax price display | Tax-inclusive/exclusive pricing configurable; preserve item-level tax calculations and show final customer amount clearly. |
| 14 | Order discount allocation | Allocate order-level discount proportionally by each line's pre-discount value and preserve original/allocated values. |
| 15 | Low stock | Configurable minimum stock thresholds, alerts and informational reorder suggestions; no automatic purchase orders. |
| 16 | Stocktaking | Physical counts compared with system balances; discrepancies require reasons and authorized approval; full audit history retained. |
| 17 | Purchasing | Purchase orders and direct purchases supported; stock added only on accepted goods receipt; partial deliveries; ordered/received/accepted/rejected quantities; supplier invoices and settlements tracked separately. |
| 18 | Financial reports | Daily/weekly/monthly sales, gross/operating profit, COGS, inventory valuation, cash flow/payment summaries, expenses, supplier purchases, refunds/discounts, shift reconciliation, low-stock and stock-movement reports. |

## Sensitive matters and validation boundaries

Owner approval of an architecture direction does not replace specialist or external validation. The following remain open gates before production:
- Confirm the business's applicable tax obligations, eTIMS requirement, receipt content and approved KRA integration route.
- Validate Daraja merchant onboarding, supported payment/refund flows, callback authentication and reconciliation.
- Validate privacy notice, data-protection obligations, hosting location, retention schedule and access controls.
- Validate backup/restore targets and offline recovery procedures through tests.
- Finalize monetary rounding and allocation edge cases with accounting/tax review where appropriate.
## Sensitive matters and validation boundaries

Owner approval of an architecture direction does not replace specialist or external validation. The following remain open gates before production:
- Confirm the business's applicable tax obligations, eTIMS requirement, receipt content and approved KRA integration route.
- Validate Daraja merchant onboarding, supported payment/refund flows, callback authentication and reconciliation.
- Validate privacy notice, data-protection obligations, hosting location, retention schedule and access controls.
- Validate backup/restore targets and offline recovery procedures through tests.
- Finalize monetary rounding and allocation edge cases with accounting/tax review where appropriate.
- **DEC-016 approved:** owner-only POS device enrollment, replacement, suspension and revocation for the initial release. Detailed enrollment proofing, device limits, old-queue handling and recovery procedures remain open.


## Remaining technical design work

The following are engineering details to resolve before migrations and implementation:
- Physical schema, exact columns, keys, indexes, delete behavior and constraints.
- Product/location moving-average valuation with separate batch quantity/expiry traceability, Hybrid FEFO physical sale allocation and expired-stock disposition (DEC-015) are approved. Authorized overrides require a reason; products without expiry dates use oldest-received-first. Offline batch-selection and disposition behavior remain open.
- Unit conversion versioning and historical snapshots.
- Landed-cost allocation rounding and remainder handling.
- Discount and tax calculation/rounding order.
- Exact API request/response schemas and state-transition contracts.
- Versioned normal selling-price history, separate promotions, accepted receipt cost snapshots and immutable completed-sale price/cost snapshots (DEC-013 approved).
- Idempotency scope, concurrency strategy and acceptance tests.

## Formal owner approval

On 11 December 2026, the owner explicitly approved the Dukamanager architecture baseline and authorized the project to proceed to detailed technical design. This approval covers the reviewed requirements, operating decisions, logical architecture, logical data model, role/permission baseline and documented workflows.

It does **not** authorize application implementation or production database migrations. Those require a separate owner authorization after detailed technical design has been completed and reviewed. External provider, KRA/tax, privacy, security and operational validation remain production-release gates.

## Sign-off status

The owner has approved the listed operating decisions and formally approved the architecture baseline for detailed technical design on 11 December 2026. Application implementation and production database migrations remain gated on completion/review of detailed technical design and separate owner authorization. External validation remains required before production release.


- **DEC-017 approved:** lost/replaced/damaged POS device recovery requires prompt owner revocation, rejection of subsequent sync from the revoked device, preservation of already committed server transactions, owner-authorized review and duplicate checks before local queued operations can be accepted. Unverifiable operations remain explicitly unresolved; replacement devices receive independent identities. Detailed recovery mechanics remain open.


- **DEC-018 approved:** no silent last-write-wins for sales, payments or inventory; server state is authoritative; exact idempotent duplicates return their original result; altered-content replays and conflicting submissions are rejected or reviewed. Manager review is limited to authorized ordinary operational conflicts and cannot bypass financial/security controls. Resolution is evidence-backed, auditable and preserves original records. Detailed taxonomy and permissions remain open.


- **DEC-019 approved:** validate session and enrolled-device status before sync; perform prerequisite version checks; process queued operations in dependency order; preserve stable operation identity/idempotency; keep committed outcomes durable and uncommitted work pending on interruption; never silently discard dependent records or accept them out of order. Independent operations may proceed only when safe. Detailed queue scheduling and retry mechanics remain open.


- **DEC-020 approved:** offline queue classes are Critical (sales, payments, inventory-affecting operations), Operational (stock counts, purchase receipts and other operational updates), and Informational (non-critical notifications and analytics). Priority never overrides dependency order or business/security invariants; dependent operations remain blocked until prerequisites are valid. Fairness, aging and capacity controls remain open.


- **DEC-021 approved:** retry transient failures with increasing delays; do not repeatedly retry unchanged permanent validation/business-rule failures; route conflicts to authorized review; persist retry history; quarantine exhausted operations without deleting them; preserve stable idempotency identity so lost responses cannot create duplicate business effects. Exact limits, schedules and quarantine workflow remain open.


- **DEC-022 approved:** expose offline queue states (pending, accepted, blocked, failed, quarantined); provide configurable pending-age warnings, repeated-failure/conflict notifications, per-device last successful sync and an owner-wide synchronization-health dashboard. Apply role-based visibility and duplicate-alert suppression. Monitoring is informational and must not alter business transactions. Exact thresholds, channels, escalation, retention and field permissions remain open.

- **DEC-023 approved:** unresolved offline operations and supporting evidence must be durably preserved for controlled investigation and recovery. Quarantined sales, payments and inventory-affecting operations must never be automatically deleted. Retention periods by record category remain subject to legal, privacy and operational review; no numeric schedule or blanket indefinite-retention rule is approved. Approaching a retention limit must be escalated to the owner before permitted archival/disposal. Archival, resolution and authorized disposal must be attributable and auditable, with role-controlled access and data minimization. Detailed schedules, legal holds, archival format, redaction, access roles and disposal authority remain open.

- **DEC-024 approved:** cashiers may view the status of their own submitted offline operations and provide explanations, but cannot approve or execute conflict resolutions. Managers may investigate ordinary operational conflicts and act only within explicitly granted permissions and established business rules. Owners may review all cases, approve elevated resolutions and authorize exceptional recovery. The system may classify, retry and preserve evidence but cannot bypass required human approval or financial/security controls. Elevated financial, payment-verification, inventory-integrity, security or privacy exceptions require owner authorization unless a separate explicit delegation is approved. Exact permission keys, thresholds, escalation, separation of duties and evidence requirements remain open.

## DEC-025 — Evidence required to resolve an offline conflict

**Status: Approved — owner explicitly approved on 11 December 2026.**

An offline conflict case must preserve a proportionate evidence package sufficient to reconstruct the submission, server decision, investigation, approval (where required) and final outcome. Evidence should include, as applicable: (1) original stable operation ID and device ID; (2) original submitted transaction/envelope and payload hash; (3) server-side rejection/conflict reason and relevant validation/state information; (4) relevant authoritative stock, payment or transaction records; (5) investigator identity, explanation, supporting evidence and proposed resolution; (6) approver identity and decision where approval is required; and (7) timestamps and final resolution outcome, including linked corrective actions.

Evidence must be role-controlled and data-minimized. Mask or exclude unnecessary customer personal data and payment details. Evidence does not itself authorize bypassing payment verification, inventory integrity or the role/approval rules in DEC-024.

**Still open:** exact evidence schema, field-level access, redaction/masking rules, retention linkage, attachment limits, integrity protection and export format.

**Scope boundary:** This approves evidence principles only. It does not finalize the case workflow or authorize implementation.

## DEC-026 — Evidence integrity protection

**Status: Approved — owner explicitly approved on 11 December 2026.** The system will preserve original offline submissions and evidence as immutable records; compute SHA-256 hashes over deterministically canonicalized payloads; verify hashes later and flag mismatches; record attributable, timestamped audit events for evidence receipt and every investigation/resolution step; and represent corrections as separate linked actions. Evidence access remains role-controlled and data-minimized.

A hash detects changes to the hashed payload but does not prove who submitted it and does not independently prevent a privileged actor from changing both a record and its stored hash. Authentication, device trust, authorization and protected audit controls remain required. Periodic integrity verification is approved in principle.

**Still open:** canonical serialization/versioning, hash metadata and algorithm agility, verification cadence and alert handling, storage separation, privileged-administrator threat controls, audit retention and recovery. **Scope boundary:** design principles only; no implementation or production database migration authorization.

## DEC-027 — Audit log protection

**Status: Approved — owner explicitly approved on 11 December 2026.**

Audit records will be append-only for ordinary application workflows. Corrections must be new linked events; ordinary application functions and accounts must not edit or delete existing audit records. Enforce this through database permissions and application architecture, not merely by hiding UI controls.

The initial audit store remains PostgreSQL to support coordination of business actions and audit events. Add separately controlled protected backups/archive, periodic cryptographic integrity verification and protected checkpoints. Monitor and attribute sensitive audit views/exports, permission changes, integrity verification and unauthorized modification attempts.

**Still open:** archive/storage provider and ownership, checkpoint design, verification cadence, retention, privileged-administrator threat controls, monitoring/escalation, recovery and restore testing. These require detailed design and deployment evaluation.

**Scope boundary:** This approves audit-protection principles only. It does not authorize implementation, production migrations or deployment.

## DEC-028 — Audit failure and business-action consistency

**Status: Approved — owner explicitly approved on 11 December 2026.**

For critical business actions requiring an audit event, the action must not commit if its required audit event cannot be persisted. Where action and audit event share a database transaction boundary, persist them atomically; failure of the required audit write rolls back the business action. Ordinary users cannot bypass or disable required audit logging.

A later failure of the separate archive/backup destination does not undo a committed business action. Preserve the operational audit event, expose pending/failed archival state, retry safely and alert the owner on persistent failure.

**Still open:** exact critical-action catalogue, audit-write failure handling for cross-service boundaries, retry/backoff, alert thresholds, degraded-mode behavior and recovery procedures.

**Scope boundary:** This approves failure-handling principles only. It does not authorize implementation, production migrations or deployment.



## DEC-029 — Independent audit archive and recovery architecture

**Status: Approved — owner explicitly selected Option B on 11 December 2026.** The selected direction is a protected independent audit archive with signed periodic integrity checkpoints.

PostgreSQL remains the operational audit store. Archive copies are delivered asynchronously through a durable, idempotent process to separately controlled protected storage. Periodic manifests/checkpoints cover defined archive batches and are cryptographically signed using signing-key custody separated from ordinary application and database administration. Verification checks event digests, signatures, batch continuity and checkpoint linkage. Recovery uses database backups plus independent archive evidence, reconciliation and explicit owner authorization before normal operation resumes.

Archive delivery failure after a valid operational audit transaction commits does not reverse that business action. Pending work is preserved, retried and monitored in accordance with DEC-028. Duplicate event delivery must be idempotent; the same event ID with different content is quarantined as an integrity incident. The archive is not a substitute for database backups or point-in-time recovery.

**Still open:** provider/region and immutability features, retention/legal holds, canonical event schema and sequence scope, canonicalization and digest construction, signature format, key custody/rotation/recovery, administrator separation, verification cadence, retries/alerts, recovery objectives, cost and runbooks.

**Scope boundary:** Option B architecture direction is approved only. Provider selection, retention activation, key-custody configuration, implementation, production migrations and deployment are not authorized by DEC-029.


### DEC-030 — Offline operation lifecycle and state transitions

**Status: Approved by owner on 11 December 2026.** The owner approved the proposed offline synchronization lifecycle and transition rules. Operations use distinct synchronization states: `queued`, `submitting`, `pending`, `accepted`, `retry_wait`, `blocked`, `conflict`, `rejected` and `quarantined`. Synchronization state is independent of sale/payment/domain state. Server acceptance is valid only after the authoritative transaction commits. Unknown outcomes require lookup by the original stable operation identity before retry. Retries preserve original identity/content; exact duplicate submissions return the original durable result, while altered-content reuse is rejected/held as an integrity conflict. Dependencies cannot be bypassed; permanent failures are not retried unchanged; conflicts/quarantine require controlled investigation; accepted/rejected outcomes are terminal for that exact operation identity, with corrections represented by separate linked actions. Electronic payment verification remains independent of synchronization acceptance.

**Still open:** exact queue envelope and IndexedDB schema, dependency representation and cycle handling, API state/error mapping, retry limits/schedule, queue capacity/expiry, local storage protection, conflict case workflow, payment reconciliation details and acceptance test execution. See [Offline Synchronization State Machine](24-offline-synchronization-state-machine.md).

**Scope boundary:** Lifecycle and transition principles only. No implementation, production migration, new permission delegation, numeric retention/retry setting or deployment is authorized.


### DEC-031 — Offline queue record structure

**Status: Approved by owner on 11 December 2026.** The owner approved four logical queue record groups: immutable original operation envelope and business payload; explicit dependency records; mutable synchronization-processing metadata; and server outcomes with linked resolution records. Stable operation identity, originating device/business/user context, operation type, timestamps, schema version and deterministic payload digest belong to the envelope. Retry attempts and processing status must not rewrite original submitted content. Dependencies use stable operation IDs. Server outcomes and corrections remain separately attributable. Queue diagnostics must minimize customer and payment personal data.

**Still open:** exact schema/field names and uniqueness scope, IndexedDB and server persistence details, canonicalization, local encryption/key custody, access controls, retention, capacity/expiry, dependency graph and tests. See [document 25](25-offline-queue-and-dependency-design.md). Approval covers logical design only, not implementation, production migrations or deployment.


### DEC-032 — Offline dependency architecture

**Status: Approved by owner on 11 December 2026.** The owner approved explicit directed dependencies using stable operation IDs; server-side validation; acyclic graphs; same-business and authorized device/user scope validation; dependent operations blocked until prerequisites reach an allowed outcome; atomic business effects coordinated within domain transactions; safe independent branches permitted; and payment-provider verification kept separate from sale synchronization.

**Still open:** exact dependency types, maximum graph depth, cycle-error handling, safe parallel processing and final database constraints. See [document 26](26-offline-dependency-types-and-enforcement.md). This approval does not authorize implementation, production migrations or deployment.


### DEC-033 — Dependency types and database enforcement

**Status: Approved by owner on 11 December 2026.** The owner approved three queue dependency types: `requires_accepted_operation`, `requires_domain_record` and `requires_resolution`. Atomic domain workflows are not queue dependency types; their required effects remain coordinated within one server transaction. A dedicated relational dependency table is approved in principle, with foreign keys, uniqueness, self-reference and valid-type constraints, business-scope enforcement and concurrency-safe cycle prevention. Rejected prerequisites do not automatically release dependents.

**Still open:** exact physical names, PostgreSQL locking/serialization implementation, graph limits and API field/error contracts. See document 27. This approval does not authorize implementation, production migrations or deployment.


### DEC-034 — Dependency graph limits and safe parallel processing

**Status: Approved by owner on 11 December 2026.** The owner approved: maximum 20 direct prerequisites per operation; maximum dependency-chain depth 25; maximum 100 new operations per synchronization batch; maximum 500 new dependency edges per batch; initially one active mutating synchronization operation per POS device and up to two independent mutating operations per business across devices. Operations competing for shared business resources must be serialized or safely coordinated through database concurrency controls. Scheduling must preserve dependency order, fairness and backpressure without silently discarding queued work. Limits are server-enforced. Over-limit submissions receive explicit outcomes and original queue records remain preserved for correction/resubmission.

**Scope boundary:** These design limits and launch scheduling constraints are approved; no implementation, production migration or deployment is authorized. Load/concurrency testing and review remain required before changing launch concurrency.

## DEC-035 — Dependency failure, cancellation and recovery — APPROVED

**Decision date:** 11 December 2026

1. Failed prerequisites do not automatically delete or cancel dependents; dependents remain blocked.
2. Original submitted operations, dependency declarations and evidence remain preserved and immutable.
3. Corrections use new linked operations. A corrected prerequisite does not automatically release dependents; each dependent must be revalidated.
4. Cancellation is explicit, attributable and auditable, and never erases the original record.
5. Submitted dependency declarations are not silently edited; authorized corrections are separate recorded actions.
6. Existing role boundaries remain unchanged. Cashiers may explain; managers operate only within granted permissions; elevated payment, financial, inventory-integrity, security and privacy exceptions require owner authorization unless separately delegated.

**Open design details:** cancellation eligibility by operation type, exact cancellation state/events and API contract, dependent revalidation rules by domain, handling partially accepted dependency branches, and the precise authorization matrix. No implementation, production migration or deployment is authorized by this decision.

## DEC-036 — Cancellation eligibility and accepted-operation reversal — APPROVED

**Approval date:** 11 December 2026

- Not-yet-accepted operations may be eligible for explicit, authorized, auditable cancellation after operation-specific eligibility and dependency-impact checks.
- If an operation outcome is unknown, the server must look up its durable outcome using the original stable operation identity before cancellation is considered. A timeout is not proof of non-acceptance.
- Accepted operations are never erased, rewritten or cancelled through the queue lifecycle. Corrections use the appropriate linked business workflow, such as return, refund, reversal or inventory adjustment.
- Cancellation does not automatically cancel dependents; each dependent remains preserved and must be independently reviewed and resolved.
- Elevated payment, financial and inventory-integrity cases require owner authorization unless explicitly delegated. Existing role boundaries remain in force.

**Open:** operation-specific cancellation eligibility, states/events/API, corrective workflow mapping, permission keys, dependency handling and evidence requirements. No implementation, production migration or deployment is authorized.


## DEC-037 — Operation-specific cancellation eligibility

**Status:** Approved by the owner on 12 December 2026. The owner approved the conservative operation-category eligibility direction in [Document 30](30-operation-specific-cancellation-eligibility-matrix.md). Only eligible not-yet-accepted operations may be cancelled through an explicit permission-checked, attributable and audited action. Unknown outcomes require durable server lookup first. Accepted operations remain immutable and require linked domain correction workflows. Payment/refund decisions require authoritative provider-state verification. Cancellation does not cascade to dependents; each dependent is preserved and independently reviewed. Exact subtype preconditions, permission keys, API/state contracts and provider-specific mappings remain open. No implementation, production migration or deployment is authorized.


## DEC-038 — Cancellation request and approval workflow

**Status:** Approved by the owner on 12 December 2026. The approved workflow is documented in [Document 31](31-cancellation-request-and-approval-workflow.md). A request with a reason initiates checks; it does not itself cancel the operation. The system resolves unknown outcomes, checks current status and DEC-037 eligibility, identifies dependency impact, evaluates existing permissions, obtains authorized approval where required, revalidates all material facts immediately before execution, and records an attributable final outcome. Changed facts require renewed review. No automatic dependency cascade or new permission delegation is created. Exact permission keys, approver mapping, separation of duties, thresholds, expiry and API/state contracts remain open. No implementation, production migration or deployment is authorized.


## DEC-039 — Cancellation request withdrawal and expiry

**Status:** Approved by the owner on 12 December 2026. The owner approved the policy in [Document 32](32-cancellation-request-withdrawal-and-expiry.md): a request may be withdrawn before final execution subject to authorization and current state; stale requests may expire after an authorized configurable period; withdrawal/expiry closes only the request and never cancels the underlying operation or automatically changes dependents; and a fresh request requires fresh checks and approvals. Preserve request and approval history. Concurrent withdrawal, expiry and execution must produce one durable terminal outcome. Numeric expiry duration, configuration authority, role permissions and API/state contracts remain open. No implementation, production migration or deployment is authorized.


## DEC-040 — Cancellation workflow notifications and reminders

**Status:** Approved by the owner on 12 December 2026. The owner approved notifications for request submission, approval required, pending reminders, approval/rejection, withdrawal, expiry and approaching expiry. Notifications are informational only and cannot change request or business state. Enforce authorization-scoped recipients, privacy-minimized previews, idempotent delivery, safe retry and notification state separate from cancellation state. Reminders stop at terminal outcomes and never extend expiry. See [Document 33](33-cancellation-workflow-notifications-and-reminders.md). Channels, providers, intervals, preferences/consent and escalation remain open. No implementation, provider integration, production migration or deployment is authorized.


## DEC-041 — Staged notification-channel architecture

**Status:** Approved by the owner on 12 December 2026. In-app notifications are the mandatory Phase 1 channel. Email may be introduced in Phase 2 after initial application validation and a separate review of provider, recipient verification, consent/preferences, privacy, delivery and cost controls. SMS and/or push may be evaluated in Phase 3 only if observed usage justifies the additional cost and complexity. Notifications remain informational and authorization-scoped; channel delivery cannot alter business state. See [Document 34](34-notification-channel-architecture.md). Provider selection, external-channel activation, detailed contracts, preferences, consent, retention and retry policies remain open. No implementation, external integration, production migration or deployment is authorized.


### DEC-042 — Notification reminder intervals, quiet hours and escalation

**Status: Approved by the owner on 12 December 2026.** The owner approved the initial cancellation-request reminder policy: notify the designated approver when approval is required; send reminders after 4 and 12 hours; escalate an unresolved request to the owner after 24 hours; and send a further owner reminder after 48 hours. Default quiet hours are 9:00 PM–7:00 AM. Routine reminders due during quiet hours are deferred until quiet hours end. Reminder intervals and quiet hours are owner-configurable.

Reminders stop when the request reaches an approved, rejected, withdrawn or expired terminal outcome. Delayed reminders do not extend expiry. Escalation is informational and never automatically approves, rejects or cancels an operation. Duplicate suppression, authorization-scoped recipients, auditability, privacy minimization and separation of notification status from business/request state remain mandatory.

**Still open:** exact elapsed-time/calendar scheduling semantics, owner configuration permissions and bounds, timezone handling, behavior when a reminder is repeatedly deferred, recipient mapping where multiple approvers exist, and detailed scheduler/API/UI contracts. Critical security alerts remain outside this routine cancellation-reminder policy. This approval does not authorize implementation, production migrations, external notification providers or delivery, or deployment.


## DEC-043 — Approver assignment and fallback

**Status: Approved — owner explicitly approved Option C on 12 December 2026.** When multiple users are eligible, the system identifies the eligible set using existing permissions and business/shop scope, assigns one primary approver and notifies them immediately. If the primary has not acted after a configurable fallback interval, other currently eligible approvers are notified. The owner may reassign the primary approver. Owner-only cases remain routed to the owner. Current permissions and request state are rechecked immediately before a decision; cashiers cannot approve their own requests; and only one final decision may commit. Fallback and reassignment do not grant permissions or create new delegation. Elevated payment, financial, inventory-integrity, security and privacy cases retain their existing owner-approval boundary.

**Still open:** fallback interval and time basis, tie-break rule, reassignment target rules, no-eligible-approver handling, quiet-hours interaction and exact API/event/permission contracts. See [document 36](36-approver-assignment-and-fallback-policy.md). This is design approval only; implementation and production changes remain unauthorized.


## DEC-044 — No eligible approver available

**Status: Approved — owner explicitly approved on 12 December 2026.** If no currently eligible approver is available, keep the cancellation request pending and preserve its operation, evidence and history. Never auto-approve, reject, withdraw, expire early or execute cancellation because of approver unavailability. If no eligible manager exists for a manager-approvable case, notify the owner. Owner-only cases remain routed to the owner; no manager substitution or implied delegation is permitted. Re-evaluate eligibility when permissions, business/shop scope or assignments change and immediately before any decision. When an eligible approver becomes available, use DEC-043 assignment/fallback. Applicable DEC-042 reminders continue without changing request state or granting authority.

**Still open:** availability definition, owner-notification timing, multiple-owner/recovery behavior, any future delegation design, API/state representation and service-level targets. See [document 37](37-no-eligible-approver-pending-and-escalation-policy.md). This is design approval only; implementation and production changes remain unauthorized.


## DEC-045 — Owner unavailable for owner-only approval

**Status: Approved — owner explicitly approved on 12 December 2026.** When a workflow requires owner approval and the owner is unavailable, keep the request pending and preserve the original operation, request, evidence, dependencies and review history. Never automatically approve, reject, withdraw, expire early or execute the underlying action due to owner unavailability. Do not silently transfer owner-only authority to a manager, cashier, system process or another user. Applicable DEC-040/041/042 notifications and reminders remain informational and do not grant authority. Revalidate owner authorization, account status, scope and request facts before accepting a decision. Any emergency-delegation mechanism requires a separate explicit owner decision and policy.

**Still open:** definition of unavailability, multiple-owner and account-recovery handling, whether narrowly scoped emergency delegation should ever be supported, and related governance, API/state and test details. See [document 38](38-owner-unavailability-and-owner-only-approval.md). This is design approval only; implementation and production changes remain unauthorized.


## DEC-046 — Hybrid owner-unavailability detection

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt the hybrid approach: the owner may explicitly declare a period of unavailability, and the system may identify objective account-access conditions such as confirmed account lockout/access failure. Inactivity, missed notifications, unread reminders or delayed responses alone do not establish unavailability. Keep owner declarations distinct from system-detected access problems, minimize visibility of security details, and audit declarations/detections/changes. This status is informational only: it does not transfer approval authority, create permissions or alter the pending owner-only request. See [document 39](39-owner-unavailability-detection-and-declaration.md).

**Still open:** declaration duration/end time, multi-owner visibility, qualifying system events and false-positive correction, recipients, expiry behavior, API/state, UI and tests. This is design approval only; implementation and production changes remain unauthorized.


## DEC-047 — Owner-unavailability declaration duration

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt the hybrid duration policy. The owner may set a scheduled end date/time or leave the declaration open-ended. Scheduled declarations automatically end at the selected instant; the system warns beforehand once the lead time is finalized. The owner may update, extend or end a declaration early. Expiry or manual ending changes only the availability indicator and never changes pending business requests or approval authority. Expiry is idempotent, timezone-safe and concurrency-safe. See [document 40](40-owner-unavailability-declaration-duration-and-expiry.md).

**Still open:** duration presets/maximum, warning lead time, timezone source, future start support, multi-owner visibility/authority, API/state, audit and tests. This is design approval only; implementation and production changes remain unauthorized.


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.


## DEC-049 — Role-specific owner-unavailability visibility matrix

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt the starting visibility matrix in document 42. Owners may view declaration details/history within authorized scope; managers receive only operationally necessary status and relevant workflow history; cashiers see only that an owner-only approval is pending. Declaration schedule/reason are not generally exposed to managers or cashiers. Sensitive account-security information is accessible only through a separately authorized security workflow, including for owners. Enforce field-level filtering on the server, not merely in the UI. Visibility grants no approval/delegation/reassignment/cancellation authority.

**Still open:** exact permission keys/DTO fields, multi-owner scope, manager need for scheduled end time, history filtering, protected-view audit, notification wording/API and security/privacy review. See document 42. Design approval only; implementation and production changes remain unauthorized.


## DEC-050 — Owner-controlled expected-return-time sharing

**Status: Approved — owner explicitly approved on 12 December 2026.** The owner controls whether managers may see the scheduled end/expected return time. When enabled, currently authorized managers in the relevant business/shop scope may see it for operational planning. When disabled, managers see only necessary operational approval status. Cashiers never see the time. Personal reasons and sensitive account-security details remain restricted. Enforce the preference server-side and audit preference changes/protected access. Sharing grants no approval or delegation authority and does not alter pending requests. See document 43.

**Still open:** default preference, per-declaration versus persistent setting, selected-manager sharing, timezone/display, notification inclusion, audit/API/cache details. Design approval only; implementation and production changes remain unauthorized.


## DEC-051 — Default expected-return-time sharing preference

**Status: Approved — owner explicitly approved on 12 December 2026.** Manager sharing of an owner's scheduled expected return time is disabled by default for every new declaration. The owner may explicitly enable it per declaration. The setting is not a persistent business-wide or user-wide default. Cashiers never see the time. The server defaults omitted values to false and omits the time from manager responses unless current authorized sharing is enabled. Changes and protected access are audited; sharing grants no approval/delegation authority and never changes pending request state. See document 44.

**Still open:** API/persistence field, selected-manager sharing, timezone/display, cache invalidation, audit schema and UI wording. Design approval only; implementation and production changes remain unauthorized.


## DEC-052 — Expected-return-time sharing audience

**Status: Approved — owner explicitly approved Option 3 on 12 December 2026.** When the owner enables expected-return-time sharing for an individual declaration, the owner may choose either all currently authorized managers within the relevant business/shop scope or selected currently eligible managers. Sharing remains disabled by default under DEC-051. Cashiers never receive the time. Role, permission, account eligibility, scope, sharing state and audience must be rechecked on each read. Audience changes and protected access are audited. The setting does not grant permissions or alter approval authority or pending requests. See document 45.

**Still open:** audience persistence model, multi-location scoping, duplicate/multiple role identities, API/DTO, cache invalidation, notification previews, audit schema and UI. Design approval only; implementation and production changes remain unauthorized.


## DEC-053 — Selected manager eligibility loss and replacement

**Status: Approved — owner explicitly approved Option 3 on 12 December 2026.** When a selected manager becomes unavailable or loses role, permission, account eligibility or business/shop scope, disclosure stops immediately. The system does not automatically substitute another manager; it notifies the owner to review and update the audience. Restored eligibility does not silently restore disclosure; owner confirmation/reselection is required. If no selected eligible managers remain, no manager receives the time. Managers cannot change the owner's audience while the owner is unavailable. Cashiers never receive the time. This changes no approval authority or pending request state. See document 46.

**Still open:** exact unavailability signals, notification grouping/wording, backup preselection (not approved), API/event/audit contracts, multi-location behavior and cache invalidation. Design approval only; implementation and production changes remain unauthorized.


## DEC-054 — Backup manager preselection

**Status: Approved — owner explicitly approved Option 1 on 12 December 2026.** The initial release will not support backup-manager preselection for expected-return-time sharing. If a selected manager loses eligibility, access stops immediately and the owner is notified. The owner must manually select another eligible manager or change the audience to all authorized managers. No automatic substitution occurs. If the owner is unavailable, no manager may change the audience. Cashiers never receive the time. See document 47.

**Revisit:** A future backup-manager feature requires operational evidence and a separate design decision. Design approval only; implementation and production changes remain unauthorized.
