# 16 — Security, Privacy and Offline Device Design (Review Draft)

**Status:** Milestone 2.4 design draft. This extends documents 02, 05, 07, 13 and 15. It proposes engineering controls; it is not a legal compliance opinion, penetration-test result, production security certification or authorization to implement. Explicit owner-review gates remain unresolved.

## 1. Security objectives and trust boundaries

1. Protect shop accounts, sales, stock, payment state, receipts and reports from unauthorized access or alteration.
2. Enforce business isolation on every server-side read and write.
3. Treat browsers, local storage, device clocks, client totals and network messages as untrusted.
4. Preserve transaction integrity during retries, concurrent activity, offline operation and recovery.
5. Collect and expose only personal data required for a defined operational purpose.
6. Make sensitive actions attributable, reviewable and resistant to silent alteration.

Trust boundaries:
- Browser/PWA: untrusted presentation and local queue; no authoritative prices, stock, permissions or payment confirmation.
- API: authenticated application boundary; validates identity, business scope, permissions and domain rules.
- PostgreSQL: authoritative durable business state; tenant-scoped relationships and transactional writes.
- Payment/tax providers: external dependencies; messages are untrusted until authenticated, correlated and validated.
- Background workers: server-side identities with narrowly scoped permissions; retry-safe and observable.
- Backup storage: separate security boundary; encrypted, access-restricted and restore-tested.

## 2. Identity, sessions and account controls

Required controls:
- Store only password hashes produced by a modern configurable password-hashing algorithm; never store or log plaintext passwords.
- Use generic login failure messages to reduce account enumeration.
- Rate-limit login and recovery attempts; avoid easy permanent account-lockout denial of service.
- Use Secure, HttpOnly cookies with an appropriate SameSite policy. Cookie scope and cross-origin behavior must be explicitly configured.
- Protect state-changing cookie-authenticated requests against CSRF. CORS is not a substitute for CSRF protection.
- Rotate session identifiers after authentication and privilege changes. Revoke sessions on logout, account disablement, password reset and confirmed compromise.
- Store only hashes of opaque session tokens server-side. Never put session tokens in URLs, localStorage, IndexedDB, logs or analytics.
- Require reauthentication for sensitive account/security changes.
- Enforce owner-controlled owner-role assignment. Managers may create staff accounts as approved, but cannot grant or transfer ownership.
- The API independently checks every permission on every request; UI permission checks are presentation only.

Security review gates: session lifetime, inactivity timeout, concurrent-session limits, password reset proofing, MFA requirement, recovery contact verification and emergency account recovery need explicit owner/security review before implementation. Do not assume a specific lifetime or recovery channel.

## 3. Authorization and business isolation

- Default deny. Every protected endpoint maps to explicit permission keys.
- Derive active business and user from the authenticated server-side session, never from a request body or query parameter.
- Scope database access by authenticated business_id and operational records by authorized shop_location_id.
- Use composite foreign keys and unique constraints for tenant-owned relationships so one business cannot reference another business's records.
- Apply tenant scope in repository/query patterns and verify with negative integration tests. A guessed UUID must not disclose whether another business's record exists.
- Background jobs and provider callbacks resolve business scope using trusted server-side mappings, not untrusted client-supplied IDs.
- Follow document 07 for owner, manager and cashier capabilities.
- Separate permission to perform an action from permission to approve or reverse it.
- Where practical, require a different approver from the requester for sensitive adjustments; exact exceptions and thresholds remain owner decisions.

## 4. Device enrollment and trust model

**Owner-approved launch control (DEC-016):** Only the business owner may enroll, replace, suspend or revoke a POS device. Managers and cashiers cannot perform these device-lifecycle actions or restore a revoked device. Every action must record the acting owner, device, business/location scope, timestamp, reason where applicable and outcome in the audit history.

Proposed lifecycle: pending_enrollment → active → suspended → revoked.

- Each POS browser installation receives a server-issued device record after an owner-authorized enrollment flow.
- Device identity is an identifier, not proof of trust. Requests still require a valid user session and permission.
- Device records are business- and location-scoped and carry status, creation time, last-seen time, app/schema compatibility and revocation metadata.
- A device cannot self-enroll into another business or elevate its permissions.
- Revoked/suspended devices cannot submit new offline operations for acceptance. Queued data may be retained locally for controlled recovery where feasible, but is not automatically trusted or accepted.
- Device lifecycle actions are audited. The owner has an authorized view of active devices and can enroll, replace, suspend or revoke them.
- Do not store long-lived provider secrets, reusable passwords or privileged API keys in the browser.
- Browser device identifiers can be copied or cleared and are not equivalent to hardware-backed attestation. The PWA must not claim otherwise.

**Still open:** enrollment proofing details, device naming, maximum active-device count, device replacement handling for old queued records, re-enrollment after revocation, and exact queue export/recovery process. Owner-only control is approved; these implementation details are not implied to be approved.
## 5. Offline PWA data and queue protection

