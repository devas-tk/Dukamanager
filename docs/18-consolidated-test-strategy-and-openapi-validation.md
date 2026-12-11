# 18 — Consolidated Test Strategy and OpenAPI Validation Plan

**Status:** Milestone 2.6 design draft. This document defines planned verification and CI gates. It is not evidence that tests have run, that an OpenAPI document exists, or that implementation is authorized.

## 1. Purpose and principles

The strategy must demonstrate that Dukamanager preserves business, inventory, payment, security and recovery invariants under normal operation, retries, concurrency and connectivity failure.

1. Test observable business outcomes as well as domain logic.
2. Enforce critical invariants in application behavior and PostgreSQL constraints.
3. Test authorization at the API boundary; hiding a UI control is not authorization.
4. Use deterministic clocks, identifiers and fixtures.
5. Use real PostgreSQL for database-specific behavior; an in-memory substitute cannot prove locks, constraints, transactions or migrations.
6. Simulate external providers in CI. Use sandbox credentials only in an approved isolated environment.
7. Distinguish planned tests, executed results and production operational evidence.
8. Trace every approved requirement to test cases and recorded evidence.

## 2. Test levels

| Level | Scope | Required use |
|---|---|---|
| Static | Formatting, analyzers, type checks, dependency and secret scanning | Every pull request |
| Unit | Calculations, validation, state transitions, permissions and domain rules | Every pull request |
| Component | Application services, adapters, workers and sync decision logic | Every pull request |
| Database integration | PostgreSQL constraints, transactions, locks, migrations, uniqueness and rollback | Pull request and scheduled CI |
| API integration | HTTP contracts, authentication, authorization, errors, pagination and idempotency | Every pull request |
| Contract | OpenAPI, JSON fixtures, provider adapters and event schemas | Every pull request once implemented |
| Browser/PWA | POS, IndexedDB queue, reconnect and responsive workflows | Main branch and release candidate |
| Security/privacy | Tenant isolation, privilege escalation, CSRF, sessions, logging and exports | Pull request smoke checks and deeper scheduled checks |
| Concurrency/fault | Overselling, duplicate commands, callback replay, sequence allocation and worker crashes | Scheduled CI and release candidate |
| Performance/recovery | Load, contention, backup restore, health and operational recovery | Before production and on a schedule |
| Acceptance | Owner-visible business workflows | Owner review before implementation completion and release |

## 3. Requirement traceability catalogue

These stable planning IDs must be mapped to named automated or manual test cases.

| Area | Trace IDs | Minimum outcome |
|---|---|---|
| Authentication and roles | AUTH-01–08 | Authentication, session lifecycle, role matrix, owner-role safeguards and deny-by-default |
| Business isolation | TEN-01–05 | No cross-business access through IDs, filters, nested resources or payloads |
| Catalog and units | CAT-01–06 | SKU/barcode uniqueness, unit conversion and immutable conversion snapshots |
| Inventory | INV-01–12 | No negative stock, complete movements, approved adjustments and concurrency integrity |
| Purchasing | PUR-01–09 | Partial receipts, accepted/rejected quantities, landed-cost allocation and weighted average |
| POS and sales | POS-01–12 | Server totals, discounts, tax snapshots, payment completeness and receipt numbering |
| Payments | PAY-01–10 | Pending M-Pesa, trusted verification, callback deduplication and timeout reconciliation |
| Offline sync | OFF-01–12 | Durable queue, replay safety, payload mismatch conflicts and explicit review states |
| Returns and refunds | RET-01–08 | Original-sale linkage, inspection, return quantity limits and refund state integrity |
| Cashier shifts | SHIFT-01–07 | Opening float, persisted movements, expected close and discrepancy review |
| Finance and reports | FIN-01–08 | Revenue, cash, COGS, purchases and expenses remain distinct and reconcile |
| Tax and receipts | TAX-01–08 | Unique official numbers, provisional offline references and tax snapshots |
| Audit and outbox | OPS-01–09 | Audit integrity, atomic outbox, idempotent consumers and dead-letter visibility |
| Recovery | REC-01–06 | Backup integrity, restore evidence and measured RPO/RTO |

Every requirement in the approved specifications must map to one or more trace IDs and test cases. A requirement is not verified without recorded evidence.

## 4. Critical test scenarios

### 4.1 Identity, permissions and tenant isolation
- Unauthenticated protected requests return the documented error.
- Test every role against allowed and denied actions in document 07.
- Managers can create staff accounts but cannot grant or transfer the owner role.
- Cashiers cannot approve refunds, stock adjustments, user administration or business-wide financial reports unless a separately approved permission permits it.
- Changing business, shop, product, sale, supplier, receipt or shift identifiers never exposes another business's data.
- Test object-level access for reads, writes, exports, nested resources and background-job status.
- Test session rotation, revocation, expiry and CSRF after the identity policy is approved.
- Logs and errors never disclose credentials, tokens, secrets or unnecessary personal data.

### 4.2 Catalog, units and inventory
- SKU/barcode uniqueness is enforced within the approved business scope.
- Invalid, zero and negative unit-conversion factors are rejected.
- Sales and receipts use stable conversion snapshots; later product edits do not rewrite posted history.
- Two concurrent sales competing for the last units cannot both succeed.
- Each posted stock change has an attributable movement in the same transaction.
- Unaccepted receipt quantities never enter inventory.
- Stocktake variance requires reason and approval; stale counts cannot overwrite newer movements.
- Batch quantity balances plus explicitly unbatched quantity reconcile to one product/location valuation pool. Verify Hybrid FEFO chooses the earliest-expiring eligible batch, spills into later-expiring batches when required, uses oldest-received-first for no-expiry products, and excludes expired, quarantined, damaged and closed/depleted batches. Verify authorized overrides require a reason and cannot select ineligible or insufficient stock.
- Effective-dated price versions do not overlap; concurrent price changes return explicit conflicts.

