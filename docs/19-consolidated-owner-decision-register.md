# 19 — Consolidated Owner Decision Register and Design-Readiness Review

**Status:** Owner decision register — updated 11 December 2026. DEC-001 has an approved staged direction: Option A for the initial release, with a future migration path to Option B. All remaining recommendations retain their stated review/pending status. Previously approved product and architecture decisions remain unchanged.

## 1. Purpose and decision rules

This register is the controlled place to resolve decisions that affect financial correctness, security, privacy, offline risk and production operation.

Status meanings:
- **Approved:** explicitly approved by the owner and recorded with a date.
- **Proposed:** a recommended option awaiting owner decision.
- **Pending external validation:** requires authoritative provider, regulator, legal, tax, accounting or operational evidence.
- **Blocked:** dependent design, test or implementation work must not assume an answer.
- **Deferred:** intentionally excluded from the first release.

Routine technical defaults may be recommended for efficiency. Decisions involving financial controls, security, privacy, legal/tax compliance, personal data or irreversible actions require explicit owner approval. Silence, a general “continue”, or approval of another item does not approve a sensitive decision.

## 2. Confirmed baseline — not reopened by this register

The following decisions remain approved:
- General retail; Kenya / KES; one shop location at launch.
- Responsive Next.js/TypeScript PWA, ASP.NET Core API, PostgreSQL/EF Core and modular-monolith architecture.
- Owner, manager and cashier/staff roles; approved manager permissions are recorded in documents 07, 11 and 12.
- No customer credit sales.
- Moving weighted-average inventory costing per product/location, with batch quantity/expiry traceability separate from valuation (DEC-002 approved 11 December 2026).
- Cash and M-Pesa payment direction; Daraja onboarding and integration validation remain outstanding. Card payments deferred.
- Offline-capable POS with a 24-hour synchronization target, durable queue, idempotency and conflict review; exact offline eligibility and recovery policy remain open.
- No negative stock; stock changes must be traceable.
- Purchase orders/direct purchases, accepted goods receipt, partial deliveries and eligible landed-cost allocation.
- Configurable tax-inclusive/exclusive pricing and item-level tax snapshots; applicable tax/eTIMS route requires validation.
- Server-issued sequential official receipt numbers; offline references are provisional.
- Returns and refunds linked to original sale/payment; inspection before restocking.
- Daily encrypted backups, 30-day retention, monthly restore tests and RPO/RTO targets of 24/4 hours, subject to evidence.
- Architecture-first workflow; implementation and production migrations require separate explicit owner authorization.

## 3. Priority owner decisions

### DEC-001 — Financial ledger model

**Status:** **Approved staged approach — selected by the owner on 11 December 2026.** Phase 1 will use Option A (source-linked operational financial records). The architecture must preserve stable source identities, immutable financial snapshots, event contracts, reversals and reconciliation so Phase 2 can introduce Option B (double-entry journal and chart of accounts) without replacing POS, inventory, purchasing or payment source records. See [Document 21 — Staged Financial Records and Double-Entry Migration Architecture](21-staged-financial-records-and-double-entry-migration-architecture.md). Document 20 is retained as the future Phase 2 target design, not the initial-release implementation.  
**Why it matters:** Determines how sales, tender, refunds, supplier liabilities, inventory valuation, expenses and reports are posted and reconciled. It changes database structures, transaction boundaries, auditability and acceptance tests.

| Option | Description | Advantages | Trade-offs |
|---|---|---|---|
| A. Source-linked operational financial records | Record immutable financial events linked to sales, payments, receipts, refunds and expenses; derive reports from those records and operational snapshots | Simpler initial implementation; directly traceable to source transactions | May be weaker for formal accounting controls, account reconciliation and future accounting integrations |
| B. Double-entry journal and chart of accounts | Every financial posting creates balanced debit/credit journal lines, with period controls and reconciliation | Stronger accounting structure, audit trail and extensibility | More complex; requires an approved chart of accounts, posting rules, period controls and accounting review |

**Owner-approved direction:** Use Option A initially to reduce launch complexity while preserving a deliberate path to Option B. Phase 1 reports must be clearly described as operational reports, not a complete double-entry ledger or statutory financial statements. Before Phase 2, obtain qualified Kenyan accountant review of the chart of accounts, posting rules, accounting basis, tax treatment, opening balances and period-close requirements.

**Owner decision recorded:** Staged approach — Option A for the initial release, with Option B as a future separately approved capability. This does not approve detailed accounting policy, statutory treatment, accounting cutover or implementation.

**Dependent work:** Finalize Phase 1 source-linked financial activity schema, reporting definitions, source-event/idempotency contracts and reconciliation tests. Preserve Phase 2 migration hooks. Phase 2 journal schema, posting rules and cutover require a later owner authorization and accountant review.

### DEC-002 — Batch costing and stock allocation

**Status:** **Approved — costing and physical batch-selection policies confirmed by the owner on 11 December 2026.** Maintain one moving weighted-average valuation pool per product/location, with batch identity, quantity, expiry and disposition tracked separately.

**Owner-approved costing direction:** The inventory valuation balance is product/location scoped. Batch balances are quantity/traceability projections and reconcile to the product/location quantity. Inventory movements may retain batch references while using the shared product/location cost snapshot.

**Owner-approved batch-selection policy — Hybrid FEFO:** The system automatically allocates sale quantities from the earliest-expiring eligible batch first (FEFO). If that batch cannot satisfy the full quantity, continue to the next eligible batch until the requested quantity is fulfilled or eligible stock is exhausted. Authorized staff may override the proposed allocation only by recording a reason and the selected batch allocation. Expired, damaged or quarantined stock is ineligible for sale. For products without expiry dates, use oldest-received-first as the default fallback. Batch selection controls physical stock traceability only; sale COGS continues to use the shared product/location moving-average cost snapshot.

