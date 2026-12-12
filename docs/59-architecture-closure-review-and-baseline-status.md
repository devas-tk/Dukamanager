# 59 — Architecture Closure Review and Baseline Status

**Review date:** 12 December 2026  
**Repository:** `devas-tk/Dukamanager`  
**Review basis:** Architecture and requirements documents 01–58, consolidated decision register (document 19), and the owner's consolidated implementation-readiness authorization (document 58).  
**Status:** **Architecture baseline accepted for phased implementation; full feature and production architecture closure remains open.**

## 1. Executive conclusion

Dukamanager does not need another broad architecture-design cycle before engineering continues. The product direction, principal system boundaries, technology stack and many important business invariants have been documented and owner-approved. The approved Milestone 1 scope is sufficient to continue building the local engineering foundation.

However, it would be inaccurate to label the entire architecture fully complete. Several approved decisions define direction but leave detailed contracts, thresholds, evidence rules, concurrency behavior or acceptance tests open. Other decisions remain explicitly pending owner approval or external validation. Those gaps must be closed before implementing the affected high-risk workflows or declaring production readiness.

This review therefore establishes three distinct states:

1. **Baseline architecture:** sufficiently defined to guide the modular-monolith foundation and phased module implementation.
2. **Feature-level architecture:** partially complete; detailed design and validation must precede the corresponding feature.
3. **Production architecture:** not closed; deployment, privacy/legal, provider, recovery and operational evidence remain outstanding.

This is a closure assessment, not a new owner decision and not an expansion of the approved implementation scope.

## 2. Confirmed architecture baseline

The following direction is treated as established and is not reopened by this review:

- General retail shop-management system for the Kenya launch market, using KES.
- One shop location at launch, with business and shop-location scoping designed into the data model for future expansion.
- Responsive Next.js/TypeScript PWA frontend.
- ASP.NET Core Web API backend.
- PostgreSQL with EF Core/Npgsql.
- Modular monolith rather than distributed microservices for the initial product.
- Owner, manager and cashier/staff role model, subject to the approved permission matrix and remaining sensitive controls.
- Server-authoritative business rules, authorization, transaction integrity and financial calculations.
- Moving weighted-average inventory valuation per product/location, with batch/expiry traceability separate from the valuation pool.
- Cash and M-Pesa payment direction; card payments deferred.
- Source-linked operational financial records for Phase 1, preserving a migration path to a separately approved double-entry accounting phase.
- In-app notifications as the mandatory first notification channel.
- Offline-capable POS architecture with durable operation records, idempotency, explicit dependencies, conflict review and controlled synchronization; offline sale acceptance itself remains gated.
- Append-only source history, linked correction/reversal workflows and attributable audit events.
- Local Docker Compose development and automated CI as the engineering foundation.

## 3. Decision register interpretation

The owner has approved a substantial set of architectural directions through DEC-001 to DEC-064. Approval of a direction does not mean every implementation detail is settled.

In particular:

- DEC-001 and DEC-002 establish the initial financial-record and inventory-costing directions.
- DEC-013 to DEC-022 establish important pricing, expiry, device and synchronization directions.
- DEC-023 to DEC-034 establish queue, dependency and processing principles, with implementation-level schema, concurrency and operational details still to be validated.
- DEC-035 to DEC-042 establish cancellation and notification workflow directions, while exact permissions, state/API contracts, timing semantics and recipient mappings remain open.
- DEC-064 establishes the hybrid notification severity and reclassification authority model. Category thresholds, review states, API/events, security-review roles and tests still require detailed design.

The consolidated register remains authoritative for the exact status of each decision. No proposed or externally pending item is treated as approved by this review.

## 4. Open architecture gates

These gates do not all block local foundation work. They block the affected feature or production release until resolved.