### 4.3 Purchasing and valuation
- Partial delivery preserves ordered, received, accepted and rejected quantities separately.
- Only accepted quantity affects stock and valuation.
- Landed-cost allocations reconcile to the receipt total after deterministic rounding.
- Concurrent receipts produce the same result as a valid serialized execution.
- Supplier invoice settlement alone does not change stock quantity or average cost.
- Test precision boundaries, tiny residuals, zero quantities and rounding remainders.
- Multiple batches contribute to one product/location weighted-average pool; accepted receipt cost snapshots remain immutable after later supplier price changes.

### 4.4 Sales, tax and receipts
- Server-calculated totals are authoritative; client-submitted totals cannot override them.
- Proportional order discounts reconcile exactly to the order discount.
- Tax-inclusive, tax-exclusive, exempt and zero-rated cases use approved fixtures.
- Posted lines preserve unit, quantity, normal price-version ID, applied price/promotion, discount, tax, product/location cost snapshot and calculation versions.
- Later price, promotion, tax or supplier-cost changes never rewrite completed-sale snapshots.
- Promotion discount is counted once within the overall discount allocation.
- A completed sale requires the required confirmed tender amount.
- Completed sales cannot be edited or hard-deleted; pre-completion voids retain reasons and audit events.
- Concurrent official receipt issuance produces unique numbers.
- Offline provisional references are never represented as official statutory receipt numbers.
- Statutory receipt and cancellation tests remain provisional until the KRA/eTIMS route is confirmed.

### 4.5 M-Pesa and provider workflows
- Initiation creates a pending attempt and cannot itself complete a sale.
- Invalid authenticity evidence, wrong amount/currency, unknown reference or wrong merchant scope cannot confirm payment.
- Duplicate provider events produce one durable outcome and one payment confirmation.
- Timeout/lost response remains pending or unknown and is reconciled before another charge.
- Refund/reversal has its own state and idempotency identity; original payment history remains intact.
- CI uses provider simulators or approved sandbox fixtures, never production credentials or live-money transactions.

### 4.6 Offline POS
- Queued operations survive refresh and supported network interruptions.
- Same operation ID and same canonical payload returns the original outcome without duplication.
- Same ID with a changed payload returns a conflict and creates no second effect.
- Stale price, insufficient stock, inactive product, revoked device and expired queue return explicit states/reason codes.
- Client never silently edits submitted values or treats pending M-Pesa as confirmed.
- Duplicate tabs and concurrent sync attempts do not duplicate operations.
- Queue expiry, offline eligibility and lost-device recovery remain blocked pending owner/security approval.

### 4.7 Returns, refunds and shifts
- Concurrent returns cannot exceed original sold quantity.
- Inspection disposition controls restocking; damaged/write-off items do not increase saleable stock.
- Expired-batch inspection and quarantine do not decrement stock or valuation.
- Supplier return remains non-posting until supplier acceptance and physical dispatch are recorded; dispatch posts one linked negative movement.
- Write-off requires the dedicated owner-controlled approval permission and a mandatory reason; posting atomically creates one negative movement and one Phase 1 operational loss record.
- Partial and concurrent disposition actions cannot exceed the remaining batch quantity; residual stock remains quarantined and non-saleable.
- Duplicate idempotent requests do not duplicate movement, value reduction, loss record, audit event or outbox event.
- Supplier credit is not inferred from supplier acceptance; any credit/settlement is recorded separately.
- Managers can inspect expired batches only with the inspection permission; supplier-return proposal/dispatch is separately permission-checked; write-off approval is owner-only by default and is never inherited from generic stock-adjustment approval.
- A supplier acceptance quantity greater than zero and no greater than the proposal is persisted; only that accepted quantity may be dispatched, and any unaccepted remainder stays quarantined.
- Accepted resaleable returns use the original cost snapshot.
- Refund approvals follow role/limit rules and provider confirmation where required.
- Expected shift cash is calculated from persisted movements, not client totals.
- Shift close serializes with cash movements; repeated close returns the original outcome or a clear conflict.
- Manager review adds a decision without overwriting the original count.

### 4.8 Transactions, idempotency and outbox
- Inject failures before commit and prove all related records roll back.
- Simulate commit success followed by response loss; same-key retry returns the original result.
- Same idempotency key with a changed canonical payload is rejected.
- Concurrent first balance creation cannot create duplicate scoped balances.
- Outbox insertion is atomic with its business transaction.
- Simulate publish success followed by worker crash; consumer deduplication prevents duplicate effects.
- Dead-lettered events remain visible and require authorized recovery.
- Execute all 16 concurrency/fault scenarios listed in document 17 as named tests.

## 5. OpenAPI validation plan

### 5.1 Contract source of truth
- Maintain a versioned OpenAPI 3.x document generated from or checked against ASP.NET Core API metadata.
- Generation must be deterministic for the same source revision and configuration.
- The release contract describes implemented release routes only. Representative routes in document 10 are not proof that endpoints exist.
- Do not invent Daraja or eTIMS schemas; use the approved provider documentation and integration route.

### 5.2 Required operation metadata
Every implemented operation must describe:
- HTTP method and versioned path.
- Authentication scheme and required permission.
- Path, query and header parameters, including pagination and idempotency headers.
- Request schema, required fields, formats, bounds and validation.
- Success and error status codes with response schemas.
- Stable error code, correlation ID and safe field-level errors.
- Idempotency, concurrency and state-transition preconditions.
- Sensitive-data classification and fields that must never be returned.
- Examples for success, validation failure, permission denial, conflict and pending-provider outcomes.

