# Dukamanager

Dukamanager is a general-retail shop management system for Kenya, designed for web and mobile use by owners, managers and staff. The launch scope is one shop location, with an offline-capable point of sale.

## Confirmed product decisions
- Business type: general retail; launch footprint: one shop.
- Users: owner, manager and staff; managers may create staff accounts, approve refunds and stock adjustments, and view business-wide financial reports.
- Platform: responsive web/mobile application.
- Inventory costing: one moving weighted-average pool per product/shop location; batch quantities and expiry remain separate traceability dimensions. Physical sale allocation uses Hybrid FEFO, with reasoned authorized overrides and oldest-received-first fallback for products without expiry dates.
- Pricing: immutable, effective-dated normal selling-price versions with scheduled changes; temporary promotions remain separate. Accepted supplier receipt costs and completed-sale price/discount/tax/cost snapshots are preserved.
- Customer credit sales: not supported.
- Inventory: no negative stock; configurable early-expiry warnings for tracked batches (initial 30/14/7-day thresholds); warnings do not automatically discount or write off stock; optional batch/expiry tracking; configurable units with a base inventory unit and conversion factors; stocktakes and reasoned/approved adjustments.
- POS: supports offline operation with a 24-hour synchronization queue target; conflicts require review.
- Payments: cash + M-Pesa; card payments deferred.
- M-Pesa integration direction: Safaricom Daraja API, subject to merchant onboarding and technical validation; electronic refunds follow supported provider processes.
- Discounts: cashier limits are owner-configured; managers approve exceptions; order-level discounts are allocated proportionally across sale lines.
- Tax and receipts: configurable tax-inclusive/exclusive pricing and item-level tax snapshots; printable/digital receipts; eTIMS integration planned subject to applicable KRA requirements and approved integration route.
- Receipt numbering: sequential unique numbers (illustrative `DM-000001`); issued numbers are never reused. Offline transactions use provisional identifiers until server acceptance assigns official receipt number.
- Returns: inspect returned goods before restocking; refunds remain linked to the original sale and payment.
- Purchasing: purchase orders or direct purchases; stock is added only on accepted goods receipt; partial deliveries and proportional landed-cost allocation are supported.
- Reporting: sales, profit, COGS, inventory valuation, cash flow, expenses, supplier purchases, refunds, discounts, shifts and stock movement.
- Backups: daily encrypted backups, 30-day retention, monthly restore tests; targets RPO 24 hours and RTO 4 hours.

## Architecture at a glance
- Frontend: Next.js, TypeScript, responsive PWA.
- Backend: ASP.NET Core Web API.
- Database: PostgreSQL with EF Core.
- Structure: modular monolith.
- Offline storage: service worker and IndexedDB durable queue.
- Local development: Docker Compose.
- External integrations: provider adapters; credentials remain server-side.

## Core financial and inventory rules
- Moving weighted-average cost is recalculated on accepted receipts in the product/location pool.
- Selling-price changes do not change inventory valuation; price versions are effective-dated and historical sale snapshots are immutable.
- Eligible landed costs are included in accepted inventory valuation.
- Historical sale cost, price, discount and tax snapshots are immutable.
- Completed sales require full confirmed payment.
- Cash may be recorded by authorized staff; M-Pesa is not confirmed until trusted provider verification succeeds.
- Offline M-Pesa records remain pending until verified online.
- Revenue, cash received, purchases, cost of goods sold and operating expenses remain distinct.
- Financial model: Phase 1 uses source-linked operational financial records. The architecture preserves a future migration path to a double-entry journal (Phase 2), subject to separate owner authorization and qualified Kenyan accountant review.
- No negative stock at launch.