**Still open:** Detailed offline batch-selection and offline expiry-disposition behavior. Tracked and explicitly unbatched quantities must reconcile under all workflows. The offline policy must not silently bypass FEFO, eligibility or override authorization.

**Dependent work:** Maintain the physical schema, calculation rules, API contracts and concurrency tests. The online expired-stock disposition workflow is defined by DEC-015 in documents 13, 15 and 17; offline behavior remains open. See documents 13, 14, 15, 17 and 22.

### DEC-003 — Offline POS risk policy

**Status:** Proposed policy; explicit owner/security approval required.  
**Why it matters:** A device may be disconnected while other devices or users change stock, prices, permissions or product status. The 24-hour queue is a target, not a guarantee that every offline sale can be accepted.

**Proposed conservative launch profile for review:**
- Permit offline capture only for cash sales on an enrolled, authorized device.
- Do not allow offline M-Pesa confirmation, refunds, stock adjustments, supplier receipts, user/role changes, tax submissions or owner/manager configuration changes.
- Treat local stock as a provisional availability view; the server must revalidate current stock on sync. A conflict must be surfaced for authorized review and must not silently oversell.
- Preserve the original cashier-entered transaction and its device timestamp; server acceptance time and official receipt number remain separate.
- Use stable operation IDs, payload hashes and same-key replay. A changed payload under an existing ID is rejected.
- Show unsynchronized count, oldest queued age and clear device/network status to the operator.
- Do not silently delete expired or rejected queue items. Preserve them for review/recovery under the approved retention policy.
- Define a device revocation and lost-device process before enabling offline use in production.

**Recommendation for review:** Start with this cash-only and restricted-command profile. It reduces exposure while the business validates real operating conditions. This is a risk-control proposal, not an approved policy.

**Owner decision required:** Approve or amend offline transaction eligibility, stale price behavior, stock conflict resolution, queue expiry and lost-device recovery. Security review is required before production.

**Dependent work:** POS sync state machine, device enrollment/revocation, privacy/security design and offline acceptance tests.

### DEC-004 — Identity and account security policy

**Status:** Proposed controls; explicit owner/security approval required.  
**Why it matters:** The system contains financial and personal/business data and allows staff to initiate or approve consequential operations.

**Options to decide:**
- MFA: required for owner and managers, optional or policy-based for cashier accounts; or MFA for all users.
- Session lifetime: select absolute lifetime, inactivity timeout, refresh rotation and concurrent-session policy.
- Recovery: define owner account recovery, staff reset authority, identity verification and emergency access.
- Device trust: define device enrollment, replacement, revocation, lost-device response and whether offline use is restricted to trusted devices.
- Privileged actions: consider step-up authentication for sensitive actions such as changing roles, payment configuration, refunds above configured limits, exports and security settings.

**Recommendation for review:** Require MFA for owner and manager accounts; use secure, revocable sessions with refresh rotation and inactivity expiry; require owner-controlled recovery for owner access; use enrolled devices for offline POS. Exact mechanisms, timeouts and recovery steps must be reviewed against the selected identity provider and threat model.

**Owner decision required:** Approve the MFA scope, session policy, recovery authority and trusted-device rules. Do not silently enable an account-recovery mechanism that could transfer owner control.

**Dependent work:** Identity schema, session endpoints, permissions, security tests and operational recovery runbooks.

### DEC-005 — Privacy, personal data and hosting

**Status:** Pending owner and qualified legal/privacy validation.  
**Why it matters:** The product may process owner/staff identity data, optional customer contact details, supplier contacts, payment references, device metadata and audit records.

**Required decisions/evidence:**
- Data inventory: exact personal data collected, purpose, access roles and whether each field is necessary.
- Customer profiles: retain the approved optional profile approach; avoid collecting data not needed for a business purpose.
- Hosting: select hosting provider and region after assessing availability, security, support, data location and applicable Kenya data-protection obligations.
- Privacy notice: explain purposes, recipients/processors, retention and rights using qualified review.
- Processor agreements: assess hosting, messaging, payment and other service providers.
- Retention: define schedules by data category, including customer/staff records, payment references, audit logs, device records, backups and tax/financial records.
- Data subject requests: define identity verification, access/correction handling, lawful deletion or restriction where applicable, and preservation of records that must legally be retained.
- Exports: define who can export personal/financial information, what is included, and how exports are audited and protected.

**Recommendation for review:** Minimize personal data by default, restrict access by role, encrypt data in transit and at rest where supported, audit exports, and avoid selecting a hosting region until the data-protection and processor assessment is complete.

**Owner decision required:** Approve the data inventory, hosting choice, privacy notice, retention schedule and export policy after qualified Kenya privacy/legal review. No legal compliance claim is made by this design.

**Dependent work:** Data dictionary, schema retention fields, access control, audit, backups, deployment and release acceptance.

### DEC-006 — Manager approval thresholds and separation of duties

**Status:** Sensitive owner configuration; exact values not approved.  
**Why it matters:** Managers have approved authority to create staff accounts, approve refunds, approve stock adjustments and view business-wide reports. Exact monetary, quantity and exceptional-action limits remain undefined.

**Required threshold categories:**
- Maximum refund amount a manager may approve without owner escalation.
- Maximum stock adjustment quantity/value and any product-specific exceptions.
- Maximum cashier discount and manager exception limit.
- Expense approval limits and whether expense entry and approval must be separated.
- Whether the initiating user may approve their own refund, adjustment or expense.
- When owner approval or a second approver is mandatory.

**Recommendation for review:** Use configurable per-business limits, audit every approval, require a reason for exceptions and prevent self-approval for high-risk actions where practical. Start with conservative limits selected by the owner after considering shop transaction values. No monetary or quantity values are prefilled or assumed.

**Owner decision required:** Set limits, self-approval rules and escalation paths. These are financial-control decisions and require explicit approval.