### 5.3 Schema conventions
- UUID resource identifiers.
- ISO 8601 date-time values with UTC offsets; server timestamps are authoritative.
- Money as decimal strings, consistent with document 10; precision and scale must be explicit.
- Bounded quantities and rates using approved decimal precision.
- Documented enums, pagination limits and stable ordering.
- Explicit distinction between omitted, null and empty values for PATCH.
- Consistent error envelope.
- No password hashes, session secrets, provider credentials, raw authentication tokens or stack traces in responses.

### 5.4 Automated OpenAPI CI gates
1. Generate the contract from the built API.
2. Validate it against the selected OpenAPI version/schema.
3. Fail on duplicate operation IDs, unresolved references, invalid schemas or undocumented response types.
4. Compare against the reviewed baseline and require review for breaking changes.
5. Validate API integration fixtures against request/response schemas.
6. Verify protected operations declare authentication and authorization metadata.
7. Ensure every implemented route is documented and every documented release route is intentionally implemented.
8. Publish the validated contract as a versioned build artifact.
9. Generate client SDKs only from the validated contract and test them against the API.
10. Report validation as passed only after generation and all checks execute successfully.

### 5.5 Compatibility policy
Additive optional fields and endpoints may be compatible but still require review. Removing or renaming fields, changing types, formats, validation, enum meaning, status codes, idempotency or state behavior is potentially breaking. Breaking changes require an API versioning and migration plan. Snapshot diffs support review but do not prove semantic compatibility.

## 6. Test data and environments

- Use synthetic businesses, users, products, suppliers, sales and payment events.
- Never copy real customer or employee data into test environments.
- Seed multiple isolated businesses and the owner/manager/cashier role matrix.
- Use deterministic tax, currency, timezone, rounding and provider fixtures.
- Use isolated PostgreSQL databases/schemas and apply the real migration chain.
- Reset test data without bypassing the constraints under test.
- Control browser IndexedDB and service-worker state for offline tests.
- Keep sandbox credentials in an approved secret store; simulators are preferred for ordinary CI.
- Separate local, CI, provider sandbox, staging and production environments.
- Record dependency versions, migration version, application commit and test run identifier.

## 7. CI and release gates

### Pull request
- Formatting, compiler/type checks and static analyzers.
- Unit and component tests.
- PostgreSQL integration tests for changed modules and critical invariants.
- API authorization and tenant-isolation smoke tests.
- OpenAPI generation/schema validation once the API exists.
- Dependency and secret scanning.
- Whitespace/diff validation.

### Main branch and scheduled CI
- Full suite and migration-from-empty-database test.
- Browser online/offline workflows.
- Full permission matrix and tenant-isolation suite.
- Concurrency and fault-injection tests.
- Provider simulator contracts.
- Deeper security checks and performance trend tests.

### Release candidate
- Critical/high defects resolved or explicitly risk-accepted by the owner.
- Acceptance scenarios signed off.
- OpenAPI reviewed and published.
- Daraja onboarding/sandbox and callback validation complete for enabled features.
- KRA/eTIMS route and statutory receipt requirements confirmed.
- Privacy, hosting, retention, access and incident-response decisions approved.
- Backup restore drill completed with measured RPO/RTO.
- Monitoring, alerts, support ownership and recovery runbooks exercised.
- Migration and recovery plan reviewed.
- Separate owner authorization to implement and separate production-release approval recorded.

## 8. Evidence and result reporting

Every execution record must include test ID, trace ID, objective, expected invariant, environment/dependency versions, application commit, migration version, result, evidence reference, defect/severity and reviewer/date for manual checks.

Use only these statuses:
- **Passed:** executed and met its assertion.
- **Failed:** executed and did not meet its assertion.
- **Blocked:** could not run because a decision, dependency or environment is unavailable.
- **Not run:** planned but not executed.

Blocked and not-run tests must never be reported as passed. Unit-test success alone does not establish production readiness.

## 9. Decisions that block final assertions

1. **Phase 1 financial activity:** source-event identity, idempotency, immutable snapshots, reversal links, status/date-basis reporting and reconciliation invariants are selected by document 21 and must be tested. Phase 2 double-entry posting invariants remain deferred until separately authorized.
2. Offline batch-selection and disposition behavior; the online expired-stock disposition workflow is specified under DEC-015 in documents 13, 15 and 17.
3. Offline eligibility, expiry, stale-data handling and lost-device recovery.
4. Daraja onboarding, supported payment/refund flows and callback verification.
5. KRA obligations, eTIMS applicability, approved route and statutory receipt/cancellation rules.
6. MFA, session duration, inactivity, concurrent sessions and account recovery.
7. Privacy data inventory, lawful basis, notices, retention/deletion, hosting region and processor terms.
8. Idempotency/audit retention and archive/deletion behavior.
9. Owner-configured monetary/quantity approval thresholds.
10. Performance targets, load profile, alert thresholds and operational ownership.
11. Rounding and accounting treatment for partial refunds, tax reversals and residual allocations.

Tests affected by an unresolved decision remain blocked or provisional until the owner and relevant qualified external party approve the policy.

## 10. Milestone outcome and next gate

Milestone 2.6 establishes the consolidated test strategy, traceability catalogue, critical scenario inventory, CI gates and OpenAPI validation plan. It does not claim that the API exists, an OpenAPI file has been generated, tests have run, or external integrations have been validated.

**Next design milestone:** complete the remaining owner decisions and cross-document consistency review, prioritizing pricing/promotion edge cases, offline-risk policy, identity security, privacy/hosting and external tax/payment validation. The staged financial model is approved; Phase 1 operational financial activity tests remain required, while Phase 2 accounting tests are deferred. Expired-stock disposition mechanics and tests must follow DEC-015.