## Documentation
1. [Requirements specification](docs/01-requirements-specification.md)
2. [System architecture](docs/02-system-architecture.md)
3. [Database specification](docs/03-database-specification.md)
4. [API specification](docs/04-api-specification.md)
5. [Security and offline POS](docs/05-security-and-offline-pos.md)
6. [Development roadmap](docs/06-development-roadmap.md)
7. [Role and permission matrix](docs/07-role-permission-matrix.md)
8. [Entity relationship diagram](docs/08-entity-relationship-diagram.md)
9. [Core data dictionary](docs/09-data-dictionary.md)
10. [API contracts and workflows](docs/10-api-contracts-and-workflows.md)
11. [Architecture decisions and sign-off](docs/11-architecture-decisions-and-signoff.md)
12. [Architecture review decision log](docs/12-architecture-review-decision-log.md)
13. [Detailed PostgreSQL physical schema — draft](docs/13-detailed-postgresql-physical-schema.md)
14. [Calculation and rounding specification — draft](docs/14-calculation-and-rounding-specification.md)
15. [Exact API contracts and state transitions — draft](docs/15-exact-api-contracts-and-state-transitions.md)
16. [Security, privacy and offline-device design — review draft](docs/16-security-privacy-and-offline-device-design.md)
17. [Transaction integrity and concurrency specification — draft](docs/17-transaction-integrity-and-concurrency-specification.md)
18. [Consolidated test strategy and OpenAPI validation plan — draft](docs/18-consolidated-test-strategy-and-openapi-validation.md)
19. [Consolidated owner decision register](docs/19-consolidated-owner-decision-register.md)
20. [Future double-entry financial ledger target architecture — Phase 2](docs/20-double-entry-financial-ledger-architecture.md)
21. [Staged operational financial records and double-entry migration architecture](docs/21-staged-financial-records-and-double-entry-migration-architecture.md)
22. [Product pricing and cost history specification](docs/22-pricing-and-cost-history-specification.md)
23. [Audit archive and recovery specification](docs/23-audit-archive-and-recovery-specification.md)
24. [Offline synchronization state machine — detailed design](docs/24-offline-synchronization-state-machine.md)
25. [Offline queue and dependency design — detailed design](docs/25-offline-queue-and-dependency-design.md)
26. [Offline dependency types and enforcement — detailed design](docs/26-offline-dependency-types-and-enforcement.md)
27. [Dependency graph limits and safe parallel processing — proposal](docs/27-dependency-graph-limits-and-safe-parallel-processing.md)
28. [Dependency failure, cancellation and recovery](docs/28-dependency-failure-cancellation-and-recovery.md)
29. [Cancellation eligibility and accepted-operation reversal](docs/29-cancellation-eligibility-and-accepted-operation-reversal.md)
30. [Operation-specific cancellation eligibility matrix](docs/30-operation-specific-cancellation-eligibility-matrix.md)
31. [Cancellation request and approval workflow](docs/31-cancellation-request-and-approval-workflow.md)
32. [Cancellation request withdrawal and expiry](docs/32-cancellation-request-withdrawal-and-expiry.md)
33. [Cancellation workflow notifications and reminders](docs/33-cancellation-workflow-notifications-and-reminders.md)
34. [Notification channel architecture](docs/34-notification-channel-architecture.md)
35. [Notification reminder, quiet-hours and escalation policy](docs/35-notification-reminder-quiet-hours-and-escalation-policy.md)
36. [Approver assignment and fallback policy](docs/36-approver-assignment-and-fallback-policy.md)
37. [No eligible approver: pending and escalation policy](docs/37-no-eligible-approver-pending-and-escalation-policy.md)
38. [Owner unavailability and owner-only approval](docs/38-owner-unavailability-and-owner-only-approval.md)
39. [Owner unavailability detection and declaration](docs/39-owner-unavailability-detection-and-declaration.md)
40. [Owner-unavailability declaration duration and expiry](docs/40-owner-unavailability-declaration-duration-and-expiry.md)
41. [Role-based owner-unavailability visibility](docs/41-role-based-owner-unavailability-visibility.md)
42. [Role-specific owner-unavailability visibility matrix](docs/42-role-specific-owner-unavailability-visibility-matrix.md)
43. [Owner-controlled expected-return-time sharing](docs/43-owner-controlled-expected-return-time-sharing.md)
44. [Default expected-return-time sharing preference](docs/44-default-expected-return-time-sharing-preference.md)
45. [Expected-return-time sharing audience](docs/45-expected-return-time-sharing-audience.md)
46. [Selected-manager eligibility loss and replacement](docs/46-selected-manager-eligibility-loss-and-replacement.md)
47. [Backup-manager preselection policy](docs/47-backup-manager-preselection-policy.md)
48. [Unified multi-business notification centre](docs/48-unified-multi-business-notification-centre.md)
49. [Configurable default notification-centre view](docs/49-configurable-default-notification-centre-view.md)
50. [Global and business-specific notification preferences](docs/50-global-and-business-specific-notification-preferences.md)
51. [Notification preference governance and permissions](docs/51-notification-preference-governance-and-permissions.md)
52. [Individual notification-centre display preferences](docs/52-individual-notification-centre-display-preferences.md)
53. [Notification read-state actions](docs/53-notification-read-state-actions.md)
54. [Personal read state and business acknowledgement](docs/54-personal-read-state-and-business-acknowledgement.md)
55. [Business-acknowledgement eligible notification categories](docs/55-business-acknowledgement-eligible-notification-categories.md)
56. [Notification severity classification](docs/56-notification-severity-classification.md)
57. [DEC-064 severity reclassification authority — approved model](docs/57-dec064-notification-severity-reclassification-authority.md)
58. [Implementation readiness and first coding milestone](docs/58-implementation-readiness-and-first-coding-milestone.md)
59. [Architecture closure review and baseline status](docs/59-architecture-closure-review-and-baseline-status.md)
60. [Development database migration tooling](docs/60-development-database-migration-tooling.md)
61. [Catalog foundation module design](docs/61-catalog-foundation-module-design.md)

