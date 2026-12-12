# Implementation Readiness Review — Consolidated Owner Approval

**Status:** APPROVED by the owner on 12 December 2026. Milestone 1 implementation is authorized within the scope and exclusions below.

## 1. Executive conclusion

Dukamanager has a substantial approved product and architecture baseline (DEC-001 through DEC-063). The remaining work is not a reason to continue approving every minor technical detail before any coding. A controlled first development milestone can begin once the owner approves this bounded scope and DEC-064.

The first milestone is deliberately limited to repository/solution foundation and local development infrastructure. It does not activate payment, tax, external notification, production hosting or production data changes.

## 2. DEC-064 included in this sign-off

The proposed decision in document 57 is a controlled hybrid severity-classification model:
- System assigns initial severity using documented, versioned category rules.
- Staff may report misclassification but cannot directly change severity.
- Managers may propose corrections for ordinary operational notifications within their existing authority.
- Owner may authorize exceptional reclassification with reason and preserved history.
- Security notifications use a restricted security-review path; ordinary business roles cannot lower or suppress them.
- Every review and change is attributable, audited and re-authorized at commit time.

DEC-064 was approved by the owner on 12 December 2026 as part of this consolidated review.

## 3. Genuine blockers before the first coding milestone

These are the controls that must be settled before implementing the corresponding high-risk feature. They do not all block the bounded foundation milestone.

1. **Identity and account security (DEC-004):** MFA scope, session lifetime/rotation, owner recovery authority and privileged-action step-up policy remain unresolved. Do not implement production-grade authentication/session recovery or privileged account changes until explicitly approved.
2. **Offline POS eligibility and risk policy (DEC-003):** The conservative cash-only offline proposal and excluded operation types require explicit owner/security approval. Do not enable offline sales acceptance/synchronization in the first milestone.
3. **Business isolation and authorization contracts:** Tenant/business scoping, deny-by-default authorization and object-level isolation must be designed and tested before exposing business data or enabling multi-user workflows. First milestone may establish safe scaffolding only.
4. **Financial approval thresholds (DEC-006):** Refund, stock-adjustment, discount, expense and self-approval limits are not approved. Do not enable approval workflows with guessed monetary/quantity thresholds; implement configurable policy only after owner values are supplied.
5. **Calculation and transaction rules (DEC-011 and documents 14/17):** Financially consequential sales, tax, discount, landed-cost and refund calculations require final deterministic examples, residual allocation rules and accounting/tax validation before those workflows are enabled.
6. **Audit integrity details (DEC-026 to DEC-029 and document 23):** Core operational audit principles are approved, but archive provider, key custody, verification cadence and recovery details remain open. Do not claim independent archive protection or production audit-recovery readiness.
7. **Notification severity/reclassification (DEC-064):** Must be approved before severity editing/review permissions are implemented. Initial system-assigned severity can be scaffolded only after approval of this decision.

## 4. Items that do not block local foundation coding

These can be resolved during later feature milestones, with no live or irreversible action:
- Daraja merchant onboarding, callbacks, settlement and refund support: blocks live M-Pesa integration, not provider-neutral interfaces, simulators or local test doubles.
- KRA/eTIMS applicability, statutory receipt content and approved route: blocks live tax submission/statutory compliance claims, not tax-neutral domain scaffolding or test fixtures.
- Hosting region, processor agreements, privacy notice and final retention schedule: blocks production hosting/data processing decisions, not local-only development using synthetic data.
- Backup provider, signing-key custody, restore drills and measured RPO/RTO: blocks production readiness, not local backup interfaces or test harnesses.
- Notification email/SMS/push providers: deferred; Phase 1 is in-app only.
- Performance and capacity thresholds: establish through workload assumptions and measurement before release; use conservative engineering defaults in local development.
- Detailed API examples, pagination limits, scheduler tuning, UI presentation and non-sensitive naming choices: can be finalized as the relevant module is implemented, provided approved invariants are preserved.

## 5. First coding milestone proposed for authorization

**Milestone 1 — Engineering foundation (local development only)**

In scope:
1. Inspect and document the current repository state; preserve existing files and conventions.
2. Establish the Next.js/TypeScript frontend and ASP.NET Core Web API solution structure as a modular monolith.
3. Add local Docker Compose development services for PostgreSQL and the application dependencies required for the foundation.
4. Add environment-based configuration, safe development secrets handling, structured logging, correlation IDs, consistent API error handling and health/readiness endpoints.
5. Establish EF Core/Npgsql infrastructure and a development-only migration workflow; generate and test local schema changes only where the design is sufficiently settled.
6. Establish automated unit/integration test projects and CI checks (format/build/test and secret-leak checks).
7. Add a minimal responsive application shell and API health/status integration.
8. Document exact commands to run, test and reset the local environment.

Out of scope:
- Production database migrations or applying migrations to any production database.
- Live Daraja/M-Pesa, KRA/eTIMS, email, SMS, push or other external provider integration.
- Real customer/staff personal data, production credentials or live payment transactions.
- Enabling offline sale acceptance or production device enrollment.
- Production-grade identity/recovery workflows before DEC-004 approval.
- Refund, stock-adjustment, tax, pricing, purchasing or accounting workflows with unresolved rules.
- Production hosting, deployment, domain/DNS changes or public release.
- Any permission expansion or owner-authority transfer.

## 6. Acceptance criteria for Milestone 1

- Repository builds reproducibly from documented instructions.
- Local services start and pass health checks.
- API and frontend start locally with environment-specific configuration.
- No secrets are committed; sample configuration contains placeholders only.
- Automated tests and CI pass.
- Database connectivity and development migration generation are verified without touching production.
- Errors/correlation and logs are usable without leaking credentials or sensitive data.
- README and architecture docs accurately describe what exists versus what remains planned.
- A milestone report lists changed files, commit(s), test results and remaining blockers.

## 7. Subsequent gated milestones

After Milestone 1, return for the remaining sensitive owner decisions before implementing their corresponding features: identity/security (DEC-004), offline risk (DEC-003), financial thresholds (DEC-006), privacy/retention (DEC-005/007), tax and payment external validation (DEC-008/009), rounding/accounting validation (DEC-011), and audit archive operations (DEC-026–029). These do not all need to be decided before the foundation is coded.

## 8. Consolidated owner authorization requested

The owner is asked to approve, in one decision:
- DEC-064 as specified in document 57.
- This implementation-readiness review and its distinction between immediate blockers and later release gates.
- Milestone 1 engineering foundation scope and acceptance criteria in Section 5–6.
- Permission to modify the development repository and commit local-development code on the existing main branch (or another owner-approved working branch), run local tests, and create development-only migrations where appropriate.
- Confirmation that all out-of-scope actions in Section 5 remain prohibited without separate explicit authorization.

**Decision state:** Approved. Milestone 1 local-development implementation is authorized. Production migrations, live integrations, production data processing, production deployment and all other explicit exclusions remain unauthorized.