**No implementation authorization:** this document does not authorize application code, production database migrations, live provider calls or deployment. Those require completed design review and separate explicit owner authorization.

## Expiry-warning acceptance scenarios

- A tracked batch generates warnings at each configured threshold (default 30, 14 and 7 calendar days) using the configured shop-local date.
- Business-level threshold changes are honored without changing historical warning records.
- A batch with no expiry date on an expiry-tracked product is surfaced as a data-quality issue and is not silently treated as a no-expiry batch.
- Each batch/threshold combination is idempotent under retries and concurrent workers.
- Alerts include product, batch, remaining quantity, expiry date and days remaining, and are visible only to authorized business users.
- Depleted or closed batches do not generate misleading available-stock warnings.
- Warnings do not alter prices, stock quantities, valuation, FEFO allocation or sale eligibility.
- Sale completion still rejects expired batches even if an alert was not generated or delivered.
- Expired batches remain visible and quarantined pending manager inspection.
- Supplier-return records reference the original receipt and batch, preserving original purchase history.
- Write-offs require an authorized approver and reason; inventory quantities/value and Phase 1 operational loss records reconcile atomically.
- Partial disposition leaves remaining quantity visible and non-saleable.
- Replayed or concurrent disposition requests cannot duplicate stock or financial effects.
- No disposition path silently deletes stock or automatically writes it off.

## Security threat-model verification scenarios

These scenarios trace the preliminary threat register in document 16 to required test evidence. They are planned acceptance tests; no execution is implied.

- **Device lifecycle authority (DEC-016):** owner can enroll, replace, suspend and revoke devices; manager and cashier attempts are denied; revoked devices cannot sync new operations; each lifecycle action is auditable.
- **Authentication/session:** invalid credentials do not reveal account existence; throttling is applied; logout, password reset, account disablement and confirmed compromise revoke applicable sessions under the approved session policy.
- **Tenant isolation:** for each business-owned endpoint, substitute identifiers belonging to another business and verify no read, mutation, export or existence disclosure.
- **Authorization:** test every permission positively and negatively; verify owner-role assignment remains owner-controlled and expired-stock write-off approval is denied unless the dedicated permission is explicitly granted.
- **Approval separation:** where the approved workflow requires independent approval, verify the requester cannot approve their own action; verify rejected actions create no stock or financial effect.
- **Device compromise:** suspend/revoke a device and verify new sync submissions are rejected; preserve unresolved local/server queue evidence for controlled recovery without accepting untrusted operations.
- **Browser exposure:** inspect browser storage, URLs, logs and error responses to confirm that passwords, session tokens, provider secrets and unnecessary personal data are absent.
- **CSRF and browser policy:** state-changing cookie-authenticated requests without valid anti-CSRF evidence are rejected; deployed responses include reviewed security headers and CSP.
- **Idempotency and tampering:** identical offline operation replay returns its original durable outcome; altered payload under the same identity conflicts; client-supplied hashes are independently recomputed.
- **Provider-message integrity:** invalid authenticity evidence, mismatched payment details and duplicate provider event identifiers cannot create a confirmed payment or duplicate financial effect.
- **Atomicity and concurrency:** inject failures around stock, valuation, receipt, payment, audit and outbox writes; verify rollback or durable retry behavior leaves no partial business effect.
- **Audit protection:** ordinary application roles cannot edit or delete audit records; sensitive operations record actor, target, timestamp, outcome and correlation ID without storing secrets.
- **Backup and recovery:** verify backup encryption/access restrictions and perform isolated restore exercises; record actual recovery point, elapsed restore time and integrity checks.
- **Privacy and exports:** verify report/export access by role, business scope and audit event; validate retention/deletion behavior only after the owner and qualified privacy/legal reviewer approve the schedule.
- **Dependency and deployment controls:** run dependency/vulnerability and secret-scanning checks in CI; confirm production runtime identities do not hold schema-owner privileges.

A scenario is **Blocked** if its required policy, test environment, provider fixture or reviewer approval is unavailable. Never convert a design requirement into a Passed result without recorded execution evidence.


## Lost/replaced POS device recovery acceptance scenarios (DEC-017)

These are required tests; they are not reported as executed.

- Revoke a device and verify subsequent synchronization submissions from it are rejected.
- Verify transactions durably committed before revocation remain visible with their original operation and receipt references.
- Attempt to import a locally queued operation on a replacement device; verify it remains pending review and is not accepted automatically.
- Verify owner authorization is required before recovery review can reach an accept/reject decision.
- Replay a server-committed operation and verify the original durable result is returned without duplicate sale, payment, stock movement or receipt.
- Change a payload while reusing its original idempotency identity and verify conflict/rejection.
- Attempt cross-business, cross-location and cross-device identity substitution and verify rejection.
- Simulate crashes during recovery acceptance and verify audit and business effects remain atomic and idempotent.
- Mark an unverifiable operation unresolved and verify it remains visible with reason and evidence; verify no automatic deletion or recreation workflow.
- Enroll a replacement device and verify it receives a new device identity and does not inherit the revoked device's status or trust.


## Offline/server conflict-resolution acceptance scenarios (DEC-018)

These scenarios are required; they have not been executed merely by being documented.

- Submit an exact duplicate operation with identical stable identity and content; verify the original durable result is returned and no duplicate business effects occur.
- Reuse an operation identity with changed content; verify rejection/quarantine and no mutation of the original record.
- Submit stale offline sale, payment, refund and inventory operations that conflict with newer server state; verify no last-write-wins overwrite.
- Verify server-side authorization and current business rules are re-evaluated during sync and conflict resolution.
- Verify a manager can resolve only conflict categories explicitly granted to the manager role and cannot bypass payment verification, financial controls or security restrictions.
- Verify elevated financial/security conflicts are escalated and cannot be approved through ordinary manager permissions.
- Verify every review decision records evidence references, reviewer, reason, timestamp and outcome.
- Inject failures during conflict resolution; verify atomic rollback/retry and no duplicate financial or inventory effects.
- Verify corrections preserve original source records and use linked auditable actions.