## Project status
The owner formally approved the architecture baseline on 11 December 2026 and authorized progression to detailed technical design. The owner selected a staged financial model: source-linked operational records for Phase 1, with a future migration path to double-entry accounting in Phase 2. The Phase 1 design is documented in document 21; document 20 describes the deferred Phase 2 target and requires separate authorization and qualified accountant review. The detailed PostgreSQL physical schema draft is recorded in document 13, the calculation/rounding draft in document 14, exact API contracts in document 15, and the approved pricing/cost-history design in document 22. The owner approved product/location moving-average costing with batch traceability and Hybrid FEFO batch selection (DEC-002), effective-dated selling-price history with immutable transaction snapshots (DEC-013), configurable early-expiry warnings (DEC-014), and the expired-stock disposition policy (DEC-015): quarantine and manager inspection, linked supplier return where accepted, or authorized reasoned write-off with consistent inventory and Phase 1 operational financial records. The owner also approved owner-only POS device enrollment, replacement, suspension and revocation for the initial release (DEC-016), plus lost/replaced/damaged-device recovery principles (DEC-017): promptly revoke the device, preserve server-committed operations, require owner-authorized review and duplicate checks before recovering local queued operations, and leave unverifiable operations explicitly unresolved. Recovery/export mechanics and unresolved-record handling remain open. Exact API contracts and state transitions are drafted in document 15. DEC-015 online expired-stock inspection, supplier-return and write-off workflows are specified across documents 13, 15, 17 and 18; offline disposition remains open. The security/privacy review draft includes a preliminary threat register and control-traceable acceptance scenarios in documents 16 and 18. Owner/security decisions remain open for identity, offline risk, privacy/retention, audit integrity, incident response and backup-key custody. Offline recovery (DEC-017), offline/server conflict resolution (DEC-018) and dependency-ordered, interruption-safe synchronization principles (DEC-019) and three-class offline queue prioritization (DEC-020) and retry/failure-handling principles (DEC-021) are owner-approved; detailed recovery mechanics, conflict taxonomy/permissions, final transaction/concurrency acceptance tests and OpenAPI consolidation remain to be completed. Application implementation and production database migrations remain gated on completion and separate owner authorization of the implementation-ready technical design. Daraja, KRA/eTIMS and other external validations remain production-release gates.


### DEC-022 — Synchronization monitoring and alerts

Owner-approved monitoring direction now covers queue-state visibility, configurable pending-age warnings, repeated-failure/conflict notifications, per-device last successful sync, an owner-facing business-wide health dashboard, role-based visibility and duplicate-alert suppression. Monitoring is informational and cannot alter financial or inventory transactions. Exact thresholds, channels, escalation, retention and detailed field permissions remain open. This decision does not authorize implementation.

### DEC-023 — Retention of unresolved offline operations

The owner approved durable preservation of unresolved offline operations and their supporting evidence for controlled investigation and recovery. Quarantined sales, payments and inventory-affecting operations must never be automatically deleted. Retention schedules by record category remain subject to legal, privacy and operational review; no numeric periods or blanket indefinite-retention rule have been approved. Approaching a retention limit must be escalated to the owner before any permitted archival or disposal. Archival, resolution and authorized disposal must be auditable and access-controlled. Detailed schedules, legal holds, archival format, privacy minimization, access roles and disposal authority remain open. This decision does not authorize implementation.

### DEC-024 — Offline conflict investigation and resolution authority

The owner approved role-based handling of offline conflicts: cashiers may view the status of their own submitted operations and provide explanations but cannot approve or execute resolutions; managers may investigate ordinary operational conflicts and act only within explicitly granted permissions; owners may review all cases and approve elevated resolutions or exceptional recovery; automated processes cannot bypass required approvals or financial/security controls. Elevated financial, payment-verification, inventory-integrity, security and privacy exceptions require owner authorization unless separately delegated. All case actions must be auditable and original evidence preserved. Exact permission keys, thresholds, escalation and separation-of-duties remain open. This decision does not authorize implementation.

### DEC-025 — Evidence required to resolve an offline conflict

The owner approved proportionate evidence requirements for offline conflict cases: original operation/device identifiers, original submitted transaction and payload hash, server conflict/rejection reason, relevant authoritative stock/payment/transaction records, investigator explanation and proposal, approver identity/decision where required, timestamps and final outcome/linked corrective action. Original submissions remain preserved; corrections are linked actions. Evidence access must be role-controlled and data-minimized, with unnecessary customer/payment details masked or excluded. Evidence cannot bypass DEC-024 authority or transaction controls. Exact schema, integrity, access, redaction, retention and export rules remain open. This decision does not authorize implementation.

### DEC-026 — Evidence integrity protection

The owner approved immutable original offline submissions, SHA-256 payload hashes over deterministic canonical representations, later hash verification, attributable timestamped audit events, and separate linked corrections. Hash mismatches must be flagged for controlled investigation; originals are never silently replaced. Hashes detect payload changes but do not authenticate the submitter or independently protect against a privileged actor changing both payload and digest. Authenticated sessions, device controls, authorization and protected audit controls remain necessary. Canonicalization, verification cadence, mismatch handling and independent audit-storage protection remain open. This decision does not authorize implementation.

### DEC-027 — Audit log protection

