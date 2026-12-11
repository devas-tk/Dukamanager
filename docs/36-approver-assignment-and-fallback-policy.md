# Approver Assignment and Fallback Policy

**Decision:** DEC-043  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Assignment and fallback for cancellation-request approval notifications  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define how the system selects and notifies an approver when more than one user is eligible, without creating new permissions or weakening the existing owner-approval boundaries.

## 2. Approved hybrid policy

1. Determine the eligible approver set from existing permission grants and the relevant business/shop scope. Notification preference or availability never creates eligibility.
2. Assign one eligible user as the primary approver and send that user the immediate approval-required notification.
3. If the primary approver has not acted within a configurable fallback interval, notify the other currently eligible approver(s) as fallback candidates. The interval remains an open configuration detail and must be coordinated with the approved 4-hour/12-hour reminder schedule in DEC-042.
4. The owner may reassign the primary approver to another currently eligible user. Reassignment is attributable and audited.
5. Cases that require owner approval under existing policy are routed to the owner; ordinary manager eligibility cannot downgrade an owner-only case.
6. Recheck current permissions, business/shop scope, request status, dependencies and applicable approval requirements immediately before accepting a decision.
7. Only one final decision may be committed. Concurrent decisions must be serialized so later attempts receive the already-committed outcome and cannot overwrite it.
8. A cashier may not approve their own submitted cancellation request. Existing separation-of-duties and elevated-case restrictions remain in force.
9. If the primary approver loses the required permission or scope, they are no longer eligible; the system must select/escalate to another currently eligible approver or the owner according to the case's existing authority requirements.

## 3. Authority and safety boundaries

- This policy changes notification assignment, not the permission model.
- Being notified, being a fallback candidate, opening a notification or acknowledging it does not grant approval authority.
- No new manager delegation is created.
- Elevated payment, financial, inventory-integrity, security and privacy exceptions continue to require owner authorization unless a separate explicit delegation is approved.
- Owner reassignment cannot override statutory/provider verification, transaction-integrity requirements or the operation-specific cancellation eligibility matrix.
- All assignment, reassignment, fallback notification, permission-loss and decision outcomes must be auditable.
- Notification content remains privacy-minimized and links to an authorization-checked request view.

## 4. Relationship to reminder policy

DEC-042's immediate notification, 4-hour and 12-hour reminders, 24-hour owner escalation, 48-hour owner reminder and quiet-hours policy remain in force. The fallback interval is a separate scheduling detail to be finalized so it does not duplicate or conflict with those reminders. Reminders and fallback notifications never approve, reject, withdraw or execute cancellation.

## 5. Open details

- Exact fallback interval and whether it is measured in elapsed or business hours.
- Selection/tie-break rule among equally eligible primary approvers.
- Whether owner reassignment may target any eligible manager or only an already designated approver.
- Behavior when no eligible manager exists, the owner is unavailable, or several owners/approvers are configured.
- Interaction with quiet hours and the 4/12/24/48-hour schedule.
- Permission-key mapping, API/event contracts, UI, concurrency implementation and acceptance-test fixtures.

## 6. Planned acceptance tests

Tests must verify eligible-user filtering by current permissions and scope; primary assignment; fallback notification after the configured interval; no fallback to an unauthorized user; owner-only routing; audited owner reassignment; permission-loss handling; cashier self-approval prevention; immediate pre-decision authorization recheck; single-winner concurrent decisions; quiet-hours/reminder interaction; duplicate suppression; and proof that notification/fallback status never changes request or business state. Tests are planned, not executed.

## 7. Authorization boundary

DEC-043 approves the hybrid approver-assignment and fallback direction only. It does not authorize new permission grants, application implementation, production database migrations, external notification provider selection or integration, live notification delivery, deployment or live data changes.


## DEC-044 — No eligible approver

If no currently eligible approver can be selected, do not force an assignment or grant authority. Keep the cancellation request pending, preserve its evidence and notify the owner when no eligible manager exists. Owner-only cases remain with the owner and are not silently delegated. Re-evaluate eligibility when permissions, scope or assignments change; when an eligible approver becomes available, resume this document's primary/fallback process. See [Document 37](37-no-eligible-approver-pending-and-escalation-policy.md).


## DEC-045 — Owner-only approval boundary

The primary/fallback process in this document applies only among users already eligible for the relevant approval. It does not authorize fallback from an owner-only case to a manager. If the owner is unavailable, keep the request pending; do not silently delegate. See [Document 38](38-owner-unavailability-and-owner-only-approval.md).


## DEC-046 — Availability is not eligibility

An owner-declared unavailability period or system-detected account-access problem does not make a manager eligible for an owner-only decision. The fallback process remains limited to users already authorized for the specific case. Inactivity or missed notifications alone do not establish owner unavailability. See [Document 39](39-owner-unavailability-detection-and-declaration.md).


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.