### Data minimization
- Cache only the minimum catalog, prices, unit conversions and operational configuration needed for offline POS.
- Do not cache financial reports, audit history, user administration data, provider credentials or unnecessary customer personal information.
- Avoid retaining customer identity/contact details in queued sale payloads unless operationally necessary and specifically approved.
- Separate static PWA assets from authenticated business data caches.

### Local queue behavior
- IndexedDB holds durable queued operation records with stable operation UUID, device ID, schema version, creation time, canonical payload hash, sync state and last sync result.
- The server recomputes canonical hashes; it never trusts a client-provided hash as proof of integrity.
- Queue states: queued, syncing, accepted, review_required, rejected, retryable_failure and expired_pending_review.
- Do not silently delete expired, rejected or conflicted transactions. Present them for controlled resolution and preserve server-side records of received attempts.
- A network timeout is an unknown outcome, not a failure. Retry with the same operation identity and payload.
- Same identity and same canonical payload returns the original result. Same identity with changed content is a conflict.
- The UI distinguishes locally queued, server received, accepted, rejected and review-required. A local receipt reference is provisional until server acceptance.
- Offline M-Pesa remains pending until provider verification. A screenshot, SMS typed by a cashier or local UI state is not provider confirmation.
- Offline sales cannot bypass negative-stock prohibition, approved discount rules or the explicit offline acceptance policy.

### Browser compromise and local data
IndexedDB and browser caches are accessible to the local browser profile and may be exposed if the device/account is compromised. Browser-side encryption with a key stored in the same browser does not by itself protect against an attacker controlling that browser. Do not promise secure erasure from SSD/browser backups. Device loss and local queue recovery require an approved operational policy.

## 6. Synchronization and conflict handling

1. Authenticate user and validate active device and business scope.
2. Validate operation schema version and size limits.
3. Recompute canonical payload hash.
4. Check idempotency identity and return an existing durable outcome if already processed.
5. Validate current permissions, shift status, product state, stock, price and server-side business rules.
6. Persist accepted, rejected or review-required outcome durably and atomically with any business effects.
7. Return one result per operation, including stable reason code and server resource identifier where applicable.
8. Keep retryable infrastructure failures distinct from permanent business rejection.

Conflict reason codes should include:
- DEVICE_REVOKED
- USER_ACCESS_REVOKED
- SHIFT_NOT_OPEN
- PRODUCT_INACTIVE
- PRICE_CHANGED
- INSUFFICIENT_STOCK
- IDEMPOTENCY_KEY_REUSED
- SCHEMA_VERSION_UNSUPPORTED
- OPERATION_EXPIRED_REVIEW
- BUSINESS_RULE_VIOLATION

The 24-hour queue target is not an unconditional acceptance guarantee. Exact expiry behavior, allowed offline transaction types, price-change resolution, stock conflict handling and manager override authority remain explicit owner review gates.

## 7. Application, API and infrastructure safeguards

- Require HTTPS in deployed environments; redirect or reject insecure requests.
- Apply secure response headers, a restrictive Content Security Policy, clickjacking protection, MIME sniffing protection and appropriate referrer policy.
- Validate and normalize inputs; use parameterized database access and output encoding. Avoid unsafe dynamic SQL and unsafe HTML rendering.
- Enforce request body, batch size, pagination and upload limits.
- Rate-limit authentication, sensitive commands, report exports and provider-facing endpoints.
- Validate file type/size and scan uploaded content before serving; store uploads outside executable web roots.
- Keep secrets in a managed secret store or deployment secret mechanism. Do not commit secrets or place them in frontend environment variables.
- Separate development, test and production credentials and data.
- Use least-privilege database accounts and worker identities. Application runtime should not have schema-owner privileges.
- Apply dependency updates and vulnerability scanning; pin and review dependencies.
- Restrict administrative access to infrastructure and production data; record privileged operations.
- Do not expose detailed exceptions, SQL statements, tokens, personal data or provider secrets to clients.

## 8. Audit, logs and monitoring

Audit high-impact events including login/security events and session revocation; user creation, deactivation and role changes; device enrollment/suspension/revocation; product price and business setting changes; stock receipt, adjustment and stocktake variance resolution; sale void/reversal, refund approval and payment reconciliation; receipt allocation and tax submission status; cash movements, shift close and discrepancy review; report exports and privileged data access.

Audit records should capture actor, business, action, target, timestamp, correlation ID, outcome and a minimized before/after summary where appropriate. Never record passwords, session tokens, full payment credentials or provider secrets. Protect audit records from ordinary application-user modification; use append-only application behavior and restricted database privileges. Tamper-evidence and retention mechanisms require further design.

Use structured logs and correlation IDs. Monitor repeated authentication failures, unusual permission denials, device revocations, provider callback failures, repeated sync conflicts, backup failures and restore-test failures.