The owner approved append-only audit records for ordinary application workflows, with corrections represented as new linked events. Database permissions and application architecture must prevent ordinary application accounts from editing or deleting existing audit records; UI-only restrictions are insufficient. PostgreSQL remains the initial operational audit store, complemented by separately controlled protected backups/archive, periodic cryptographic integrity verification and protected checkpoints. Sensitive audit views/exports, permission changes, integrity checks and unauthorized modification attempts must be attributable and monitored. Archive provider, checkpoint design, verification cadence, privileged-administrator controls, retention, monitoring and recovery remain detailed-design items. This decision does not authorize implementation, production migrations or deployment.

### DEC-028 — Audit failure handling

The owner approved fail-closed handling for critical actions that require audit evidence: the action and required operational audit event commit atomically where they share a database transaction, and failure to persist the required event rolls back the action. Ordinary users cannot bypass required audit logging. A later independent archive/backup failure does not reverse an already committed business action; retain the operational event, track and retry archival, and alert the owner on persistent failure. The critical-action catalogue, cross-service/outbox semantics, retry settings, alert thresholds and recovery procedures remain detailed-design items. This decision does not authorize implementation, production migrations or deployment.


### DEC-029 — Independent audit archive and recovery

The owner explicitly selected Option B: a protected independent audit archive with signed periodic integrity checkpoints. PostgreSQL remains the operational audit store; durable idempotent asynchronous delivery sends original audit events to separately controlled protected storage. Signed manifests/checkpoints support integrity and continuity verification, with signing-key custody separated from ordinary application/database administration. Recovery combines database backup restoration, archive verification, identity-based reconciliation and owner authorization. Archive failure after operational audit commit does not reverse the business action; pending archive work is retained and retried under DEC-028. Provider, retention/legal holds, canonicalization, sequence scope, signature/key lifecycle, verification cadence, retry/alert settings, recovery objectives and cost remain open. See [docs/23-audit-archive-and-recovery-specification.md](docs/23-audit-archive-and-recovery-specification.md). This approval does not authorize implementation, production migrations or deployment.

### DEC-030 — Offline operation lifecycle and state transitions

The owner approved distinct synchronization states (`queued`, `submitting`, `pending`, `accepted`, `retry_wait`, `blocked`, `conflict`, `rejected`, `quarantined`) that remain separate from sale/payment/domain states. Server acceptance requires durable commit; uncertain outcomes are resolved by stable operation identity before retry; retries preserve identity/content; altered-content replays are treated as integrity conflicts; dependencies cannot be bypassed; permanent failures are not retried unchanged; corrections are linked actions; payment verification remains independent. Detailed queue schema, dependencies, API mapping, retry settings, storage protection and test execution remain open. See [docs/24-offline-synchronization-state-machine.md](docs/24-offline-synchronization-state-machine.md). This approval does not authorize implementation, production migrations or deployment.

### DEC-031 — Offline queue record structure

The owner approved four logical record groups: immutable operation envelope and business payload; explicit dependency records; mutable synchronization-processing metadata; and server outcomes/linked resolution records. Stable operation identities and schema versions support idempotency and evolution; processing metadata must not rewrite original submissions; dependencies use stable operation IDs; corrections remain linked; diagnostics minimize customer/payment personal data. Exact persistence schemas, local encryption/key custody, access, retention, queue capacity and dependency graph constraints remain open. See [docs/25-offline-queue-and-dependency-design.md](docs/25-offline-queue-and-dependency-design.md). This approval does not authorize implementation, production migrations or deployment.

### DEC-032 — Offline dependency architecture

The owner approved explicit directed dependencies using stable operation IDs; server-side validation; acyclic graphs; scope validation; prerequisite gating; atomic domain workflows; safe independent branches; and separate payment-provider verification. Exact dependency types, graph limits, cycle handling, concurrency-safe enforcement and database constraints remain open. See [docs/26-offline-dependency-types-and-enforcement.md](docs/26-offline-dependency-types-and-enforcement.md). This approval does not authorize implementation, production migrations or deployment.


### DEC-033 — Dependency types and database enforcement

The owner approved three queue dependency types: `requires_accepted_operation`, `requires_domain_record` and `requires_resolution`. Atomic domain workflows remain server-side transaction boundaries, not queue dependency types. A dedicated relational dependency table with foreign keys, uniqueness, self-reference and valid-type constraints, same-business scope enforcement and concurrency-safe cycle prevention is approved in principle. Rejected prerequisites do not automatically release dependents. Exact schema names, graph limits, PostgreSQL locking strategy and API contracts remain open. See [docs/27-dependency-graph-limits-and-safe-parallel-processing.md](docs/27-dependency-graph-limits-and-safe-parallel-processing.md). This approval does not authorize implementation, production migrations or deployment.


### DEC-034 — Dependency graph limits and safe parallel processing