## Offline synchronization ordering and interruption acceptance scenarios (DEC-019)

These scenarios are required and remain planned until executed with recorded evidence.

- Verify unauthenticated users and suspended/revoked devices cannot submit queued operations for acceptance.
- Verify authorization and required catalog/configuration version checks occur before dependent business operations are processed.
- Queue dependent operations and verify they are processed in dependency order.
- Verify a sale and its dependent payment/inventory/receipt effects cannot be partially committed by independent replay.
- Interrupt synchronization after a committed operation and verify its retry returns the durable prior result without duplicate effects.
- Interrupt before commit and verify the operation remains pending/queued and can be retried safely.
- Fail one operation and verify dependent operations are not silently discarded or accepted out of order.
- Verify independent operations proceed only when doing so cannot violate dependency or business-integrity rules.
- Verify accepted, pending, blocked, conflict and rejected states are accurately persisted and presented; client-side completion alone is not treated as server acceptance.
- Verify official receipt numbering and electronic-payment verification remain server-authoritative during offline synchronization.


## Offline queue prioritization acceptance scenarios (DEC-020)

These tests are planned and must not be marked passed until executed with evidence.

- Verify sales, payments and inventory-affecting operations are classified Critical; stock counts and purchase receipts Operational; non-critical notifications and analytics Informational.
- Verify a Critical payment cannot run before its dependent sale, even when the payment is otherwise ready.
- Verify a blocked/conflicted prerequisite keeps dependent operations blocked regardless of priority.
- Verify priority never bypasses authorization, idempotency, payment verification, stock/expiry validation, transaction atomicity or receipt sequencing.
- Verify independent operations can proceed only when their dependency graph and business invariants allow it.
- Verify lower-priority records are retained and are not silently discarded under sustained Critical or Operational traffic.
- Test fairness/starvation prevention, queue capacity, backpressure and batch limits once their detailed policies are approved.


## Retry and failure-handling acceptance scenarios (DEC-021)

These scenarios are planned; they are not passed until executed with recorded evidence.

- Simulate transient network/service failures and verify automatic retries use increasing delays and preserve the original operation identity.
- Submit a permanent validation/business-rule failure and verify unchanged automatic retries stop and a clear failure reason is recorded.
- Create a transaction conflict and verify it enters authorized review rather than automatic retry.
- Verify attempt counts, timestamps, failure categories and outcomes persist across process restarts.
- Reach the configured retry limit and verify automatic retries stop, the operation is quarantined, and its payload/evidence remains retained.
- Simulate a server commit followed by a lost response; retry the exact operation and verify the original result is returned with no duplicate sale, payment, refund, receipt or stock movement.
- Reuse an operation identity with changed content and verify conflict/rejection.
- Verify authorized users can inspect quarantined operations and unauthorized roles cannot resolve them.
- Verify retry exhaustion, quarantine or diagnostic cleanup never silently deletes the underlying business operation or audit evidence.


## Synchronization monitoring acceptance scenarios (DEC-022)

These scenarios are planned and require execution evidence before being marked passed:
- Verify queue views distinguish pending, accepted, blocked, failed and quarantined operations accurately.
- Verify pending-age warnings activate only at configured thresholds.
- Verify repeated failures and unresolved conflicts notify authorized staff and do not expose restricted details to unauthorized roles.
- Verify each POS device reports its last successful synchronization accurately.
- Verify the owner dashboard summarizes synchronization health across the business.
- Verify duplicate alert suppression prevents repeated identical notifications within the configured suppression policy.
- Verify threshold changes take effect according to the approved configuration rules.
- Verify alerts and monitoring never modify or approve sales, payments, refunds, inventory or financial records.
- Verify monitoring remains available without bypassing business isolation, authorization or audit controls.

## DEC-023 — Unresolved-operation retention acceptance scenarios

Planned tests must verify that quarantined sales, payments and inventory-affecting operations are not automatically deleted; supporting operation identity and investigation evidence remain available; approaching a configured retention limit generates an owner escalation before permitted archival/disposal; archival, resolution and authorized disposal are audited; and access to retained payloads follows role-based permissions and data minimization. Tests must also verify that retention or archival does not make an operation eligible for duplicate processing. Numeric schedules and detailed privacy/retention rules remain open pending legal and owner review. These are planned tests, not executed results.

## DEC-024 — Offline conflict authority acceptance scenarios

Planned tests must verify that cashiers can view only the status of their own submitted operations and provide explanations, but cannot approve or execute resolutions; managers can investigate and act only within explicitly granted permissions; owners can review all business cases and approve elevated resolutions; automated retry/classification cannot bypass required approval; elevated financial, payment-verification, inventory-integrity, security and privacy exceptions require owner authorization unless separately delegated; and every investigation/proposal/approval/rejection/resolution is audited. Tests must verify original operations remain preserved and corrections are linked, not silent edits. Exact permission keys and thresholds remain open. These are planned tests, not executed results.

## DEC-025 — Offline conflict evidence acceptance scenarios