## 9. Backups, recovery and incident response

Existing baseline targets:
- Daily encrypted database backups.
- 30-day retention target.
- Monthly restore test.
- RPO target 24 hours.
- RTO target 4 hours.

Controls:
- Encrypt backups in transit and at rest; keep keys separate from backup data.
- Restrict backup read/delete permissions and audit access.
- Include database, required configuration and documented recovery dependencies; never include plaintext secrets in backup exports.
- Monitor backup completion and test restoration into an isolated environment.
- Record restore duration, recovered timestamp, integrity checks and unresolved gaps.
- Define incident roles, escalation contacts, evidence preservation, containment, recovery and post-incident review before production.

Targets are not achieved until restore tests demonstrate them. Retention duration, backup location/region, key custody, incident notification criteria and recovery priorities require privacy/legal/owner review.

## 10. Privacy engineering requirements

- Define the purpose and lawful basis for each category of personal data before production collection.
- Collect only data needed for sales, staff access, supplier operations, receipts and legally required records.
- Document data categories, access roles, processors/providers, retention purpose and deletion/archival behavior.
- Do not use production personal data in development or test environments unless appropriately minimized and protected.
- Restrict exports and audit them; provide access only to roles with a legitimate operational need.
- Provide a process for handling access/correction/deletion requests where applicable, while preserving records that must legally or operationally remain.
- Review cross-border hosting, provider processing, data-subject notices and breach response against applicable Kenyan requirements before launch.

This document does not determine legal basis, statutory retention periods, data residency or notification deadlines. Those require qualified Kenya-specific privacy/legal review.

## 11. Security and offline acceptance tests

- A user from business A cannot read, update, export or reference business B records by changing IDs or request fields.
- Cashier cannot access owner-only settings, staff role assignment, refund approval or business-wide reports unless explicitly granted.
- Manager cannot grant owner role or change ownership.
- Revoked sessions fail according to the approved revocation model.
- CSRF protections reject unauthorized cross-site state-changing requests.
- Tokens and secrets are absent from browser storage, URLs, logs and error responses.
- Suspended/revoked device sync is rejected with a stable reason code.
- Same offline operation replay returns the original result; modified payload under same identity conflicts.
- Stale price, insufficient stock, closed shift and unsupported schema version produce visible review/rejection outcomes.
- Offline M-Pesa never transitions to confirmed without verified provider evidence.
- Queue items are not silently discarded after expiry or network failure.
- Concurrent sync and sale attempts cannot oversell stock or allocate duplicate official receipt numbers.
- Audit records exist for defined high-impact actions and cannot be edited through ordinary application permissions.
- Backup restore tests meet measured RPO/RTO targets and verify restored data integrity.
- Logs and exports do not disclose unnecessary personal data or secrets.

## 12. Explicit owner/security review gates

These are not approved merely by inclusion in this draft:

1. **Device trust:** enrollment authority, device limits, owner confirmation, device replacement and revocation/recovery workflow.
2. **Offline risk:** exact 24-hour expiry behavior, which transactions may be accepted offline, stale-price handling, stock conflict resolution and lost-device queue handling.
3. **Identity:** MFA requirement, session duration, inactivity timeout, concurrent sessions, password recovery and emergency account recovery.
4. **Privacy:** personal-data inventory, lawful basis, privacy notice, retention periods, deletion/archival process, hosting region and provider data processing.
5. **Audit:** retention, tamper-evidence, privileged access and export oversight.
6. **Incident response:** severity thresholds, responsible contacts, evidence handling and notification process.
7. **Backup operations:** storage region, encryption key custody, retention, restore authority and tested recovery procedures.

**No implementation authorization:** This review draft does not authorize code changes, production configuration, database migrations, live device enrollment or production deployment. Those remain subject to completion of technical design, explicit owner review of sensitive gates and separate implementation authorization.

## 13. Threat model and control traceability

The following is a preliminary design threat register. Ratings are qualitative planning priorities, not measured risk scores. Final likelihood, impact, residual risk and acceptance authority must be reviewed against the actual deployment, user workflows and Kenyan operating context before release.