**Dependent work:** Permission policies, schema settings, API contracts, audit events and authorization tests.

### DEC-007 — Retention, idempotency and audit periods

**Status:** Proposed technical approach; privacy/legal validation required.  
**Why it matters:** Duplicate protection and auditability require retaining operation identifiers and event history, while personal-data retention must not be indefinite without a justified basis.

**Recommendation for review:**
- Retain posted financial, receipt and inventory history according to applicable legal/accounting requirements.
- Retain idempotency records for at least the full supported client retry/replay window and any longer operational dispute window approved by the owner.
- Retain audit records according to a documented risk and legal schedule, with restricted access and tamper-evident controls.
- Separate personal data from operational event metadata where feasible; avoid copying full sensitive payloads into audit or outbox records.
- Define archival, anonymization and deletion behavior per record category, including backups and derived exports.

**Owner decision required:** Approve retention durations only after Kenya-specific legal/accounting and privacy review. No duration beyond the already approved backup retention is assumed here.

**Dependent work:** Schema partitioning/archival, idempotency cleanup, audit access, privacy requests and operational procedures.

### DEC-008 — Tax, eTIMS and statutory receipts

**Status:** Pending external validation.  
**Required evidence:** Confirm business tax obligations, registration status, applicable eTIMS requirement, approved integration route, required receipt content, numbering/cancellation/reprint rules, tax categories and treatment of refunds/discounts.

**Recommendation for review:** Keep a provider-neutral tax adapter and configurable tax snapshots, but do not invent statutory fields, submit live tax records or claim compliance until the business's route is confirmed by KRA or a qualified Kenya tax professional.

**Owner decision required:** Confirm business facts and authorize the chosen integration route only after specialist validation.

**Dependent work:** Tax schema, receipt contract, provider adapter, tax reversal rules and release tests.

### DEC-009 — Daraja payment and refund integration

**Status:** Pending provider validation and merchant onboarding.  
**Required evidence:** Merchant account/product eligibility, supported payment and refund/reversal flows, callback authenticity and correlation, status-query/reconciliation behavior, sandbox evidence, settlement and dispute handling.

**Recommendation for review:** Keep payment initiation, confirmation, refund and reconciliation as distinct durable states. Use sandbox/simulator tests before production. Do not treat screenshots or client assertions as payment proof.

**Owner decision required:** Confirm the merchant account, supported product/flows, operational reconciliation ownership and refund policy after Safaricom onboarding.

**Dependent work:** Payment state machine, webhook contract, provider adapter, secrets handling and production monitoring.

### DEC-010 — Operational recovery and service objectives

**Status:** Targets approved; evidence and operational ownership pending.  
**Existing targets:** daily encrypted backups, 30-day backup retention, monthly restore tests, RPO 24 hours and RTO 4 hours.

**Recommendation for review:** Retain these targets as provisional acceptance objectives. Assign named operational responsibility, define backup region/key custody, alerting, restore authorization, restore-point verification and documented recovery steps. Measure RPO/RTO in repeatable restore drills before claiming they are achieved.

**Owner decision required:** Approve operational owner, backup region/key custody and any revised objectives after hosting and cost assessment.

**Dependent work:** Deployment architecture, backup automation, monitoring, incident response and release readiness.

### DEC-011 — Rounding, tax reversals and partial refunds

**Status:** Technical rules drafted; accounting/tax validation pending for unresolved treatments.  
**Required review:** Verify calculation order and residual allocation for landed costs, order discounts, tax-inclusive/exclusive pricing, partial returns, tax reversals and provider refund amounts.

**Recommendation for review:** Use decimal arithmetic only, deterministic documented rounding, immutable original transaction snapshots and linked reversal records. Reconcile every allocated total to its source amount. Have the final examples reviewed by the accountant/tax specialist before production.

**Owner decision required:** Approve final examples and accounting treatment after qualified review.

**Dependent work:** Calculation implementation, API examples, ledger postings and calculation acceptance tests.

### DEC-012 — Performance, service limits and operational thresholds

**Status:** Proposed engineering defaults; measurement required.  
**Recommendation for review:** Establish measurable targets for core POS actions, report response times, sync backlog, worker lag, database lock waits, error rates and supported concurrent devices after an expected shop workload is estimated. Load-test the real PostgreSQL and API deployment shape; do not choose production thresholds from guesswork.

**Routine technical default proposed:** Use bounded request sizes, pagination, bounded retries, short database transactions, structured correlation IDs and health/readiness endpoints. These are engineering safeguards, not sensitive business-policy approvals.

**Owner decision required:** Confirm expected workload, service hours, alert recipients and acceptable downtime after deployment and cost review.

**Dependent work:** Load profile, infrastructure sizing, monitoring and release acceptance.

### DEC-013 — Selling-price governance and cost history

**Status:** **Approved design direction — owner confirmed on 11 December 2026.**

**Owner-approved direction:** Keep supplier purchase cost, product/location inventory valuation cost, normal selling price, promotions and completed-sale snapshots as separate concepts. Maintain immutable, effective-dated selling-price versions, including scheduled future changes. Keep temporary promotions separate from normal selling prices. Preserve accepted supplier receipt cost history and immutable sale-line price, discount, tax and cost snapshots.

**Important implications:** A market selling-price change does not change inventory valuation. Moving average changes when accepted receipt value or an approved inventory-value adjustment is posted. Later price/cost changes never rewrite completed transactions or historical COGS. Margin displays may be informational estimates only.

**Still open:** Promotion stacking/eligibility/approval, minimum margin or price floors, automatic repricing, offline stale-price acceptance and inventory impairment/write-down policy. Batch selection is resolved by DEC-002. No automatic price block or repricing is approved.

**Dependent work:** Documents 13, 14, 15, 17 and new document 22 define schema, calculations, API behavior, concurrency and acceptance criteria.