The owner approved maximum 20 direct prerequisites per operation, dependency-chain depth 25, 100 new operations per sync batch and 500 new dependency edges per batch. Initial launch concurrency is one active mutating synchronization operation per POS device and up to two independent mutating operations per business across devices. Shared-resource conflicts require database coordination; dependency order, fairness and backpressure take precedence over throughput. Over-limit submissions must be explicit and preserve original queued records. Any increase requires load/concurrency/recovery/security validation. See [docs/27-dependency-graph-limits-and-safe-parallel-processing.md](docs/27-dependency-graph-limits-and-safe-parallel-processing.md). This approval does not authorize implementation, production migrations or deployment.

### DEC-035 — Dependency failure, cancellation and recovery (approved)

Failed prerequisites do not automatically delete or cancel dependent operations. Dependents remain blocked; original submissions, dependency declarations and evidence are preserved. Corrections are new linked operations, and every dependent must be revalidated before it can proceed. Cancellation is explicit, authorized, attributable and auditable, never an erasure of the original record. Submitted dependency declarations cannot be silently rewritten. Existing role and elevated-approval boundaries remain in force. See [Dependency failure, cancellation and recovery specification](docs/28-dependency-failure-cancellation-and-recovery.md).

Implementation, production migrations and deployment remain separately gated.

### DEC-036 — Cancellation eligibility and accepted-operation reversal (approved)

Eligible operations that have not been accepted may be explicitly cancelled after authorization and dependency checks. Unknown outcomes must first be resolved by durable server lookup. Accepted operations remain immutable and are corrected through linked business workflows such as returns, refunds, reversals or inventory adjustments. Cancellation never cascades automatically to dependent operations. See [Cancellation eligibility and accepted-operation reversal specification](docs/29-cancellation-eligibility-and-accepted-operation-reversal.md).

Implementation, production migrations and deployment remain separately gated.

## DEC-037 — Operation-specific cancellation eligibility (approved 12 December 2026)

The owner approved a conservative cancellation eligibility matrix. Only eligible not-yet-accepted operations may be cancelled through an explicit authorized, attributable and audited action. Unknown outcomes must be resolved by durable server lookup; accepted operations remain immutable and require linked domain correction workflows. Cancellation never cascades to dependents, and payment/refund status requires authoritative provider verification. The detailed approved matrix and safeguards are in [Document 30](docs/30-operation-specific-cancellation-eligibility-matrix.md). This remains design-only; implementation, production migrations and deployment are separately gated.

## DEC-038 — Cancellation request and approval workflow (approved 12 December 2026)

The owner approved a controlled workflow: request with reason; authoritative status and eligibility checks; dependency-impact review; permission assessment; authorized approval where required; revalidation immediately before execution; and an attributable, audited final outcome. A request alone never cancels an operation. Changed facts stop execution and require review. See [Document 31](docs/31-cancellation-request-and-approval-workflow.md). Exact permission keys, separation-of-duties rules, approval thresholds, expiry and API contracts remain open. Design only; implementation and production changes remain separately gated.

## DEC-039 — Cancellation request withdrawal and expiry (approved 12 December 2026)

The owner approved withdrawal of a cancellation request before final execution, subject to authorization and current state, plus configurable expiry for stale requests. Withdrawal or expiry closes only the request; it never cancels the underlying operation or automatically releases/cancels dependents. A fresh request requires fresh checks and approvals. Request history is preserved, and concurrent withdrawal/expiry/execution must produce one durable terminal outcome. The detailed policy is in [Document 32](docs/32-cancellation-request-withdrawal-and-expiry.md). The numeric expiry period, configuration authority, role permissions and API/state contracts remain open. Design only; implementation and production changes remain separately gated.

## DEC-040 — Cancellation workflow notifications and reminders (approved 12 December 2026)

The owner approved notifications for request submission, required approval, pending reminders, approval/rejection, withdrawal, expiry and approaching expiry. Notifications are informational only and must never change cancellation or business state. Enforce recipient authorization, privacy-minimized previews, idempotent delivery, safe retry and separate notification status. Reminder schedules stop at terminal request outcomes and do not alter expiry deadlines. See [Document 33](docs/33-cancellation-workflow-notifications-and-reminders.md). Initial channels, providers, reminder intervals, preferences/consent and escalation remain open. Design only; implementation and external integrations remain separately gated.


### DEC-041 — Staged notification-channel architecture

The owner approved in-app notifications as the mandatory Phase 1 channel; email may be added in Phase 2 after validating the initial application and completing channel-specific privacy, consent, delivery and cost design; SMS and/or push may be evaluated in Phase 3 only if observed usage justifies them. In-app notifications remain informational, authorization-scoped, privacy-minimized and idempotent. External channel providers are not selected or authorized. Exact event/API contracts, preferences, consent, retention, providers, retry and channel activation gates remain open. See [docs/34-notification-channel-architecture.md](docs/34-notification-channel-architecture.md). This decision does not authorize implementation, production migrations, external integrations, live notifications or deployment.


### DEC-042 — Notification reminders, quiet hours and escalation