| Threat / failure scenario | Primary assets at risk | Required design controls | Verification evidence |
|---|---|---|---|
| Account takeover through password reuse, phishing or recovery abuse | Sales, stock, staff accounts, reports | Modern password hashing; rate limits; secure session rotation/revocation; reauthentication for sensitive changes; MFA decision remains open | Authentication, session revocation and recovery tests; security review |
| Cross-business object access (IDOR / tenant-scope failure) | All business and personal records | Server-derived business scope; tenant-scoped queries and composite foreign keys; indistinguishable not-found behavior | Negative integration tests across every resource family |
| Privilege escalation or role misconfiguration | Owner controls, write-offs, refunds, user administration | Default deny; separate action/approval permissions; owner-only ownership controls; explicit write-off permission | Role/permission matrix tests, including denied-by-default cases |
| Malicious or mistaken staff action | Cash, stock, refunds, prices, supplier returns | Permission checks; reason capture; approval separation for designated actions; append-only audit history; immutable posted transactions | Authorization, approval-separation and audit-trace tests |
| Lost, stolen or shared POS device | Offline queue and cached business data | Minimize cached data; server-side device suspension/revocation; require user session; visible unresolved queue recovery; no hardware-attestation claims | Device revocation, queue recovery and data-minimization tests |
| Browser compromise or malicious script | Session context, local queue, cached catalog | HTTPS; restrictive CSP; output encoding; dependency review; avoid secrets in browser; minimize personal data in IndexedDB | CSP/security-header checks, dependency scanning and browser-storage inspection |
| Offline replay, payload alteration or duplicate submission | Sales, receipts, inventory and cash records | Stable device-scoped operation IDs; server canonical hash; idempotency persistence; explicit conflict outcomes; server-authoritative rules | Same-payload replay, changed-payload conflict and concurrent sync tests |
| Spoofed or duplicated payment/tax provider messages | Payment state, receipts and tax status | Provider authentication; server-side correlation; event deduplication; no client assertion of confirmation; retry-safe workers | Provider contract tests using approved sandbox fixtures; replay and signature-failure tests |
| Concurrent operations or partial transaction failure | Inventory quantities/value, receipt sequences, financial records | Database transactions; row locks/version checks; atomic source and projection writes; outbox pattern; no process-local correctness assumptions | Concurrency, rollback, crash/retry and multi-instance tests |
| Audit-log alteration or privileged misuse | Evidence and accountability | Restricted database privileges; append-only application behavior; separate privileged access; record actor, target, outcome and correlation ID | Ordinary-role mutation denial; privileged-access review; integrity checks |
| Backup theft, key loss or incomplete restore | Entire business history and availability | Encryption in transit/at rest; separate key custody; least-privilege backup access; monitored backups; isolated restore tests | Restore evidence, access review and measured RPO/RTO |
| Excessive collection, retention or export of personal data | Staff/customer privacy and legal compliance | Purpose limitation; minimization; role-scoped access; audited exports; documented retention/deletion; privacy review | Data inventory, export-access tests and approved retention schedule |
| Dependency or deployment compromise | Application, credentials and production data | Pinned/reviewed dependencies; vulnerability scanning; separated environments; managed secrets; least-privilege runtime identities | Build/dependency reports, secret scanning and deployment review |
| Service outage, worker failure or provider unavailability | POS availability, notifications, payment reconciliation | Durable local queue within approved scope; retry-safe workers; health checks; monitoring; documented recovery | Failure-injection, queue recovery, worker retry and restore exercises |

### 13.1 Security invariants that must never be relaxed by the client

- The browser cannot grant itself a permission, confirm an electronic payment, assign an official receipt number or declare stock available.
- A client-supplied business identifier, device identifier or payload hash is not proof of authorization or integrity.
- A retry cannot create a second business effect for the same idempotency identity.
- An expired batch cannot be made saleable by offline state, cached catalog data or a stale client screen.
- A posted inventory or financial source record is not edited in place; correction uses a linked, auditable reversal/recovery workflow.
- A successful UI response is not evidence of a committed server transaction unless the server returns the durable operation result.

### 13.2 Risk review and acceptance

Before production, the owner and qualified reviewers must:
1. Confirm deployment topology, hosting region, external processors and data flows.
2. Assess likelihood and impact for each threat in the actual environment; record residual risk and accountable owner.
3. Verify controls through code review, automated tests, security testing and operational exercises.
4. Decide the still-open identity, device, offline, privacy, audit-retention, incident-response and backup-key policies listed in section 12.
5. Record accepted exceptions, compensating controls, review date and the person authorized to accept each residual risk.

A threat-register entry is not proof that its control has been implemented or tested. All unexecuted tests remain planned, not passed.


## 14. Lost, replaced or damaged POS device recovery (DEC-017)

**Owner-approved recovery policy:** When a POS device is reported lost, stolen, replaced or damaged, the owner revokes it promptly. The server rejects new synchronization operations from that device after revocation. Transactions already durably received by the server remain preserved and are not undone merely because the device is revoked.

Transactions that exist only in the device's local queue are not automatically accepted from a replacement device. Recovery requires an owner-authorized review and server-side duplicate/idempotency checks before any recovered operation can be accepted. Where an operation cannot be reliably recovered or verified, it remains explicitly unresolved; staff must not recreate it as a new sale merely to clear the queue.

Recovery must distinguish:
- server-confirmed operations, which retain their original durable outcomes;
- locally queued, not-yet-received operations, which remain untrusted pending review;
- duplicate or altered operations, which are rejected or quarantined for investigation;
- unrecoverable operations, which remain recorded as unresolved with an auditable reason.