## 4. Design-readiness checklist

| Design area | Current status | Exit evidence required |
|---|---|---|
| Requirements and product scope | Approved baseline | Traceability complete |
| Logical architecture | Approved baseline | No unresolved architecture-level contradiction |
| Physical PostgreSQL schema | Updated design draft | Implement approved product/location costing pool and price-version history; review constraints/indexes/delete rules |
| Calculation and rounding | Updated design draft | Validate unresolved tax/refund rounding with qualified Kenyan review |
| API contracts and state transitions | Drafted | OpenAPI generated and validated after implementation exists |
| Security/privacy/offline design | Review draft | DEC-003, 004, 005, 007 decisions and threat/privacy review |
| Transaction/concurrency design | Drafted | Implement approved costing/price locks in design; execute concurrency tests later |
| Test strategy | Drafted | Traceability mapped to actual test cases and execution evidence later |
| Daraja | Direction approved | Merchant/provider validation and sandbox evidence |
| KRA/eTIMS | Direction approved | Applicability and approved route confirmed |
| Backup/recovery | Targets approved | Restore drill and measured RPO/RTO |
| Implementation authorization | Not granted | Separate explicit owner authorization after design review |

## 5. Proposed sequence to close the design

1. DEC-001, DEC-002, DEC-013, DEC-014 and DEC-015 are approved; complete dependent schema, pricing, calculation, expiry-disposition and API updates, while keeping their explicitly open sub-decisions visible.
2. Owner/security review DEC-003 and DEC-004 before finalizing device and identity behavior.
3. Qualified privacy/legal review informs DEC-005 and DEC-007.
4. Owner sets DEC-006 limits after reviewing real operating needs.
5. Provider and qualified tax/accounting validation inform DEC-008, DEC-009 and DEC-011.
6. Complete DEC-010 and DEC-012 with hosting, operational ownership and measured workload.
7. Update affected documents and record each decision with date, rationale and approver.
8. Conduct final design-readiness review. Only then request separate implementation authorization.

### DEC-014 — Early warnings for approaching batch expiry

**Status:** **Approved feature direction — owner requested inclusion on 11 December 2026.**

Provide configurable early-expiry warnings for expiry-tracked batches. Initial defaults are 30, 14 and 7 calendar days before expiry; authorized owner/manager users may configure the intervals. Alerts identify product, batch, remaining quantity, expiry date and days remaining, and appear in inventory/dashboard views and authorized-user notifications. Warning generation must be idempotent and must not produce duplicate alerts for the same batch and threshold.

Warnings are informational only. They do not automatically discount or reprice products, change FEFO allocation, adjust stock, write off inventory or initiate supplier returns. Expired stock remains ineligible for sale under the approved Hybrid FEFO rules.

**Still pending:** Detailed offline warning behavior.

**Dependent work:** Add threshold configuration, idempotent alert generation, dashboard/notification presentation and acceptance tests. No application implementation or production migration is authorized by this decision.


### DEC-015 — Expired-stock disposition and financial control

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

When a tracked batch reaches its expiry date, the system must make it ineligible for sale and retain it visibly in inventory as quarantined/non-saleable stock pending review. A manager must inspect the batch and record the proposed disposition. The approved disposition paths are:

1. **Supplier return:** where the supplier accepts the return, record a supplier-return transaction linked to the original goods receipt and relevant batch. Record the returned quantity and supporting approval/evidence; do not erase the original receipt or purchase-cost history.
2. **Write-off:** where stock is unrecoverable, require authorized approval and a recorded reason before posting a write-off. The posting must reduce the appropriate batch and product/location quantities and inventory value consistently, with the corresponding loss reflected in Phase 1 operational financial records. Preserve the original purchase cost and all source history; do not rewrite historical receipts or completed sales.

The batch, original goods receipt, purchase cost, quantity history, inspection, approver, reason, supplier-return/write-off transaction and resulting inventory movements must remain linked and auditable. No expired stock may be silently deleted, restocked, sold or automatically written off. Disposition actions must be idempotent and transactionally consistent; a partial supplier return or partial write-off must leave the remaining quantity visible and non-saleable pending further review.

**Scope boundary:** This approval establishes the expired-stock disposition policy only. It does not authorize application implementation, production migrations, automatic accounting journal entries, or Phase 2 double-entry accounting. Detailed API/schema mechanics and acceptance tests must be completed in the design documents before separate implementation authorization. Offline disposition remains unavailable unless separately designed and approved.

### DEC-016 — Owner-only POS device lifecycle control

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

For the initial release, only the business owner may enroll, replace, suspend or revoke POS devices. Managers and cashiers may not perform these actions or independently restore a revoked device. Every device-lifecycle action must be recorded in the audit history with the acting owner, affected device, business/location scope, timestamp, outcome and reason where applicable.

A device identifier is not authentication or proof of device integrity. Device use still requires a valid user session and server-side authorization. Suspended or revoked devices cannot submit new offline operations for acceptance. Unresolved queued data may be retained for controlled recovery where feasible, but must never be automatically trusted or accepted merely because it originated from a previously enrolled device.

**Still open:** enrollment proofing, device naming, maximum active-device count, replacement handling for old queued records, re-enrollment after revocation, and the exact queue export/recovery process.

**Scope boundary:** This approves the owner-only device lifecycle authority, not implementation, production enrollment, hardware attestation, a fixed device limit or a complete lost-device recovery procedure.

## 6. Explicit project boundary

This register is a review artifact. It does not change previously approved decisions and does not approve any pending option by recommendation alone.

**No implementation authorization:** no application feature code, production database migrations, live provider requests, live tax submissions, production device enrollment or deployment is authorized by this document. Such work requires completed detailed design review and separate explicit owner authorization. Production release additionally requires the relevant provider, KRA/tax, privacy/legal, security and operational validations.


