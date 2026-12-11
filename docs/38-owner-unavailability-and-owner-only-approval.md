# Owner Unavailability and Owner-Only Approval Safeguards

**Decision:** DEC-045  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Cancellation requests and other workflows that explicitly require owner approval  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define safe behavior when a workflow requires owner approval but the owner is unavailable to review or decide.

## 2. Approved policy

1. Keep the request pending while required owner approval is unavailable.
2. Preserve the original operation, request, evidence, dependency context and review history.
3. Never automatically approve, reject, withdraw, expire early, execute cancellation or otherwise resolve the underlying operation because the owner is unavailable.
4. Do not silently transfer owner-only approval authority to a manager, cashier, system process or another user.
5. Continue applicable notification, reminder and escalation behavior under DEC-040, DEC-041 and DEC-042. Notifications and escalations are informational and do not grant authority.
6. Recheck the owner's current authorization, account status and relevant business scope before accepting an owner decision.
7. If the owner becomes available, resume the existing approval workflow and revalidate the request, operation status, dependencies and evidence before execution.
8. Any future emergency-delegation mechanism requires a separate explicit owner decision and a separately reviewed policy. DEC-045 does not approve such a mechanism.

## 3. Relationship to no-eligible-approver handling

DEC-044 governs the case where no eligible approver is available. DEC-045 makes the boundary explicit for owner-only cases: owner unavailability does not permit a manager fallback or implied delegation. The request remains pending until an authorized owner decision or a separately approved lawful mechanism exists.

## 4. Safeguards

- Existing role permissions and business/shop scope remain authoritative.
- A manager's ordinary approval permission cannot satisfy an owner-only requirement.
- Cashiers cannot approve their own submitted cancellation requests.
- Elevated payment, financial, inventory-integrity, security and privacy exceptions retain the existing owner-approval boundary unless separately and explicitly delegated.
- No automatic business-state change occurs due solely to owner unavailability.
- Preserve original evidence and use linked, attributable actions for any later correction or resolution.
- Record relevant notification, review, access and decision events under the approved audit controls.

## 5. Open details

- Definition and detection of owner unavailability versus temporary lack of activity.
- Handling multiple owners, owner account lockout, account recovery, incapacity or business succession.
- Whether any narrowly scoped emergency delegate should ever be supported, and its eligibility, scope, duration, revocation, exclusions and audit requirements.
- Applicable legal, governance and business-continuity review before any delegation feature is designed.
- Dashboard visibility, escalation timing, API/state representation and acceptance-test details.

## 6. Planned acceptance tests

Tests must verify that an owner-only request remains pending when the owner is unavailable; no manager or system process can approve it by fallback; reminders and escalations do not alter request state or grant authority; evidence and dependency context remain preserved; owner authorization and scope are rechecked before a decision; and any future delegation cannot exist without a separate approved policy. Tests are planned, not executed.

## 7. Authorization boundary

DEC-045 approves the owner-unavailability safeguard only. It does not approve emergency delegation, new permission grants, application implementation, production database migrations, external provider selection or integration, live notifications, deployment or live data changes.


## DEC-046 — Identifying owner unavailability

DEC-046 approves a hybrid informational approach: the owner may declare a period of unavailability, and the system may surface objective access problems such as confirmed account lockout. Inactivity, missed notifications or delayed responses alone are insufficient. Neither declaration nor detection transfers approval authority or changes the pending state required by this document. See [Document 39](39-owner-unavailability-detection-and-declaration.md).


## DEC-047 — Declaration duration

The owner may declare a scheduled end or leave unavailability open-ended. Automatic expiry or owner-initiated ending changes only the availability indicator; owner-only requests remain governed by this document and are never automatically resolved or delegated. See [Document 40](40-owner-unavailability-declaration-duration-and-expiry.md).


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.


## DEC-049 — Role-specific visibility

The role-specific visibility matrix in document 42 governs owner-unavailability information shown to owners, managers and cashiers. Managers and cashiers receive only the approved operational status; neither receives personal reasons or general declaration details. Sensitive account-security information remains restricted to a separate authorized security workflow. Visibility never changes the owner-only approval boundary.


## DEC-050 — Expected return time

Managers may see an owner's scheduled expected return time only when the owner explicitly enables sharing, and only within authorized business/shop scope. Otherwise they see operational approval status only. Cashiers never see the time. This disclosure does not enable manager fallback for owner-only decisions or change pending request handling. See document 43.


## DEC-051 — Expected-return-time default

Expected-return-time sharing with managers is disabled by default for each new declaration. The owner may explicitly enable it per declaration. Cashiers never see the time. This disclosure preference does not create manager fallback or alter owner-only approval requirements. See document 44.


## DEC-052 — Manager audience

When the owner explicitly enables expected-return-time sharing for a declaration, the owner may choose all authorized managers in scope or selected eligible managers. Cashiers never see the time. This disclosure audience does not grant approval authority or change owner-only approval requirements. See document 45.


## DEC-053 — Audience maintenance during owner unavailability

If a selected manager becomes ineligible, their disclosure access stops and the owner is notified. No manager may automatically replace them or change the owner's audience while the owner is unavailable. Owner-only approval authority remains with the owner. See document 46.


## DEC-054 — Backup manager preselection

The initial release does not support backup-manager preselection for expected-return-time sharing. When a selected manager becomes ineligible, the owner is notified and must manually update the audience. Owner unavailability does not transfer audience-control authority to a manager. See document 47.