| Gate | Current position | Required closure before affected feature/release |
|---|---|---|
| DEC-003 — Offline POS risk policy | Proposed; owner/security approval required | Approve offline transaction eligibility, stale-price handling, stock conflicts, queue expiry and lost-device policy before enabling offline sales. |
| DEC-004 — Identity and account security | Proposed; owner/security approval required | Approve MFA scope, session/refresh rules, owner recovery authority, device trust and privileged-action reauthentication before production identity workflows. |
| DEC-005 and DEC-007 — Privacy, hosting and retention | Legal/privacy and owner validation pending | Complete data inventory, purpose/access mapping, retention schedule, hosting/processor assessment, privacy notice and data-subject handling before production personal-data processing. |
| DEC-006 — Financial approval thresholds | Exact values not approved | Set owner-approved refund, discount, adjustment, expense and separation-of-duties limits before enabling the corresponding approvals. |
| DEC-008 — Tax/eTIMS | External validation pending | Confirm applicable Kenyan tax treatment, statutory receipt requirements and approved eTIMS route before live statutory submission or compliance claims. |
| DEC-009 — Daraja/M-Pesa | Provider validation and merchant onboarding pending | Validate supported initiation, callback, settlement and refund/reversal behavior before live payment integration. |
| DEC-010 — Recovery objectives | Targets recorded; operational evidence/ownership pending | Assign operational owners and verify backup, restore, RPO/RTO and incident procedures before production. |
| DEC-011 — Rounding, tax reversals and partial refunds | Technical rules drafted; accounting/tax validation pending | Finalize deterministic examples and validate unresolved accounting/tax treatments before enabling financial posting. |
| DEC-012 — Performance and service limits | Engineering defaults proposed; measurement required | Define workload assumptions, run representative load/concurrency tests and set release thresholds. |
| DEC-026–029 — Audit protection and recovery | Core principles approved; archive/key custody and recovery details open | Complete archive provider, key custody, verification, recovery and failure-handling design before claiming production audit resilience. |
| DEC-064 — Severity implementation details | Authority model approved; detailed rules open | Define categories, thresholds, evidence, review states, permitted transitions, security-review authority and acceptance tests before implementing severity reclassification. |

Further approved-direction details remain open in cancellation, offline dependency and notification documents. Their open items must be resolved when those modules are scheduled; they do not justify reopening the whole system architecture.

## 5. Document and specification readiness

The repository contains substantial requirements, architecture, database, calculation, API, security, transaction-integrity and test-strategy documentation. Their maturity is not uniform.

- Documents 01–12 provide the initial product/system architecture and decision history.
- Documents 13–14 contain physical database and calculation design; the physical schema must be reconciled against the entity/data dictionary and the implementation model before migrations are generated.
- Document 15 is explicitly an API contract/state-transition design draft, not proof that those endpoints exist or are implemented.
- Documents 16–18 provide security, transaction-integrity and testing design; each module still needs traceable implementation tests.
- Documents 19 onward preserve owner decisions and specialized designs. Approved direction must not be mistaken for completed API, schema, UI, permission or test specifications.
- Document 58 authorizes Milestone 1 only and remains the controlling scope boundary for implementation.

Before a business module is implemented, its design package must identify: domain entities and invariants; database constraints/indexes; API commands and read contracts; authorization and business scope; state transitions; audit events; concurrency/idempotency behavior; failure/recovery behavior; and unit/integration/acceptance tests.

## 6. Architecture closure criteria

The overall architecture may be declared feature-design complete only when:

1. Every launch-critical workflow maps to approved requirements, domain rules, database constraints, API contracts and state transitions.
2. Every sensitive decision is either explicitly approved or clearly excluded from the release.
3. Financial calculations have deterministic examples and independently reviewed accounting/tax assumptions where required.
4. Tenant/business isolation, authorization, audit and concurrency controls are testable end to end.
5. Offline behavior has an approved risk policy and tested device/queue/recovery lifecycle before activation.
6. External integrations are based on current provider specifications and tested using approved non-production environments.
7. The test strategy maps every critical invariant to automated tests and release evidence.
8. The architecture documents match the code actually delivered and clearly distinguish implemented, planned, gated and deferred capabilities.

Production architecture readiness additionally requires validated hosting, privacy/legal controls, secrets/key custody, backup/restore evidence, monitoring, incident response, provider onboarding and operational ownership.

## 7. Implementation direction

Continue Milestone 1 without reopening settled architecture decisions:

- Stabilize and verify the .NET/Next.js solution, Docker Compose and CI.
- Add safe configuration, structured logging, correlation and health/readiness behavior.
- Establish EF Core development migration tooling without applying production migrations.
- Add foundational tests and keep the repository documentation synchronized with actual code.
- Continue with module implementation only when its specific high-risk design gates are closed.

Do not enable offline sales, production authentication/recovery, financial approval workflows with guessed thresholds, live M-Pesa/eTIMS, external notifications or production deployment under the Milestone 1 authorization.

## 8. Final status

**The architecture baseline is approved and sufficiently complete to continue phased engineering. The complete feature architecture and production architecture are not yet closed.**

The next work is controlled specification closure alongside implementation—not another open-ended architecture phase. This review creates no new permissions, owner decisions, production authorization or external integration approval.