### DEC-017 — Lost, replaced or damaged POS device recovery

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

When a POS device is lost, stolen, replaced or damaged, the owner revokes it promptly. The server rejects new sync operations from that device. Transactions already durably received by the server remain preserved.

Operations that exist only in the old device's local queue are not automatically accepted from a replacement device. Their recovery requires owner-authorized review and server-side duplicate/idempotency checks. Unverifiable or unrecoverable operations remain explicitly unresolved with an auditable reason; they must not be silently discarded or recreated as new transactions.

A replacement device receives its own independent device identity and enrollment. It does not inherit the old device's identity or trust. Recovery must preserve original operation identity and evidence, enforce all current authorization/payment/inventory/receipt rules, and prevent duplicate business effects.

**Still open:** recovery/export interface, proof of ownership of queued data, additional review roles, unresolved-record retention and customer/receipt handling for unrecoverable sales.

**Scope boundary:** This approves the recovery principles only. It does not authorize implementation, automatic recovery, acceptance of unverified offline data or production device enrollment.


### DEC-018 — Offline/server transaction conflict resolution

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

The system must not use silent last-write-wins for sales, payments or inventory. The server is authoritative for accepted business state. Exact duplicate submissions with the same stable operation identity and unchanged content return their original durable result. Altered-content replays and conflicts against authoritative state are rejected or held for controlled review; they never overwrite accepted server records.

Managers may review ordinary operational conflicts only within explicitly granted permissions. They cannot bypass payment verification, financial-integrity or security controls. Elevated financial/security conflicts require appropriate elevated authorization. Every resolution preserves evidence and records reviewer, decision, reason, timestamp and outcome; completed source records are corrected through linked auditable actions, not edited in place.

**Still open:** conflict taxonomy, detailed permission boundaries, review/escalation workflow, time limits, customer handling and offline messaging.

**Scope boundary:** This approves the conflict-resolution principles, not an unrestricted manager override, a finalized permission matrix or implementation authorization.


### DEC-019 — Offline synchronization ordering and interruption

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

Synchronization must validate the authenticated user session and enrolled device before processing queued operations. Required catalog/configuration/version checks precede dependent business operations. Queued operations are processed in dependency order; sales and their dependent records must respect coherent server-side transaction boundaries and authoritative payment/receipt workflows.

Each operation retains a stable identity and is idempotent. On interruption, committed outcomes remain durable and uncommitted operations remain visibly pending/queued for safe retry. A failure must not silently discard dependent records or allow them to be accepted out of order. Independent operations may proceed only where dependencies and business invariants permit.

**Still open:** queue schema and dependency representation, independent-branch scheduling, retry/backoff/expiry, batch sizing, progress UX and detailed provider reconciliation.

**Scope boundary:** This approves the synchronization direction, not the detailed queue algorithm or implementation authorization.


### DEC-020 — Offline queue prioritization

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

The queue uses three scheduling classes:
- **Critical:** sales, payments and inventory-affecting operations.
- **Operational:** stock counts, purchase receipts and other operational updates.
- **Informational:** non-critical notifications and analytics updates.

Priority is a scheduling preference only. It never overrides dependency order, authorization, idempotency, atomicity or server-side business rules. A payment cannot run before its prerequisite sale. Blocked/conflicted prerequisites keep dependent operations blocked; independent operations may proceed only when safe.

**Still open:** exact operation mapping, fairness/starvation prevention, priority aging, queue capacity/backpressure, batch limits and critical sub-priorities.

**Scope boundary:** This approves the priority classes and safety rule, not the detailed scheduling algorithm or implementation authorization.


### DEC-021 — Retry and failure handling

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

Temporary failures receive automatic retries with increasing delays. Permanent validation/business-rule failures are not repeatedly retried unchanged. Conflicts go to authorized review. The system records attempts, timestamps, failure categories and outcomes. At the configured retry limit, automatic retries stop and the operation is quarantined for authorized review; the operation and its evidence are retained, never silently deleted.

Every retry preserves the original stable operation/idempotency identity. If the server committed an operation but its response was lost, an exact retry returns the original durable result without duplicate business effects.

**Still open:** error taxonomy, retry limit and delay schedule/jitter, quarantine permissions and resolution workflow, alert thresholds and diagnostic retention.

**Scope boundary:** This approves retry/failure principles, not fixed retry settings, a finalized quarantine workflow or implementation authorization.


### DEC-022 — Offline synchronization monitoring and alerts

**Status:** **Approved — owner explicitly approved on 11 December 2026.**

The system will provide queue visibility for pending, accepted, blocked, failed and quarantined operations; configurable age warnings; notifications for repeated failures and unresolved conflicts; last-successful-sync visibility per POS device; and an owner-facing business-wide synchronization-health dashboard. Visibility is role-based. Duplicate/noisy alerts must be suppressed and thresholds configurable.

Monitoring is informational and read-only with respect to business transactions. Alerts must never independently alter or approve sales, payments, refunds, inventory or financial records.

**Still open:** exact thresholds, notification channels, grouping/escalation, retention, detailed role-to-field visibility and dashboard refresh behavior.

**Scope boundary:** This approves monitoring and alerting principles, not exact operational settings, a finalized permission matrix or implementation authorization.

### DEC-023 — Retention of unresolved offline operations

**Status: Approved by owner.** Unresolved offline operations and supporting evidence must be durably preserved for controlled investigation and recovery. Quarantined sales, payments and inventory-affecting operations must never be automatically deleted. Retention periods may vary by record category and must be defined after legal, privacy and operational review; no numeric schedule or blanket indefinite retention period is approved here. Approaching a retention limit must be escalated to the owner before any permitted archival or disposal. Archival, resolution and authorized disposal must be attributable and auditable, with role-controlled access and data minimization. Record-category schedules, legal holds, archival format, redaction, access roles and disposal authority remain open. This decision does not authorize implementation.

