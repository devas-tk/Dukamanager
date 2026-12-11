# No Eligible Approver: Pending and Escalation Policy

**Decision:** DEC-044  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Cancellation requests for which no currently eligible approver is available  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define safe behavior when a cancellation request requires approval but the system cannot identify an available, currently authorized approver.

## 2. Approved controlled-pending policy

1. Keep the cancellation request pending and preserve its original operation, request, evidence and history.
2. Never automatically approve, reject, withdraw, expire early or execute cancellation merely because no approver is available.
3. If no eligible manager is available for a manager-approvable case, notify the owner that authorized approval coverage is unavailable.
4. If the case requires owner approval, route it to the owner directly. Do not substitute a manager or other user.
5. Re-evaluate the eligible approver set when relevant permissions, business/shop scope, assignments or request requirements change, and before any decision is accepted.
6. When an eligible approver becomes available, assign or notify according to DEC-043's primary-approver/fallback policy.
7. Continue the approved DEC-042 reminders and escalation rules where applicable. Reminder or escalation activity does not change request state or grant authority.
8. If no authorized approver becomes available, leave the request unresolved for owner intervention. Preserve it for review under the approved retention and escalation controls.
9. Any change to assignment, eligibility, escalation or final outcome must be attributable and auditable.

## 3. Owner unavailability

An owner-only request remains pending if the owner is unavailable. The system must not silently delegate it to a manager. Any future delegation mechanism would require a separate explicit owner decision defining eligible delegates, scope, duration, revocation and sensitive-case exclusions. No such delegation is approved by DEC-044.

## 4. Safeguards

- Existing role permissions and business/shop scope remain authoritative.
- Notification recipients must be revalidated for current access.
- Cashiers cannot approve their own submitted requests.
- Elevated payment, financial, inventory-integrity, security and privacy cases retain their existing owner-approval boundary unless separately and explicitly delegated.
- No-approver status is informational; it is not an approval, rejection or cancellation state.
- Preserve original operation and evidence. No cascade cancellation or deletion.
- Reminder, notification, reassignment and retry processing must be idempotent and auditable.

## 5. Relationship to prior decisions

- DEC-038 governs the cancellation request and approval workflow.
- DEC-040 governs cancellation workflow notifications.
- DEC-041 establishes in-app notifications as the mandatory Phase 1 channel.
- DEC-042 defines reminders, quiet hours and owner escalation.
- DEC-043 defines primary approver assignment and fallback among eligible approvers.
- DEC-044 defines the safe pending behavior when that process cannot identify an eligible approver.

## 6. Open details

- Exact definition of temporary unavailability versus ineligibility.
- Whether the system may infer availability from recent activity, and what privacy limits apply.
- Owner notification timing and duplicate suppression when no approver exists.
- Behavior for multiple owners or owner account recovery.
- Whether and how an owner may later authorize a narrowly scoped delegate through a separate decision.
- API/state representation, dashboard visibility, operational service-level targets and acceptance-test fixtures.

## 7. Planned acceptance tests

Tests must verify that no eligible manager leaves the request pending and notifies the owner; owner-only cases never route to a manager; permission revocation removes a user from eligibility; newly eligible approvers are selected under DEC-043; notification/reminder retries do not duplicate logical events; no timeout or lack of response auto-approves or auto-cancels; request/evidence history remains preserved; access is rechecked before decisions; and all assignment/escalation/outcome events are auditable. Tests are planned, not executed.

## 8. Authorization boundary

DEC-044 approves the controlled-pending policy only. It does not authorize new permission grants or delegation, application implementation, production database migrations, external notification provider selection or integration, live notification delivery, deployment or live data changes.


## DEC-045 — Owner unavailable

For owner-only requests, owner unavailability does not permit manager fallback or implied delegation. Keep the request pending, preserve its evidence and history, and continue only informational notifications/reminders. Any emergency-delegation mechanism requires a separate explicit owner decision. See [Document 38](38-owner-unavailability-and-owner-only-approval.md).