The following are planned acceptance tests; they are not yet implemented or executed:
- A conflict case retains the original stable operation ID, device ID, submitted payload and payload hash.
- The recorded server rejection/conflict reason is linked to the exact case and relevant authoritative state evidence.
- Investigator identity, explanation, supporting evidence and proposal are attributable and timestamped.
- Where approval is required, the approver identity, decision and timestamp are recorded; unauthorized roles cannot approve.
- Final outcome references any linked corrective action without altering the original submission or source transaction.
- Exact replay remains idempotent and cannot duplicate the transaction or evidence-linked corrective effects.
- Case access is denied outside the authorized business/role scope; routine views and exports omit or mask unnecessary customer and payment data.
- Evidence remains available under the approved unresolved-operation preservation rules and any later approved retention/legal-hold policy.

Evidence schema, integrity protection, field-level access, redaction, retention and export details remain open design items. No implementation is authorized by this decision.

## DEC-026 — Evidence integrity acceptance scenarios

The following are planned acceptance tests; they are not yet implemented or executed:
- The original submitted payload is preserved and cannot be overwritten through ordinary application workflows.
- The stored SHA-256 digest is calculated from the documented deterministic canonical representation and records its algorithm/canonicalization versions.
- Recomputing the digest for an unchanged payload succeeds; changing any integrity-covered payload field causes verification to fail and creates an attributable integrity alert/case.
- A mismatch never causes the system to rewrite the original payload or stored digest automatically.
- Investigation notes, proposals, approvals/rejections and corrective actions are separate attributable events linked to the original evidence.
- Unauthorized users cannot access evidence outside their business/role scope; unnecessary customer/payment details are masked or excluded from routine views.
- Exact replay remains idempotent and cannot duplicate business effects or replace original evidence.
- Recovery and backup restoration preserve payloads, digest metadata and audit-event relationships so verification can be repeated.

Tests for privileged-administrator tampering must reflect the selected protected-audit/storage design once that design is completed. Canonicalization, verification cadence, mismatch escalation and protected storage remain open. These are planned tests, not evidence of implementation or execution.

## DEC-027 — Audit log protection acceptance scenarios

The following are planned acceptance tests; they are not yet implemented or executed:

- Ordinary application workflows cannot update or delete existing audit events; attempted changes are denied and attributable.
- Ordinary application database roles lack direct update/delete privileges on audit records; UI restrictions are not the only control.
- A correction creates a new linked audit event and preserves the original event unchanged.
- Required audit events are committed consistently with the business action within the applicable transaction boundary; failure behavior is explicit and tested.
- Separately controlled backups/archive preserve audit records and their relationships, and restore tests demonstrate recoverability.
- Periodic integrity verification detects a changed or missing integrity-protected record/checkpoint and raises an attributable alert without silently rewriting evidence.
- Sensitive audit views/exports, permission changes, verification activity and unauthorized modification attempts produce monitored audit events.
- Role/business isolation and data minimization apply to audit searches, views and exports.
- Tests explicitly consider privileged-administrator threats and document what the chosen independent archive/checkpoint controls can and cannot detect.

**Still open:** storage/checkpoint implementation, test fixtures, failure semantics, verification schedule, alert workflow, privileged-admin test model, retention and recovery details. These are planned tests, not evidence of implementation or execution. DEC-027 does not authorize implementation.

## DEC-028 — Audit failure acceptance scenarios

The following are planned acceptance tests; they are not yet implemented or executed:

- If a required audit event for a critical action cannot be persisted within the transaction, the business action rolls back and leaves no partial committed business state.
- A committed critical action has its required operational audit event.
- Ordinary users and application workflows cannot disable or bypass required audit logging.
- A temporary independent archive failure does not reverse a valid committed business action or delete its operational audit event.
- Failed archival remains visible, is retried without duplicate archive records, and triggers owner notification when configured persistence thresholds are exceeded.
- Recovery after an archive outage reconciles retained operational events with the protected archive and preserves event identity and ordering.
- Cross-boundary actions use a documented reliable delivery/outbox strategy so audit evidence is not silently lost.

**Still open:** exact critical-action list, cross-service failure semantics, retry/backoff, alert thresholds, degraded-mode tests and recovery runbooks. These are planned tests, not evidence of implementation or execution. DEC-028 does not authorize implementation.



## DEC-029 — Protected audit archive and recovery acceptance scenarios

The following are planned tests; they are not yet implemented or executed:

- Archive delivery survives worker restart and interruption without losing the durable pending record.
- Repeated delivery of the same event ID and canonical digest produces one logical archive record and returns the original receipt.
- Reuse of an event ID with altered content is quarantined and creates an attributable integrity alert; neither version is silently overwritten.
- Archive outage leaves operational audit evidence and pending delivery intact and does not reverse a valid committed business action.
- Lost acknowledgement is resolved by querying/retrying with the same event identity without duplicate archive records.
- Signed checkpoint manifests verify their declared event range, count, digest, prior-checkpoint link and signature.
- Altered, omitted, reordered or substituted archived events cause verification failure.
- Invalid signatures, unavailable signing service and key rotation/recovery are handled without marking unverified checkpoints as verified.
- Ordinary application/database credentials cannot administer protected archive retention or retrieve private signing keys.
- Sensitive archive access, export, permission changes, signing-key administration and recovery actions are attributable and monitored.
- Database restoration is reconciled against independent archive checkpoints without replaying archived audit events as business commands.
- Missing, duplicated or conflicting evidence remains unresolved until an attributable authorized decision is recorded.

**Still open:** provider test environment, retention/legal-hold behavior, canonicalization and digest test vectors, sequence scope, signing-key lifecycle, retry/alert thresholds, recovery objectives, privileged-administrator test model and operational runbooks. These are planned acceptance tests, not evidence of implementation or execution. DEC-029 does not authorize implementation or production migrations.


## DEC-030 offline synchronization lifecycle test coverage