The process must preserve original device identity, operation identity, payload-integrity evidence, timestamps, review actor, decision and outcome. Device revocation does not delete local or server records. A replacement device receives its own enrollment and identity; it does not inherit the old device's trust or identity.

**Still open:** exact recovery/export interface, proof required to establish ownership of queued data, manual review roles beyond owner authorization, retention period for unresolved records, and customer/receipt handling where a sale cannot be recovered. These details require further design and do not authorize offline acceptance from a revoked device.


## 15. Offline and server transaction conflict resolution (DEC-018)

**Owner-approved direction:** The system must not silently apply last-write-wins behavior to sales, payments or inventory. Server records are authoritative for accepted business state. An exact duplicate submission with the same stable operation identity and unchanged content returns its original durable result without creating another business effect. A submission that reuses an identity with altered content, or otherwise conflicts with authoritative state, is rejected or held for controlled review; it must not overwrite the server record.

Ordinary operational conflicts may be reviewed by a manager only within explicitly granted permissions. Managers cannot bypass payment verification, financial integrity, inventory constraints, security controls, business isolation or audit requirements. Financial or security-sensitive conflicts require the appropriate elevated authorization and must not be treated as ordinary manager overrides.

Every resolution records the original operation identity, relevant server and submitted state references, conflict classification, reviewer, decision, reason, timestamp and final outcome. Resolution must preserve source history; corrections use linked, auditable actions rather than editing completed transactions in place.

**Still open:** conflict taxonomy, exact manager/owner permission boundaries by conflict type, review queue and escalation workflow, time limits, customer-facing handling and offline user messaging. This decision approves the direction, not every detailed override or review permission.


## 16. Offline synchronization ordering and interruption (DEC-019)

**Owner-approved direction:** Before accepting queued operations, validate the current user session, device enrollment/status and authorization. Perform required catalog, configuration and version checks, then process operations in dependency order. A sale and its dependent records must be handled as a coherent logical operation subject to server-side transaction rules; payment verification and official receipt assignment remain governed by their respective authoritative workflows.

Every queued operation retains its stable operation identity and is independently idempotent. If the connection is interrupted, server-committed results remain durable and uncommitted work remains visibly pending/queued for safe retry. A failed operation must not silently discard dependent later records or allow them to be accepted out of order. Independent work may proceed only when dependency and business-integrity rules permit it.

Expose clear operation states to authorized users, such as accepted, pending, blocked, conflict or rejected. A client-side completion indicator is not proof of server acceptance.

**Still open:** queue envelope/schema, dependency representation, independent-branch processing policy, retry/backoff/expiry policy, batch sizing, progress UX and detailed provider reconciliation behavior.


## 17. Offline queue prioritization (DEC-020)

The owner approved three scheduling classes: **Critical** (sales, payments and inventory-affecting operations), **Operational** (stock counts, purchase receipts and other operational updates), and **Informational** (non-critical notifications and analytics updates).

Priority influences scheduling only. It must never override dependency order, current authorization, idempotency, atomicity or server-side business rules. A payment cannot be processed before its prerequisite sale. If a prerequisite is blocked or in conflict, dependent operations remain blocked until it reaches a valid terminal state. Independent operations may proceed only where safe.

**Still open:** exact operation mapping, fairness/starvation prevention, priority aging, queue capacity/backpressure, batch limits and any critical sub-priorities.


## 18. Retry and failure handling (DEC-021)

The owner approved the following principles:
- Retry temporary failures automatically using increasing delays.
- Do not repeatedly retry unchanged permanent validation or business-rule failures; expose a clear failure reason.
- Route conflicts to authorized review.
- Record attempts, timestamps, failure categories and outcomes.
- When the configured retry limit is reached, stop automatic retries and quarantine the operation for authorized review. Preserve its payload/evidence and never silently delete it.
- Preserve the original stable operation/idempotency identity across every retry. If the server already committed the operation but the response was lost, replay must return the original durable outcome without duplicate business effects.

The retry limit, delay schedule, error taxonomy, quarantine permissions/workflow, alert thresholds and diagnostic retention remain open technical-design items.


## Synchronization monitoring and alerting (DEC-022)

The owner approved operational visibility for offline synchronization:
- Display operation states: pending, accepted, blocked, failed and quarantined.
- Generate configurable age warnings for operations that remain pending.
- Notify authorized staff about repeated failures and unresolved conflicts.
- Display each enrolled POS device's last successful synchronization.
- Provide the owner with a business-wide synchronization-health view.
- Apply role-based visibility to device and operation details.
- Suppress duplicate/noisy alerts and support configurable thresholds.
- Monitoring is read-only with respect to business transactions. Alerts must never trigger automatic changes to sales, payments, stock or financial records.