### DEC-024 — Offline conflict investigation and resolution authority

**Status: Approved by owner.** Cashiers may view the status of their own submitted operations and provide explanations/supporting information, but cannot approve or execute conflict resolutions. Managers may investigate ordinary operational conflicts and act only within explicitly granted permissions and established business rules. Owners may review all cases, approve elevated resolutions and authorize exceptional recovery actions. Automated classification, retry and evidence preservation must never bypass required human approval or financial/security controls. Elevated financial, payment-verification, inventory-integrity, security or privacy exceptions require owner authorization unless a separate explicit delegation policy is approved. All investigation and resolution steps must be attributable and auditable; original evidence is preserved and corrections use linked actions. Exact permission keys, thresholds, escalation, separation-of-duties and evidence requirements remain open. No unrestricted manager override or implementation is authorized.

### DEC-025 — Evidence required to resolve an offline conflict

**Status: Approved by owner on 11 December 2026.**

A conflict case must preserve a proportionate evidence package sufficient to reconstruct the original submission, server decision, investigation, required approval and final outcome. As applicable, evidence includes: original stable operation ID and device ID; original submitted transaction/envelope and payload hash; server-side rejection/conflict reason; relevant authoritative stock, payment or transaction records; investigator identity, explanation, supporting evidence and proposed resolution; approver identity and decision where approval is required; timestamps; and final outcome with references to linked corrective actions.

Evidence is role-controlled and data-minimized. Preserve the original submission; corrections are separate linked actions. Mask or exclude unnecessary customer personal data and payment details. Evidence cannot bypass DEC-024 authority, payment verification, inventory integrity or other security controls.

**Still open:** evidence schema, payload canonicalization/hash details, integrity protection, field-level access, redaction, attachment limits, retention/legal holds and export. **Scope boundary:** evidence principles approved only; no implementation authorization.

### DEC-026 — Evidence integrity protection

**Status: Approved by owner on 11 December 2026.** Preserve original offline submissions and evidence as immutable records. Compute SHA-256 hashes over deterministic canonical payload representations, retain algorithm/canonicalization metadata, and periodically recompute hashes to detect changes. A mismatch is an integrity incident for controlled investigation; never silently overwrite the original payload or hash. Record attributable, timestamped audit events for evidence receipt and investigation/resolution steps. Corrections remain separate linked actions. Access is role-controlled and data-minimized.

A plain hash detects payload changes but does not authenticate the submitter or independently prevent a privileged actor from changing both payload and digest. Authentication, device controls and authorization remain required; protected/independently retained audit checkpoints or storage separation must be evaluated. Blockchain is not required absent a demonstrated need.

**Still open:** canonicalization/versioning, digest metadata, hash agility, verification cadence and mismatch handling, protected audit storage, privileged-administrator controls, retention and recovery. **Scope boundary:** principles only; no implementation or migration authorization.

### DEC-027 — Audit log protection

**Status: Approved by owner on 11 December 2026.**

Audit records are append-only for ordinary application workflows. Existing records cannot be edited or deleted through normal business functions; corrections must be separate linked events. Database permissions and application architecture must prevent ordinary application accounts from updating/deleting audit records; UI-only restrictions are insufficient.

PostgreSQL remains the initial operational audit store. The design adds separately controlled protected backups/archive, periodic cryptographic integrity verification and protected checkpoints. Sensitive audit views/exports, permission changes, integrity verification and unauthorized modification attempts must be attributable and monitored.

**Still open:** archive provider and separation of duties, checkpoint design, verification cadence, privileged-administrator controls, monitoring/escalation, retention, key custody and recovery/restore procedures. These require detailed design and deployment evaluation.

**Scope boundary:** Principles approved only; no implementation, production migration or deployment authorization.

### DEC-028 — Audit failure and business-action consistency

**Status: Approved by owner on 11 December 2026.**

Critical business actions requiring audit evidence must fail closed if the required operational audit event cannot be persisted. Where the action and audit event share a database transaction, they commit atomically; audit-write failure rolls back the action. Ordinary users cannot bypass required audit logging.

A later independent archive/backup failure does not undo an already committed business action. Preserve the operational event, record pending/failed archival state, retry safely and alert the owner if failure persists.

**Still open:** critical-action catalogue, cross-service/outbox semantics, retry/backoff, alert thresholds, degraded-mode behavior and recovery procedures.

**Scope boundary:** Principles approved only; no implementation, production migration or deployment authorization.



### DEC-029 — Independent audit archive and recovery architecture

**Status: Approved — owner explicitly selected Option B on 11 December 2026.** The selected direction is a protected independent audit archive with signed periodic integrity checkpoints.

PostgreSQL remains the operational audit store. Archive copies are delivered asynchronously through a durable, idempotent process to separately controlled protected storage. Periodic manifests/checkpoints cover defined archive batches and use cryptographic signatures with signing-key custody separated from ordinary application and database administration. Verification checks event digests, signatures, batch continuity and checkpoint linkage. Recovery combines database backup restoration with archive verification, identity-based reconciliation and explicit owner authorization before normal operation resumes.

Archive failure after a valid operational audit transaction commits does not reverse the business action. Pending archive work is retained, retried and monitored under DEC-028. Identical duplicate deliveries are idempotent; the same event identity with different content is quarantined as an integrity incident. The archive supplements rather than replaces database backups and point-in-time recovery.

**Still open:** provider/region and immutability features; retention/legal holds; event envelope, canonicalization and sequence scope; batch digest/signature design; signing-key custody, rotation and recovery; administrator separation and emergency access; verification cadence; retry/alert settings; recovery objectives; cost and runbooks.

**Scope boundary:** Option B architecture direction only. This does not approve a provider, numeric retention schedule, key-custody configuration, legal conclusion, implementation, production migration or deployment. See [Audit Archive and Recovery Specification](23-audit-archive-and-recovery-specification.md).