The owner approved the initial cancellation-request reminder schedule: approval-required notification immediately; pending reminders after 4 and 12 hours; owner escalation after 24 hours; and a further owner reminder after 48 hours. Default quiet hours are 9:00 PM–7:00 AM, with routine reminders deferred until quiet hours end. Reminder intervals and quiet hours are owner-configurable. Reminders stop at terminal request outcomes, do not extend expiry, and never approve/reject/cancel an operation. See [document 35](docs/35-notification-reminder-quiet-hours-and-escalation-policy.md). Detailed timezone, configuration bounds, recipient mapping and scheduler/API behavior remain open. This is design approval only; implementation, production migrations, external notification delivery and deployment remain unauthorized.


### DEC-043 — Approver assignment and fallback

The owner approved Option C, a hybrid primary-approver/fallback policy. The system identifies eligible approvers using existing permissions and business/shop scope, assigns one primary approver and notifies them immediately, then notifies other currently eligible approvers after a configurable fallback interval if the primary has not acted. The owner may reassign the primary approver; owner-only cases remain routed to the owner. Permissions and request state are rechecked immediately before a decision, cashier self-approval is prohibited, and only one final decision may succeed. This policy creates no new permissions or delegations. The fallback interval, tie-break rule, reassignment details and coordination with DEC-042 remain open. See [document 36](docs/36-approver-assignment-and-fallback-policy.md). Design only; implementation, production migrations, external integrations, live notifications and deployment remain unauthorized.


### DEC-044 — No eligible approver available

The owner approved a controlled-pending policy for cancellation requests with no currently eligible approver. The request and evidence remain preserved and pending; the system never auto-approves or auto-cancels due to approver unavailability. If no eligible manager exists for a manager-approvable case, notify the owner. Owner-only cases remain routed to the owner and are not silently delegated. Recheck eligibility when permissions, scope or assignments change and before accepting a decision. Continue applicable DEC-042 reminders without changing request state or granting authority. Any future delegation requires a separate explicit decision. See [document 37](docs/37-no-eligible-approver-pending-and-escalation-policy.md). Design only; implementation and production changes remain unauthorized.


### DEC-045 — Owner unavailable for owner-only approval

The owner approved the safeguard that owner-only requests remain pending when the owner is unavailable. Preserve the original operation, request, evidence and history. Do not automatically resolve the request or silently transfer authority to a manager, cashier or system process. Applicable notifications and reminders remain informational. Any emergency-delegation mechanism requires a separate explicit owner decision and policy. See [document 38](docs/38-owner-unavailability-and-owner-only-approval.md). Design only; implementation and production changes remain unauthorized.


### DEC-046 — Hybrid owner-unavailability detection

The owner approved a hybrid approach: owners may explicitly declare unavailability, and the system may surface objective account-access problems such as confirmed lockout. Inactivity, missed notifications or delayed responses alone do not establish unavailability. The status is informational only and never transfers approval authority or changes owner-only request state. See [document 39](docs/39-owner-unavailability-detection-and-declaration.md). Design only; implementation and production changes remain unauthorized.


### DEC-047 — Owner-unavailability declaration duration

The owner approved a hybrid duration policy: declarations may have a scheduled end or remain open-ended. Scheduled declarations automatically end at the selected instant, with a warning beforehand once the lead time is finalized. The owner may end or update a declaration early. Expiry affects only the availability indicator; it never changes pending business requests or approval authority. See [document 40](docs/40-owner-unavailability-declaration-duration-and-expiry.md). Design only; implementation and production changes remain unauthorized.


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.

See [document 41](docs/41-role-based-owner-unavailability-visibility.md).


### DEC-049 — Role-specific visibility matrix

The owner approved the starting role-by-role visibility matrix. Owners can view their declaration within authorized scope; managers see only operationally necessary status and relevant workflow history; cashiers see only that an owner-only approval is pending. Declaration schedules and reasons are not generally exposed to managers or cashiers. Account-security details remain restricted to a separate specifically authorized security workflow. Visibility never grants approval authority. See [document 42](docs/42-role-specific-owner-unavailability-visibility-matrix.md). Design only; implementation and production changes remain unauthorized.


### DEC-050 — Owner-controlled expected-return-time sharing

The owner approved an opt-in sharing policy: managers may see the scheduled return time only when the owner enables sharing; otherwise they see only operational approval status. Cashiers never see the time. Personal reasons and sensitive account-security details remain restricted. Sharing does not delegate approval authority or change pending requests. See [document 43](docs/43-owner-controlled-expected-return-time-sharing.md). Design only; implementation and production changes remain unauthorized.


### DEC-051 — Default expected-return-time sharing

The owner approved disabled-by-default sharing for each new unavailability declaration. The owner may explicitly enable manager disclosure per declaration; cashiers never see the expected return time. No persistent business-wide default is established. Server-side omission, authorization checks, cache protection and auditing are required. Sharing does not grant approval authority. See [document 44](docs/44-default-expected-return-time-sharing-preference.md). Design only; implementation and production changes remain unauthorized.


### DEC-052 — Expected-return-time sharing audience