Exact thresholds, channels, escalation, retention, field-level permissions and refresh behavior remain detailed-design items.

## 14. Unresolved offline-operation retention (DEC-023)

**Owner-approved direction:** Unresolved offline operations and supporting evidence must be durably preserved for controlled investigation and recovery. Quarantined sales, payments and inventory-affecting operations must not be automatically deleted. Retention periods may differ by record category, but numeric schedules and any broader long-term retention policy remain subject to legal, privacy and operational review. Approaching a retention limit must trigger owner escalation before any permitted archival or disposal action; the system must not silently delete unresolved evidence. Archival, resolution and authorized disposal actions must be attributable and auditable. Access to retained payloads and personal data must be minimized and role-controlled.

**Still open:** record-category schedules, legal holds, archival format, privacy minimization/redaction, access roles, disposal authority and evidence-preservation requirements. This decision does not approve indefinite retention of all diagnostics or authorize implementation.

## 15. Offline conflict investigation authority (DEC-024)

**Owner-approved direction:** Cashiers may view the status of their own submitted operations and provide explanations or supporting information, but cannot approve or execute conflict resolutions. Managers may investigate ordinary operational conflicts and act only within explicitly granted permissions and established business rules. Owners may review all business cases, approve elevated resolutions and authorize exceptional recovery. Automated system processes may classify, retry and preserve evidence but must not bypass required human approval or financial/security controls.

Elevated financial, payment-verification, inventory-integrity, security or privacy exceptions require owner authorization unless a separate explicit delegation policy is approved. Preserve original submitted operations and evidence; corrections must use linked, auditable actions rather than silent edits. Every investigation, proposal, approval, rejection and resolution must be attributable and auditable.

**Still open:** exact permission keys, case assignment/escalation, separation of duties, thresholds, evidence requirements, response targets and emergency handling. No unrestricted manager override or implementation is authorized by this decision.

## Evidence integrity, minimization and access for offline conflict cases (DEC-025)

**Owner-approved direction:** A conflict case preserves enough attributable evidence to reconstruct the submitted operation and the decision path. The evidence package includes, as applicable, the original stable operation ID and device ID; original submitted transaction/envelope and payload hash; server rejection/conflict reason; relevant authoritative stock, payment or transaction records; investigator identity, explanation and proposal; required approver identity and decision; timestamps; and final outcome/linked corrective action.

Preserve the original submission and its hash as evidence; do not overwrite it with an investigator's corrected version. Corrections are separate linked actions under DEC-018/024. Enforce role-based access and least privilege for payloads, attachments and payment/customer information. Include only fields needed to resolve the specific conflict; mask or exclude unnecessary customer personal data and payment details from routine case views and exports. Evidence must not become a route around payment verification, business isolation, authorization or owner approval for elevated exceptions.

**Still open:** evidence storage/schema, cryptographic integrity and tamper-evidence approach, field-level permissions, redaction rules, attachment limits, retention/legal-hold linkage, export and access-audit requirements. This decision does not authorize implementation.

## Evidence integrity protection (DEC-026)

**Owner-approved direction:** Preserve original submitted operations and evidence as immutable records. Compute a SHA-256 digest over a deterministic, versioned canonical representation of each original payload. Store the digest, algorithm identifier and canonicalization version with the evidence metadata. Recompute and compare the digest during later verification; a mismatch is an integrity incident requiring controlled investigation, not an automatic overwrite or silent retry.

Record attributable, timestamped audit events for evidence receipt, access where appropriate, investigation, supporting-information additions, proposals, approvals/rejections and final resolution. Corrections are separate linked records and must not replace the original payload. Enforce least-privilege access, business isolation and data minimization; routine views should mask unnecessary customer/payment data.

**Security limitation:** A plain hash is a change detector, not submitter authentication, a digital signature or proof against a privileged actor who can alter both payload and stored hash. Continue to rely on authenticated sessions, enrolled-device controls and server authorization. Evaluate protected/independently retained audit checkpoints or storage separation for privileged-administrator tampering before production; do not introduce blockchain absent a justified requirement.

**Still open:** canonicalization rules and versioning, metadata schema, hash algorithm agility, verification cadence and alert workflow, protected audit storage/checkpoints, administrator access controls, retention and recovery. This decision does not authorize implementation.

## Audit log protection (DEC-027)

**Owner-approved direction:** Audit records are append-only for ordinary application workflows. Existing audit events must not be edited or deleted through normal business functions; corrections are separate linked events with their own actor, timestamp and reason. Enforce this through application architecture and database-level permissions so ordinary application accounts lack update/delete authority over audit records. UI restrictions alone are not sufficient.

For the initial design, PostgreSQL remains the operational audit store so audit events can be coordinated with the business actions they describe. Protect against database incidents and some privileged-access risks through separately controlled backups/archive, periodic cryptographic integrity verification and protected checkpoints. Monitor and attribute sensitive audit access and exports, permission changes, verification activity and unauthorized modification attempts.

