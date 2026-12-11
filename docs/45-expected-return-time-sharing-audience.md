# Expected-Return-Time Sharing Audience and Manager Selection

**Decision:** DEC-052  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Audience selection for owner-controlled expected-return-time disclosure  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define who may see an owner's scheduled expected return time after the owner explicitly enables sharing for an individual unavailability declaration.

## 2. Approved policy — Option 3 (all or selected managers)

1. DEC-051 remains in force: sharing is disabled by default for every new declaration.
2. When enabling sharing for a declaration, the owner may choose either:
   - **All authorized managers:** all managers who are currently authorized within the relevant business/shop scope may see the scheduled end time; or
   - **Selected managers:** only specifically selected managers who are currently authorized within that scope may see it.
3. The owner may change the audience while the declaration is active. Every change is attributable and audited.
4. Selection is limited to eligible manager accounts in the same relevant business/shop scope. The owner cannot use this setting to grant a role, permission, business membership or approval authority.
5. Cashiers never see the expected return time, even if a user is selected accidentally or also holds another account context without the required current manager authorization.
6. If a selected manager loses the required role, permission, account eligibility or business/shop scope, disclosure stops immediately. Restoring eligibility does not bypass a fresh authorization check.
7. If a manager is added to the selected audience, access begins only after the change is committed and the manager is currently eligible.
8. If the owner changes from selected managers to all authorized managers, access expands only to currently eligible managers in scope. If the owner changes from all to selected, access is restricted to the selected eligible managers.
9. Open-ended declarations have no scheduled return time to disclose.
10. Personal absence reasons and sensitive account-security details remain restricted under DEC-048/049. This setting controls only the scheduled expected return time.
11. Audience selection never delegates owner-only decisions, changes approver assignment/fallback, or changes any pending request or underlying operation.

## 3. Enforcement safeguards

- Server-side authorization and audience filtering are mandatory; frontend-only hiding is insufficient.
- Re-evaluate current role, permissions, account status, business/shop scope, declaration sharing state and selected audience on every read and linked-view access.
- Never send the scheduled time to non-selected managers or cashiers.
- Revoke access immediately after audience removal or eligibility loss; invalidate or bypass stale cached responses.
- Do not expose the selected-manager list to users who are not authorized to administer the declaration.
- Notification previews must follow the same audience rules and must not disclose the time to unauthorized recipients.
- Audit audience mode changes, manager additions/removals and protected access.

## 4. Examples

- New declaration: sharing off; no manager sees the scheduled time.
- Owner enables “all authorized managers”: every currently eligible manager in scope may see it.
- Owner enables “selected managers” and selects Manager A: only Manager A may see it while currently eligible.
- Manager A loses manager permission: access stops even if their account remains selected.
- Owner removes Manager A: subsequent views omit the time.
- Cashier: never sees the scheduled time.

## 5. Open details

- Exact persistence model for audience mode and selected manager identifiers.
- Whether selection is scoped per shop location when the owner has multiple locations.
- Handling duplicate identities or users with multiple role assignments.
- UI wording, notification delivery integration and cache invalidation implementation.
- Audit event schema and administrative view permissions.
- Detailed API/DTO contracts and test fixtures.

## 6. Planned acceptance tests

Tests must verify sharing remains disabled by default; all-authorized mode discloses only to currently eligible managers in scope; selected mode discloses only to selected eligible managers; adding/removing a manager takes effect on subsequent reads; loss of role, permission, account eligibility or scope revokes access; cashiers never receive the time; open-ended declarations disclose no time; stale caches and notification previews do not leak it; changes are audited; and audience selection never grants authority or changes pending request state. Tests are planned, not executed.

## 7. Authorization boundary

DEC-052 approves only the all-or-selected-manager audience policy for per-declaration expected-return-time sharing. It does not authorize implementation, production database migrations, permission changes, external notification providers, live notification delivery, deployment or live data changes.


## DEC-053 — Eligibility loss and audience replacement

If a selected manager loses current eligibility, disclosure stops immediately. No automatic replacement occurs; the owner is notified to review the audience. Restored eligibility does not silently restore access; owner confirmation/reselection is required. If no selected eligible managers remain, no manager receives the time. See document 46.


## DEC-054 — Backup-manager policy

The initial release does not support preselected backup managers. Following selected-manager eligibility loss, the owner must manually update the audience; no automatic substitution occurs. See document 47.