### DEC-030 — Offline operation lifecycle and state transitions

**Status: Approved by owner on 11 December 2026.** The owner explicitly approved the proposed offline operation lifecycle and state-transition rules. Synchronization states are `queued`, `submitting`, `pending`, `accepted`, `retry_wait`, `blocked`, `conflict`, `rejected` and `quarantined`, separate from domain and payment states. Server acceptance requires durable authoritative commit. Unknown outcomes are resolved by lookup using the original stable operation identity before retry. Retries preserve original identity/content; exact duplicate replay returns the original result; altered-content identity reuse is rejected/held as an integrity conflict. Dependencies cannot be bypassed. Permanent failures are not retried unchanged. Conflict/quarantine follows controlled investigation and preserves evidence. Accepted/rejected outcomes are terminal for that exact operation identity; corrections use separate linked actions. Electronic payment verification remains independent from synchronization acceptance.

**Still open:** queue envelope/schema, dependency graph and cycle handling, API state/error mapping, retry limits/schedule, queue capacity/expiry, local storage protection, detailed conflict workflow, payment reconciliation and acceptance-test execution. See [document 24](24-offline-synchronization-state-machine.md).

**Scope boundary:** Approval covers lifecycle and transition principles only. It does not authorize implementation, production migrations, new permission delegations, numeric retention/retry settings or deployment.


### DEC-031 — Offline queue record structure

**Status: Approved by owner on 11 December 2026.** The owner approved four logical record groups: (1) immutable original operation envelope and business payload, (2) explicit dependency records, (3) mutable synchronization-processing metadata, and (4) server outcomes and linked resolution records. Stable operation identity and context, operation type, creation timestamp, schema version and payload digest belong to the envelope. Processing metadata must not rewrite the original submission. Dependencies reference stable operation IDs. Server outcomes/corrections remain separately attributable, and diagnostics minimize customer/payment personal data.

**Still open:** exact fields, uniqueness scope, IndexedDB/server schema, canonicalization, local encryption/key custody, access controls, retention, capacity/expiry, dependency graph rules and test execution. See [document 25](25-offline-queue-and-dependency-design.md). Approval covers logical structure only; no implementation, production migration or deployment is authorized.


### DEC-032 — Offline dependency architecture

**Status: Approved by owner on 11 December 2026.** The owner approved explicit directed dependencies using stable operation IDs; server-side validation; acyclic dependency graphs; same-business and authorized device/user scope validation; dependent operations blocked until prerequisites reach an allowed accepted outcome; atomic business effects coordinated within domain transactions; safe independent branches permitted; and payment-provider verification separate from sale synchronization.

**Still open:** exact dependency types, maximum graph depth, cycle-error handling, safe parallel processing, concurrency-safe cycle prevention and final database constraints. See [document 26](26-offline-dependency-types-and-enforcement.md). Approval covers architecture direction only; it does not authorize implementation, production migrations or deployment.


### DEC-033 — Dependency types and database enforcement

**Status: Approved by owner on 11 December 2026.** The owner approved three queue dependency types: `requires_accepted_operation`, `requires_domain_record` and `requires_resolution`. Atomic domain workflows remain separate transaction boundaries, not queue dependency types. A dedicated relational dependency table with foreign keys, uniqueness, self-reference prevention, valid-type constraints, same-business scope enforcement and concurrency-safe cycle prevention is approved in principle. Rejected prerequisites do not automatically release dependents.

**Still open:** exact schema names, PostgreSQL locking/serialization strategy, graph limits and API contracts. See [document 27](27-dependency-graph-limits-and-safe-parallel-processing.md). This approval does not authorize implementation, production migrations or deployment.


### DEC-034 — Dependency graph limits and safe parallel processing

**Status: Approved by owner on 11 December 2026.** The owner approved maximum 20 direct prerequisites per operation; maximum dependency-chain depth 25; maximum 100 new operations per synchronization batch; maximum 500 new dependency edges per batch; initially one active mutating synchronization operation per POS device and up to two independent mutating operations per business across devices. Operations that contend for shared business resources must be serialized or safely coordinated through database concurrency controls. Scheduling must preserve dependency order, fairness and backpressure without silently discarding queued work. Over-limit submissions receive explicit validation outcomes and original queue records remain preserved.

**Scope boundary:** Design limits and launch scheduling constraints only. Load/concurrency testing and review are required before increasing launch concurrency. No implementation, production migration or deployment is authorized. See [document 27](27-dependency-graph-limits-and-safe-parallel-processing.md).

## DEC-035 — Dependency failure, cancellation and recovery

**Status: APPROVED — 11 December 2026**

- Failed prerequisites leave dependent operations blocked; no automatic cascade deletion or cancellation.
- Preserve original operations, submitted dependency declarations and evidence.
- Corrections are new linked operations; original rejected submissions remain immutable.
- Revalidate every dependent independently after prerequisite correction.
- Cancellation is explicit, authorized, attributable and auditable; it never erases the original operation.
- Submitted dependency declarations are not silently edited; authorized corrections are separately recorded and validated.
- Existing investigation and elevated-approval boundaries remain unchanged.

**Still open:** operation-specific cancellation eligibility, cancellation lifecycle states/API, dependent revalidation rules, partially accepted branches, exact permissions and evidence requirements. No implementation, production migration or deployment authorization.

## DEC-036 — Cancellation eligibility and accepted-operation reversal

**Status: APPROVED — 11 December 2026**

- Eligible operations not yet accepted by the server may be explicitly cancelled after authorization and dependency-impact checks.
- Unknown outcomes must be resolved through durable server lookup using the original operation identity before cancellation is considered.
- Accepted operations remain immutable and are corrected through linked business workflows (for example, returns, refunds, reversals or inventory adjustments).
- Cancellation never automatically cancels dependent operations.
- Elevated payment, financial and inventory-integrity cases require owner authorization unless explicitly delegated.