The owner may choose all currently authorized managers in scope or selected eligible managers when explicitly enabling per-declaration sharing. Sharing remains disabled by default; cashiers never see the scheduled time. Current role, permission and scope are rechecked on every read, and audience changes are audited. This setting grants no authority. See [document 45](docs/45-expected-return-time-sharing-audience.md). Design only; implementation and production changes remain unauthorized.


### DEC-053 — Selected manager eligibility loss

If a selected manager loses eligibility, access to the expected return time stops immediately. The system does not automatically substitute another manager; it notifies the owner to review the audience. Restored eligibility does not silently restore access; owner confirmation/reselection is required. Owner-only audience control remains intact. See [document 46](docs/46-selected-manager-eligibility-loss-and-replacement.md). Design only; implementation and production changes remain unauthorized.


### DEC-054 — Backup manager preselection

The initial release will not support backup-manager preselection for expected-return-time sharing. If a selected manager becomes ineligible, access stops and the owner is notified; the owner must manually update the audience. No automatic replacement occurs, and owner-only audience control is preserved during owner unavailability. See [document 47](docs/47-backup-manager-preselection-policy.md). Design only; implementation and production changes remain unauthorized.


### DEC-055 — Unified multi-business notification centre

The owner approved Option 3: a unified notification centre with clear business labels and business-specific filtering. Owners managing multiple businesses can use one inbox and filter it by business, while authorization remains independently enforced for every business and shop. Notification content, counts, previews and linked records must not cross business boundaries. Linked views recheck current identity, role, permission and scope. Notification actions remain informational and cannot execute business decisions. Unread-count semantics, default filters, multi-shop grouping, search/pagination, retention and API contracts remain open. See [document 48](docs/48-unified-multi-business-notification-centre.md). Design only; implementation, production migrations, external notification integrations, live delivery and deployment remain unauthorized.


### DEC-056 — Configurable default notification-centre view

The owner approved Option 3: the unified notification centre has an owner-configurable default view, either all businesses the user is currently authorized to access or one preferred business. The preference controls presentation only and never grants access. Every notification, count, preview and linked record remains subject to independent current business/shop authorization. If access to the preferred business is lost, its data must not be disclosed and the centre falls back to a safe authorized view. The initial system default, preference scope, restoration behaviour and API/UI/test details remain open. See [document 49](docs/49-configurable-default-notification-centre-view.md). Design only; implementation, production migrations, external notification integrations, live delivery and deployment remain unauthorized.


### DEC-057 — Global and business-specific notification preferences

The owner approved Option 3: a global notification-centre default with optional business-specific overrides. An authorized user's override takes precedence in that business context; otherwise the global default applies. Preferences affect presentation only and never grant access. Current identity, role, permission and business/shop scope are independently enforced for notifications, counts, previews and linked records. Clearing an override returns to the global default. Initial defaults, role eligibility, override behaviour when global settings change, storage/API/UI and tests remain open. See [document 50](docs/50-global-and-business-specific-notification-preferences.md). Design only; implementation, production migrations, external notification integrations, live delivery and deployment remain unauthorized.


### DEC-058 — Notification preference governance and permissions

The owner approved Option 3: each user controls their own permitted personal notification display preferences, while the owner controls business-wide defaults and policy settings. Personal preferences are user-scoped; business settings are business-scoped and owner-authorized. Managers and cashiers cannot change another user's preferences or business-wide defaults. Mandatory security and operational notification requirements cannot be weakened by personal settings. Preferences never grant access to notifications or linked records. Exact setting lists, first-use defaults, new-user behaviour, API/DTO permissions and tests remain open. See [document 51](docs/51-notification-preference-governance-and-permissions.md). Design only; implementation, production migrations, external notification integrations, live delivery and deployment remain unauthorized.


### DEC-059 — Individual notification-centre display preferences

The owner approved personal display preferences for each user's default notification-centre view, preferred business filter, read/unread display and sorting, and notification grouping/display density. These settings affect presentation only and never grant access. Current business/shop authorization remains enforced server-side. Display sorting must not silently change read state; explicit read-state actions remain separate. Users cannot suppress mandatory security or critical operational notifications. Exact sort options, grouping, density, defaults, preference scope and API/audit/test details remain open. See [document 52](docs/52-individual-notification-centre-display-preferences.md). Design only; implementation, production migrations, external notification integrations, live delivery and deployment remain unauthorized.


### DEC-060 — Notification read-state actions

The owner approved individual mark-as-read, selected bulk mark-as-read, and mark-all-as-read. Mark-all applies only to the user's currently authorized notification scope; active filters and action scope must be clearly disclosed. Server authorization is rechecked at action time. Actions are attributable, safe to retry and informational only: they never approve, reject, withdraw, expire or execute business operations. Notifications and underlying records are not deleted. Grouping must preserve unread visibility and accurate counts. Exact filter/pagination semantics, confirmation UX, per-user read-state model, undo, audit granularity and API/tests remain open. See [document 53](docs/53-notification-read-state-actions.md). Design only; implementation, production migrations, external notification integrations, live delivery and deployment remain unauthorized.


### DEC-061 — Personal read state and business acknowledgement