**Threat boundary:** Append-only application behavior and restricted database roles do not make records invulnerable to a sufficiently privileged infrastructure/database administrator. Independent copies/checkpoints and controlled administrator access are needed to reduce that risk; no single hash or backup should be represented as absolute tamper-proofing.

**Still open:** archive provider and separation of duties, checkpoint/signing or equivalent protection design, verification cadence, privileged-administrator controls, access-monitoring event taxonomy and response, retention/legal holds, key custody, recovery and restore testing. Choose the archive mechanism after deployment architecture, risk and cost evaluation. This decision does not authorize implementation or production deployment.

## Audit failure handling (DEC-028)

**Owner-approved direction:** Critical business actions that require an audit event must fail closed if that required event cannot be persisted. Where the action and audit event are in the same database transaction boundary, they must commit atomically; audit-write failure rolls back the business action. Ordinary users and ordinary application workflows cannot disable or bypass required audit logging.

A failure in the independent archive/backup destination after the operational audit event has committed is handled separately: retain the local event, record archival as pending/failed, retry safely and alert the owner if failure persists. Do not reverse a valid committed business action solely because its later archive copy is temporarily unavailable.

**Still open:** critical-action classification, cross-service/outbox behavior, retry/backoff, alert thresholds, degraded-mode policy, archive recovery and operational runbooks. This decision does not authorize implementation or production deployment.



## Independent audit archive and recovery architecture (DEC-029)

**Owner-approved direction — Option B:** retain PostgreSQL as the operational audit store and add a separately controlled protected archive, durable/idempotent asynchronous delivery, periodic cryptographic integrity checkpoints and a documented owner-authorized recovery process. Archive and signing administration must be separated from ordinary application/database permissions. Private signing-key material must not be stored in application configuration, source control or the operational database.

The archive stores original event envelopes under stable event identities. Delivery retries reuse the same identity and canonical content; duplicate identical deliveries return the original logical receipt, while the same identity with different content is quarantined for investigation. Signed manifests should identify the covered event range/count, digest metadata, previous checkpoint reference and signing-key identifier. Verification failures preserve evidence and raise an incident; they do not trigger automatic overwrites.

A hash or signed checkpoint is not an absolute guarantee against compromise of all trusted copies or signing credentials. Maintain authenticated sessions, least privilege, business isolation, protected key lifecycle, independent database backups and monitored administrative access. The archive is an additional evidence and recovery layer, not a substitute for database backup/point-in-time recovery.

Recovery requires controlled restoration, signature/digest and sequence verification, reconciliation of missing/duplicate/conflicting event identities, linked recovery records and owner authorization before affected workflows resume. Never replay archived audit events as business commands or recreate financial/inventory transactions merely to reconcile counts.

**Still open:** provider/region, immutability/retention-lock mechanism, retention and legal holds, canonicalization/sequence design, signature and key lifecycle, administrator separation/emergency access, verification cadence, alert/retry settings, recovery objectives, cost and runbooks. DEC-029 does not authorize implementation, provider selection, production migrations, retention activation or deployment. See [Audit Archive and Recovery Specification](23-audit-archive-and-recovery-specification.md).


## Offline synchronization lifecycle security requirements (DEC-030)

The owner approved distinct synchronization states and server-authoritative acceptance. The API must validate authenticated session, enrolled-device lifecycle status, user permissions, business/location scope, stable operation identity, payload integrity and dependencies before applying effects. Revoked devices cannot submit new operations for acceptance. Exact duplicate identity/content is idempotent; altered-content identity reuse is an integrity incident. Unknown outcomes require server outcome lookup before retry. Original payload/evidence is preserved and corrections are linked, not destructive edits.

Cashier, manager and owner conflict-resolution boundaries remain those approved in DEC-024; DEC-030 grants no new permission. Payment verification is independent from synchronization status. Local queue data and conflict evidence require role-based access, data minimization and protection against unauthorized disclosure. Exact IndexedDB protection, key custody, retention and recovery/export controls remain open security/privacy decisions. See document 24. No implementation or production deployment is authorized.


## Offline queue data separation and privacy (DEC-031)

The owner approved logical separation between immutable original operation/payload, dependency records, mutable processing metadata, and server outcome/linked resolution records. This separation supports integrity verification and prevents retry/status updates from rewriting original evidence. Queue envelopes may contain user, device and business identifiers; payloads may contain customer and payment-related information. Collect and expose only what is necessary, role-restrict access, and minimize diagnostic copies. Local encryption, key custody, browser/device compromise response, exact retention and field-level access are still sensitive open decisions requiring separate review and explicit approval. See document 25. No implementation is authorized.

## DEC-035 — Dependency failure, cancellation and recovery