Document 24 defines planned acceptance tests for durable local queueing; duplicate and altered-content submissions; commit/lost-response recovery; network interruption; invalid sessions and revoked devices; dependency ordering; safe independent branches; stock conflicts; permanent rejection; retry exhaustion/quarantine; payment-provider verification separation; role boundaries; linked corrections; device recovery; audit atomicity and archive outage handling. These are planned scenarios, not evidence of executed tests.

OpenAPI validation must eventually assert stable operation identity, explicit synchronization state, retryability/error classification, outcome lookup, dependency information and separation between synchronization status and domain/payment status. Exact schemas, status codes and automated coverage remain open. DEC-030 does not authorize implementation or production migration.


## DEC-031 offline queue structure — planned validation

Planned tests must prove that the original envelope and payload remain immutable while processing metadata changes; dependency references remain stable and valid; duplicate same-content submissions return the original outcome; altered-content reuse is detected; server outcomes and corrections are linked without overwriting originals; schema versions are handled explicitly; and diagnostics do not unnecessarily expose customer/payment data. IndexedDB durability, local privacy controls, queue capacity and recovery tests remain to be specified. These tests are planned, not executed. See document 25.


## DEC-032 dependency architecture — planned validation

Planned tests must cover valid prerequisite gating; missing and cross-business prerequisite rejection; unauthorized device/user scope; prohibited dependency types; cycle detection including concurrent cycle-creation attempts; dependents held when prerequisites are pending, blocked, conflicted, rejected or quarantined; release only after an allowed accepted outcome; safe independent-branch processing; atomic sale/inventory/financial effects; and separation of payment-provider verification from synchronization. API schemas must expose dependency references and blocked reasons. Tests are planned, not executed. See document 26.


## DEC-033 dependency enforcement — planned tests

Planned tests must verify all three approved types (`requires_accepted_operation`, `requires_domain_record`, `requires_resolution`); reject unsupported types and incompatible operation relationships; enforce foreign keys, unique edges, no self-reference and same-business scope; reject direct and indirect cycles, including concurrent cycle-creation attempts; keep dependents blocked when prerequisites are pending, rejected, conflicted or quarantined; and ensure atomic domain effects are not split into independent queue operations. These tests are planned, not executed. See document 27.


## DEC-034 graph limits and concurrency — planned validation

Planned tests must enforce maximum 20 direct prerequisites, chain depth 25, 100 new operations per sync batch and 500 new dependency edges per batch; reject over-limit submissions without truncating/deleting original queue records; enforce one active mutating sync operation per POS device and no more than two independent mutating operations per business at launch; coordinate same-resource stock, payment/refund, receipt-sequence, cash-shift and purchasing conflicts; allow safe independent branches; demonstrate fairness and backpressure; and prove dependency order is never bypassed by parallelism or priority. These are planned tests, not executed. Any future increase requires load/concurrency/recovery/security evidence. See document 27.

## DEC-035 — Required validation scenarios

Planned tests (not yet implemented or executed):
- A rejected prerequisite leaves all dependents blocked and preserves every original record.
- No automatic cascade deletion or cancellation occurs after prerequisite failure.
- A correction creates a new linked operation and does not alter the original payload or digest.
- A corrected prerequisite does not release dependents until each dependent passes its own revalidation.
- Explicit cancellation is permission-checked, attributable, reasoned where required, idempotent and auditable; the original operation remains queryable.
- Unauthorized attempts to rewrite submitted dependency declarations are rejected and audited.
- Role boundaries prevent cashiers from approving resolutions and prevent managers from resolving elevated exceptions without explicit delegation.
- Interrupted/retried resolution requests do not duplicate cancellation, correction or business effects.


## DEC-037 — Cancellation eligibility acceptance coverage

Add planned tests for the approved operation-specific eligibility matrix in [Document 30](30-operation-specific-cancellation-eligibility-matrix.md): eligible versus restricted operation categories; unknown-outcome lookup before cancellation; accepted-operation immutability and linked corrections; authoritative payment/refund provider-state checks; dependency impact without cascade; permission and owner-escalation boundaries; idempotent retries/interruption; preservation of original payload, digest and evidence; and required audit failure behavior. These tests are planned, not executed. Exact subtype rules and contracts remain open.


## DEC-038 — Cancellation request/approval acceptance coverage

Add planned tests for [Document 31](31-cancellation-request-and-approval-workflow.md): request submission does not itself cancel; unknown-outcome lookup; eligibility and dependency-impact checks; permission and approval gates; elevated owner-approval boundaries; immediate pre-execution revalidation; stale-fact rejection/re-review; attributable request/approval/rejection/execution audit events; idempotent retries/interruption; and required audit persistence failure. Tests are planned, not executed. Exact API/state and permission contracts remain open.


## DEC-039 — Request withdrawal/expiry acceptance coverage

Add planned tests for [Document 32](32-cancellation-request-withdrawal-and-expiry.md): authorized versus unauthorized withdrawal; withdrawal/expiry closing only the request; no automatic cancellation or dependency release; fresh request identity and fresh approvals; no withdrawal after durable execution; concurrent withdrawal/expiry/execution race safety; idempotent expiry retries; preserved request/approval history; and required audit persistence. Tests are planned, not executed. Numeric expiry policy and exact API/state contracts remain open.


## DEC-040 — Cancellation notification acceptance coverage

Add planned tests for [Document 33](33-cancellation-workflow-notifications-and-reminders.md): event-to-recipient mapping; authorization-scoped visibility; privacy-minimized previews; notification actions cannot change cancellation/business state; duplicate suppression; safe delivery retries; access recheck on link open; reminders stop at terminal outcomes; expiry deadlines remain unchanged; and attributable notification audit evidence. Tests are planned, not executed. Channel and timing configuration remain open.


## DEC-041 — Notification channel acceptance coverage

