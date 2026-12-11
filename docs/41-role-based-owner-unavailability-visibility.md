# Role-Based Visibility of Owner-Unavailability Status

**Decision:** DEC-048  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Who may view owner-declared unavailability and related operational status  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define a privacy-preserving visibility model so staff can understand approval workflow status without receiving unnecessary personal or account-security information.

## 2. Approved visibility policy

### Owner

An owner may view the full unavailability declaration and relevant history within the owner's authorized business scope, subject to the applicable security controls.

### Manager

A manager may view only the operational information necessary to handle pending approvals. For example, the manager may see that an owner-only approval remains pending and that no manager action is available. The manager must not see private absence reasons or sensitive account-security details merely by virtue of the manager role.

### Cashier

A cashier may see only the operational fact that an owner-only approval is pending where that fact is needed to understand the workflow. The cashier must not see personal availability details, declaration reasons or sensitive account-security information.

### Sensitive account-security information

Details about account lockout, access failures, recovery or other security conditions remain restricted to specifically authorized roles and workflows. The role-based visibility policy does not make those details generally visible to managers or cashiers.

## 3. Authorization and privacy safeguards

- Apply least privilege and business/shop scope checks on every request.
- Use role-specific response fields/view models; do not send hidden sensitive fields to the client and merely conceal them in the interface.
- Re-evaluate authorization when a notification link or request view is opened.
- Do not expose personal reasons, security diagnostics or unnecessary personal data in notification previews, logs or ordinary operational screens.
- Record access to sensitive declaration/security details according to the approved audit policy.
- A user who loses a role, permission or business scope must immediately lose access on subsequent authorization checks.
- Visibility does not grant approval, delegation, reassignment, cancellation or other workflow authority.

## 4. Examples

- A manager sees: “Owner-only approval pending.” The manager cannot approve it and is not shown the owner's private reason for being unavailable.
- A cashier sees: “This operation is awaiting owner approval.” The cashier is not shown the declaration duration or reason.
- An authorized owner can inspect the declaration and its relevant history.

## 5. Open design details

- Exact permission keys and field-level view model.
- Multi-owner visibility and ownership scope.
- Which declaration-history events are visible to each role.
- Audit event details for sensitive views and exports.
- Notification preview wording and API response contracts.
- Acceptance-test coverage and privacy review.

## 6. Planned acceptance tests

Tests must verify owner access within scope; manager access limited to operational status; cashier access limited to pending owner-only approval status; no sensitive fields sent to unauthorized clients; denial after role/scope revocation; authorization re-check on linked views; sensitive account-security detail restrictions; audit of protected views; and proof that visibility never grants approval authority. Tests are planned, not executed.

## 7. Authorization boundary

DEC-048 approves the visibility direction only. It does not authorize implementation, production database migrations, permission changes, external notification provider selection or integration, live notification delivery, deployment or live data changes.


## DEC-049 — Exact starting visibility matrix

DEC-049 refines this role-based policy through the starting field-level matrix in [document 42](42-role-specific-owner-unavailability-visibility-matrix.md). The server must filter fields by role, permission and business/shop scope. In particular, sensitive account-security details require a separate specifically authorized security workflow, including for owners; managers and cashiers do not receive them through ordinary availability views. The matrix grants no workflow authority.


## DEC-050 — Owner-controlled return-time disclosure

DEC-050 refines manager visibility: the owner may enable or disable sharing of the scheduled expected return time. When disabled, the time is omitted from manager server responses; cashiers never receive it. Personal reasons and sensitive security details remain restricted. See document 43.


## DEC-051 — Disabled-by-default sharing

Manager access to the scheduled expected return time is disabled by default for each new declaration. The owner must explicitly enable sharing per declaration. Cashiers never receive the time. Server-side field omission and current authorization checks are required. See document 44.


## DEC-052 — Audience selection

The owner may enable expected-return-time sharing for all currently authorized managers in scope or only selected eligible managers. The server must enforce the selected audience and recheck current eligibility on every read. Cashiers never receive the time. See document 45.


## DEC-053 — Selected manager eligibility loss

A selected manager who loses current eligibility immediately loses access to the expected return time. No automatic replacement occurs; the owner is notified to review the audience. Restored eligibility requires owner confirmation/reselection before access resumes. See document 46.


## DEC-054 — No backup manager in initial release

No backup-manager preselection or automatic substitution is supported in the initial release. The owner must manually update the audience after an eligibility-loss notification. See document 47.