Approved control requirements:
- Preserve failed prerequisite operations, dependent operations, dependency declarations and evidence; do not cascade-delete or silently cancel.
- Represent corrections and cancellations as separate, attributable records/events linked to the original operation.
- Revalidate every dependent operation after prerequisite correction before allowing it to proceed.
- Prevent ordinary clients or roles from silently rewriting submitted dependency declarations.
- Enforce existing role boundaries for investigation, approval and exceptional recovery; elevated payment, financial, inventory-integrity, security and privacy exceptions remain owner-authorized unless explicitly delegated.
- Ensure audit evidence captures actor, operation identities, dependency context, reason, decision and outcome while minimizing sensitive data.

Detailed authorization keys, cancellation eligibility, evidence requirements and recovery procedures remain open.


## DEC-038 — Cancellation workflow security controls

The owner approved the cancellation request and approval workflow in [Document 31](31-cancellation-request-and-approval-workflow.md). Enforce existing role boundaries and server-side authorization at request, approval and execution. A request alone must never cancel an operation. Revalidate status, eligibility, dependencies and authorization immediately before execution; changed facts require renewed review. Preserve attributable request/approval/rejection/execution evidence while minimizing sensitive data. No new permission delegation is implied. Exact permission keys, separation-of-duties rules and approver mapping remain open.


## DEC-040 — Notification security and privacy controls

The owner approved the cancellation notification safeguards in [Document 33](33-cancellation-workflow-notifications-and-reminders.md). Recipients must be authorization- and business-scope checked; access must be re-evaluated when a request link is opened. Previews minimize customer/payment information and exclude credentials, tokens and unnecessary personal data. Notification interactions cannot execute cancellation decisions. Delivery is idempotent and failures do not alter business state. Channel-specific privacy, consent and retention remain open.


## DEC-041 — Notification channel security and privacy

The owner approved in-app notifications as the mandatory Phase 1 channel, with email deferred to a separately reviewed Phase 2 and SMS/push deferred to possible Phase 3 only if justified. In-app and any future external notifications must remain informational, role- and business-scoped, privacy-minimized and idempotent. Linked views must re-evaluate authorization at access time. Before enabling email, SMS or push, separately assess recipient verification, consent/preferences, content minimization, provider access to data, delivery metadata, retention, failure handling and cost. Do not include credentials, tokens, full payment details or unnecessary personal data. External channel providers and integrations are not approved by DEC-041.


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.


## DEC-049 — Field-level visibility controls

Apply the approved role-specific owner-unavailability matrix in document 42. Server responses must be field-filtered by current identity, permission and business/shop scope; do not rely on hiding sensitive fields in the client. Account-security details remain behind a separate specifically authorized security workflow, including for owners. Recheck access on linked views and protected requests; audit access to protected details. Visibility must not grant workflow authority. Acceptance coverage is planned, not executed.


## DEC-050 — Expected-return-time disclosure control

The owner-controlled sharing preference in document 43 must be enforced server-side. When disabled, the scheduled end time must not be sent to manager clients. Cashier responses never include it. Recheck current role, business/shop scope and sharing preference on every read and linked-view access; prevent stale cache disclosure; audit preference changes and protected access. Personal reasons and sensitive account-security information remain separately restricted. Disclosure grants no workflow authority.


## DEC-051 — Privacy-preserving default

For every new owner-unavailability declaration, expected-return-time sharing must default to false on the server, including when the client omits the field. The scheduled time must not be sent to manager clients unless the owner explicitly enables sharing for that declaration and the manager is currently authorized within scope. Cashiers never receive it. Recheck authorization and preference on every read/link, prevent stale cache disclosure, and audit preference changes/protected access. See document 44.


## DEC-052 — Audience enforcement

Expected-return-time sharing is disabled by default. When explicitly enabled, the owner chooses all authorized managers in scope or selected eligible managers. Server-side filtering is mandatory. Recheck current role, permission, account status, business/shop scope, declaration setting and selected audience on every read/link. Remove access immediately when a manager is removed or loses eligibility; prevent stale-cache and notification-preview disclosure. Cashiers never receive the time. Audit audience changes and protected access. See document 45.


## DEC-053 — Selected-manager eligibility loss

Immediately stop expected-return-time disclosure when a selected manager loses current role, permission, account eligibility or business/shop scope. Do not automatically substitute another manager. Notify the owner through the approved in-app channel, without sensitive account-security details. Restored eligibility must not silently restore access; require owner confirmation/reselection. If no selected eligible managers remain, disclose to no manager. Managers cannot change the audience while the owner is unavailable. Audit eligibility observation, notification outcomes and owner changes. See document 46.


## DEC-054 — No backup preselection in initial release

Do not support backup-manager nominations or automatic substitution for expected-return-time disclosure in the initial release. On selected-manager eligibility loss, revoke access and notify the owner; only the owner may manually update the audience. Owner unavailability does not transfer audience control. See document 47.