Add planned tests for [Document 34](34-notification-channel-architecture.md): Phase 1 in-app notification creation and delivery status; role/business-scope isolation; access revalidation for linked views; duplicate suppression and safe retry; separation of notification state from cancellation/business state; and confirmation that notification interactions cannot approve or execute actions. Before any future email/SMS/push activation, add channel-specific tests for recipient verification, consent/preferences, privacy minimization, delivery failures/bounces where applicable, idempotency, retention and cost/operational controls. Tests are planned, not executed. No external provider integration is authorized.


## DEC-042 — Notification reminder policy acceptance coverage

Add planned tests for the approved 4-hour and 12-hour pending reminders, 24-hour owner escalation, 48-hour follow-up, 9:00 PM–7:00 AM quiet-hour deferral, business-local timezone behavior, terminal-state suppression, idempotent scheduler retries, authorization rechecks, audit history, and proof that notification activity never changes cancellation or business state. These tests are design requirements and have not been executed. See [Document 35](35-notification-reminder-quiet-hours-and-escalation-policy.md).


## DEC-043 — Approver assignment and fallback acceptance coverage

Planned tests must verify primary selection only from currently eligible users in the correct business/shop scope; immediate primary notification; fallback notification only after the configured interval and only to currently eligible users; owner-only routing; audited owner reassignment; handling when the primary loses permission; cashier self-approval prevention; immediate authorization/request-state recheck before decision; concurrency-safe single-winner finalization; no permission grant from notification or fallback; interaction with DEC-042 reminders and quiet hours; duplicate suppression; and separation of notification status from cancellation/business state. Tests are planned, not executed. See document 36.


## DEC-044 — No eligible approver acceptance coverage

Planned tests must verify that no eligible manager leaves the request pending and notifies the owner; owner-only requests never route to a manager; revoked permissions remove users from eligibility; newly eligible approvers are assigned under DEC-043; no timeout or lack of response auto-approves or auto-cancels; applicable DEC-042 reminders remain informational; original request/evidence remains preserved; authorization is rechecked before decisions; and all assignment/escalation events are attributable and auditable. Tests are planned, not executed. See document 37.


## DEC-045 — Owner-unavailability acceptance coverage

Planned tests must verify that owner-only requests remain pending when the owner is unavailable; managers, cashiers and system processes cannot satisfy owner-only approval through fallback; reminders and escalations do not change request state or grant authority; original evidence and dependency context remain preserved; and owner authorization/scope are rechecked before a decision. Any future delegation requires a separate approved policy. Tests are planned, not executed. See document 38.


## DEC-046 — Owner-unavailability detection acceptance coverage

Planned tests must verify owner-declared unavailability and owner-controlled ending/updating; objective account-access failures are represented distinctly from owner declarations; inactivity, missed notifications and delayed responses alone do not set unavailable status; status never grants approval authority or changes owner-only request state; sensitive account-security details are role-restricted; and declarations/detections/changes are attributable and auditable. Tests are planned, not executed. See document 39.


## DEC-047 — Declaration duration and expiry acceptance coverage

Planned tests must verify scheduled and open-ended declarations; automatic expiry at the scheduled instant; owner-initiated early ending and extension; pre-expiry warning and duplicate suppression; warning suppression after early end/replacement; timezone-safe behavior; concurrency between owner edits and expiry; and proof that declaration expiry never changes pending requests or approval authority. Tests are planned, not executed. See document 40.


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.


## DEC-049 — Role-specific visibility acceptance coverage

Planned tests must verify the DEC-049 matrix at the server-response level: owner declaration access within scope; manager operational status/history only where necessary; cashier pending owner-only status only; no general exposure of declaration schedule/reason; sensitive account-security details available only through a separately authorized security workflow, including for owners; access revoked after permission/scope changes; authorization rechecked on linked views; protected-view audit; and no authority change from visibility. Tests are planned, not executed. See document 42.


## DEC-050 — Expected-return-time sharing tests

Planned tests must verify enabled/disabled sharing; omission from server responses when disabled; current manager scope checks; no disclosure to cashiers; no time for open-ended declarations; preference changes and cache invalidation; notification preview restrictions; audit of preference changes/protected access; and no effect on approval authority or pending request state. Tests are planned, not executed. See document 43.


## DEC-051 — Default sharing acceptance coverage

Planned tests must verify sharing defaults to false for new declarations, omitted client fields cannot enable it, explicit owner opt-in enables only authorized manager disclosure, opt-out removes the time from subsequent responses, cashiers never receive it, open-ended declarations disclose no time, stale caches/previews do not leak it, changes are audited, and approval authority/request state remain unchanged. Tests are planned, not executed. See document 44.


## DEC-052 — Audience selection acceptance coverage

Planned tests must verify all-authorized mode includes only currently eligible managers in scope; selected mode includes only selected eligible managers; additions/removals and eligibility loss take effect on subsequent reads; cashiers never receive the time; open-ended declarations disclose no time; stale caches/previews do not leak it; changes are audited; and no authority or pending request state changes. Tests are planned, not executed. See document 45.


## DEC-053 — Selected-manager eligibility tests

Planned tests must verify immediate access removal after eligibility loss; no automatic substitution; owner notification without sensitive details; remaining selected eligible managers retain scoped access; zero eligible selections means no manager disclosure; restored eligibility requires owner confirmation; notification failure does not restore access; duplicate alerts are suppressed; and manager access never grants authority. Tests are planned, not executed. See document 46.


## DEC-054 — Backup-manager policy tests

Planned tests must verify no backup nomination or automatic substitution exists in the initial-release workflow; selected-manager eligibility loss revokes access and notifies the owner; only the owner can change the audience; owner unavailability does not transfer control; and cashiers never receive the time. Tests are planned, not executed. See document 47.