The owner approved Option 3: notification read/unread state is personal to each authorized user, with a separate business-wide acknowledgement state for specifically designated operational notifications. Reading never acknowledges for the business; business acknowledgement never marks notifications read for other users. Acknowledgement requires separately defined categories and permissions and does not itself grant authority or execute the underlying business operation. Unacknowledged notices follow approved escalation policy; no automatic acknowledgement is inferred. Categories, permission keys, business/shop scope, withdrawal/correction, reminder behaviour, retention and API/UI/tests remain open. See [document 54](docs/54-personal-read-state-and-business-acknowledgement.md). Design only; implementation, production migrations, permission changes, external integrations, live delivery and deployment remain unauthorized.


### DEC-062 — Business acknowledgement eligible notification categories

The owner approved limiting business-wide acknowledgement to four important operational categories: critical inventory issues, significant synchronization failures affecting operations, important unresolved cancellation or approval requests, and security incidents requiring owner attention. Routine low-stock warnings, ordinary reminders, informational notices and routine sync progress do not require acknowledgement by default. Acknowledgement records awareness only; it never performs or substitutes for approval, investigation, remediation, inventory action, sync resolution or cancellation. Exact severity rules, eligible roles, business/shop scope, evidence, escalation and API/UI/tests remain open. See [document 55](docs/55-business-acknowledgement-eligible-notification-categories.md). Design only; implementation, production migrations, permission changes, external integrations, live delivery and deployment remain unauthorized.


### DEC-063 — Notification severity classification

The owner approved four severity levels: Informational, Warning, High and Critical. Severity is assigned by documented system rules, not arbitrary user selection. Critical notifications receive immediate priority. High and Critical may qualify for business acknowledgement only where DEC-062 category and severity rules permit. Acknowledgement records awareness and never resolves the underlying issue. Authorized reclassification must be justified and audited; severity cannot be lowered merely to avoid alerts or required review. Exact thresholds, evolving-incident rules, routing, quiet-hours interaction, acknowledgement mapping, permissions, API/UI and tests remain open. See [document 56](docs/56-notification-severity-classification.md). Design only; implementation, production migrations, permission changes, external integrations, live delivery and deployment remain unauthorized.


## Local development — Milestone 1

### Prerequisites
- .NET 10 SDK
- Node.js 22 and npm
- Docker Desktop with Docker Compose

### Start the local stack
1. Copy `.env.example` to `.env`.
2. Replace the sample `POSTGRES_PASSWORD` with a local-only development password.
3. Run `docker compose up --build` from the repository root.
4. Open the frontend at http://localhost:3000.
5. Check API liveness at http://localhost:8080/health/live and readiness at http://localhost:8080/health/ready.

Do not use production credentials or real customer data in this local environment. The initial database context is intentionally empty: domain tables and development migrations will be introduced only alongside tested module designs. No production database is configured by this Compose file.

### Prepare development migration tooling

The repository pins the EF Core CLI. Restore it with:

```powershell
dotnet tool restore
```

Before scaffolding a module migration, set `ConnectionStrings__PostgreSql` in the current shell to a disposable local PostgreSQL database. See [document 60](docs/60-development-database-migration-tooling.md). Do not point migration tooling at production. No initial domain migration is generated yet.

### Run backend checks

```bash
dotnet restore DukaManager.slnx
dotnet build DukaManager.slnx --configuration Release
dotnet test DukaManager.slnx --configuration Release
```

### Run frontend checks

```bash
cd src/frontend
npm install
npm run typecheck
npm run build
```

The initial CI workflow runs backend restore/build/tests and frontend typecheck/build on pushes and pull requests to `main`. The repository's CI results must be checked before treating the milestone as verified.


## Milestone 1 implementation status

**Owner authorization:** Approved 12 December 2026. Local engineering-foundation implementation is underway. The current foundation includes the ASP.NET Core API project, EF Core/Npgsql registration, PostgreSQL health check when configured, safe request-correlation middleware, a pinned EF Core CLI tool and explicit design-time DbContext factory, Next.js application shell, Docker Compose services, environment template, API smoke/correlation tests, and GitHub Actions CI. Backend restore/build/tests and frontend typecheck/production build all passed on the current foundation in [CI run 48965791320](https://github.com/devas-tk/Dukamanager/actions/runs/48965791320). The migration tooling is prepared for future development schemas; no domain migration has been generated or applied. The first catalog domain foundation (business, shop location, category, unit of measure and product) is implemented as domain entities and EF Core mappings. Domain, EF model and PostgreSQL integration tests verify tenant-scoped relationships, uniqueness and database constraints using a disposable PostgreSQL 17 CI service. CI also restores the pinned EF tool and scaffolds a throwaway model-validation migration without applying it. Backend and frontend checks passed in [run 48966823341](https://github.com/devas-tk/Dukamanager/actions/runs/48966823341). No catalog API is exposed before identity and authorization gates are closed. This milestone does not authorize production migrations, live integrations, production data, offline sale acceptance or deployment.