**Open:** eligibility by operation type, lifecycle/API contract, correction-workflow mapping, permissions, dependency handling and evidence requirements. No implementation, production migration or deployment authorization.


### DEC-037 — Operation-specific cancellation eligibility

**Status:** **Approved by the owner on 12 December 2026.** The owner approved the conservative eligibility direction and universal safeguards in [Document 30](30-operation-specific-cancellation-eligibility-matrix.md). Eligible not-yet-accepted operations may be cancelled only through explicit authorization and auditable handling. Unknown outcomes require durable server lookup first; accepted operations remain immutable and require linked domain correction workflows. Payment/refund decisions require authoritative provider-state verification. Cancellation never cascades to dependents. The operation-category matrix is approved as a direction; exact subtype preconditions, supplier commitment rules, permission keys, API/state contracts and provider mappings remain open. No implementation, production migration or deployment is authorized.


### DEC-038 — Cancellation request and approval workflow

**Status:** **Approved by the owner on 12 December 2026.** The owner approved the controlled workflow in [Document 31](31-cancellation-request-and-approval-workflow.md): request with reason; authoritative status and eligibility checks; dependency-impact review; existing-permission assessment; authorized approval where required; immediate pre-execution revalidation; and attributable final outcome. A request alone never cancels an operation. Changed facts require renewed review. No automatic dependency cascade or new permission delegation is created. Exact permission keys, approver mapping, separation of duties, thresholds, expiry and API/state contracts remain open. No implementation, production migration or deployment is authorized.


### DEC-039 — Cancellation request withdrawal and expiry

**Status:** **Approved by the owner on 12 December 2026.** The owner approved withdrawal before final execution subject to authorization/current state, configurable expiry for stale requests, no automatic cancellation of the underlying operation or dependent operations, fresh checks/approvals for a new request, preserved request history and race-safe terminal outcomes. See [Document 32](32-cancellation-request-withdrawal-and-expiry.md). Numeric expiry duration, configuration authority, role permissions, notifications and API/state contracts remain open. No implementation, production migration or deployment is authorized.


### DEC-040 — Cancellation workflow notifications and reminders

**Status:** **Approved by the owner on 12 December 2026.** The owner approved lifecycle notifications for submission, approval required, pending reminders, approval/rejection, withdrawal, expiry and approaching expiry. Notifications are informational only, authorization-scoped, privacy-minimized, idempotent and safely retryable; delivery status is separate from cancellation/business state. Reminders stop at terminal outcomes and cannot extend expiry. See [Document 33](33-cancellation-workflow-notifications-and-reminders.md). Channels, providers, reminder intervals, preferences/consent and escalation remain open. No implementation, provider integration, production migration or deployment is authorized.


### DEC-041 — Staged notification-channel architecture

**Status:** **Approved by the owner on 12 December 2026.** The owner approved in-app notifications as the mandatory Phase 1 channel; email as a possible Phase 2 addition after initial application validation and separate channel-specific design; and SMS and/or push as possible Phase 3 channels only if actual usage justifies the added cost and complexity. Notifications remain informational, authorization- and business-scoped, privacy-minimized and idempotent; linked access is re-authorized and channel delivery never changes business state. See [Document 34](34-notification-channel-architecture.md). Exact notification contracts, preferences, consent, retention, provider selection, retry and external-channel activation remain open. No implementation, production migration, provider integration, live external notification delivery or deployment is authorized.


### DEC-042 — Notification reminder intervals, quiet hours and escalation

**Status: Approved by the owner on 12 December 2026.** The owner approved the initial cancellation-request reminder policy: notify the designated approver when approval is required; send reminders after 4 and 12 hours; escalate an unresolved request to the owner after 24 hours; and send a further owner reminder after 48 hours. Default quiet hours are 9:00 PM–7:00 AM. Routine reminders due during quiet hours are deferred until quiet hours end. Reminder intervals and quiet hours are owner-configurable.

Reminders stop when the request reaches an approved, rejected, withdrawn or expired terminal outcome. Delayed reminders do not extend expiry. Escalation is informational and never automatically approves, rejects or cancels an operation. Duplicate suppression, authorization-scoped recipients, auditability, privacy minimization and separation of notification status from business/request state remain mandatory.

**Still open:** exact elapsed-time/calendar scheduling semantics, owner configuration permissions and bounds, timezone handling, behavior when a reminder is repeatedly deferred, recipient mapping where multiple approvers exist, and detailed scheduler/API/UI contracts. Critical security alerts remain outside this routine cancellation-reminder policy. This approval does not authorize implementation, production migrations, external notification providers or delivery, or deployment.


## DEC-064 — Notification severity classification and reclassification authority

**Status: Approved by the owner on 12 December 2026.** The proposed hybrid authority model is documented in [document 57](57-dec064-notification-severity-reclassification-authority.md). The system assigns initial severity from documented, versioned category rules. Staff may report a suspected misclassification but cannot directly change severity. Managers may propose corrections for ordinary operational notifications within their existing scope. The owner may authorize exceptional ordinary-business reclassification with a reason and preserved original classification. Security notifications use a restricted security-review path; ordinary business-role permissions cannot lower or suppress them. Every review/change is attributable, audited and re-authorized immediately before commit.

**Still open:** category thresholds/evidence/rule versioning; manager-proposable categories; categories eligible for owner-authorized lowering; restricted security-review roles; review states/API/events and acceptance tests.

**Scope boundary:** DEC-064 was approved as part of the consolidated implementation-readiness authorization in [document 58](58-implementation-readiness-and-first-coding-milestone.md). Detailed category rules, review APIs/events, acceptance tests and any permission changes require feature-level design and implementation within a separately planned milestone. This decision does not authorize production migrations, external providers, live delivery or deployment.
