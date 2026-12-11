# Owner-Controlled Sharing of Expected Return Time

**Decision:** DEC-050  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Optional disclosure of an owner's scheduled unavailability end time to managers  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Allow an owner to share an expected return time with managers for operational planning without making personal availability details generally visible.

## 2. Approved policy

1. The owner controls whether managers may see the scheduled end time of an owner-declared unavailability period.
2. If sharing is enabled, currently authorized managers within the relevant business/shop scope may see the scheduled end time for operational planning.
3. If sharing is disabled, managers see only the minimum operational status needed to understand pending owner-only approvals.
4. Cashiers never see the expected return time.
5. The owner may change the sharing choice. Changes apply prospectively to subsequent authorized views and must be auditable.
6. An open-ended declaration has no expected return time to disclose.
7. The owner’s sharing choice does not grant approval authority, delegate owner-only decisions, change request status, or cause pending requests to be approved, rejected, withdrawn, expired or cancelled.
8. Personal absence reasons and sensitive account-security details remain restricted under DEC-048/049 and are not disclosed by enabling expected-return sharing.

## 3. Authorization and privacy safeguards

- Enforce the sharing preference server-side; do not send the scheduled end time to clients when sharing is disabled.
- Check current manager role, permission and business/shop scope on every read.
- Recheck authorization and the current sharing preference when notification or request links are opened.
- Do not expose the time in cashier views, general notification previews, logs or exports outside the authorized manager view.
- Audit changes to the sharing preference and access to the disclosed time under the approved audit policy.
- If the declaration is ended, extended, replaced or expires, show only the current authorized value; stale cached values must not be treated as current.
- Sharing is disclosure only, not delegation or approval eligibility.

## 4. Examples

- Sharing enabled: an authorized manager sees “Owner expected back at 3:00 PM” in the protected operational view.
- Sharing disabled: the manager sees “Owner-only approval pending” without an expected return time.
- Cashier view: “Awaiting owner approval,” with no return-time detail.

## 5. Open design details

- Default sharing preference for new declarations.
- Whether sharing is enabled per declaration or as a persistent owner preference.
- Whether the owner may share with selected managers rather than all in-scope managers.
- Timezone and display format.
- Whether the return time appears in manager notification content or only in the protected view.
- Audit event fields, API response model and preference-change propagation/cache invalidation.

## 6. Planned acceptance tests

Tests must verify sharing enabled/disabled; no expected time in server responses when disabled; manager scope and role checks; cashiers never receive the time; open-ended declarations have no expected time; changes take effect without stale cache disclosure; notification previews respect the policy; preference changes and protected access are auditable; and sharing never changes approval authority or request state. Tests are planned, not executed.

## 7. Authorization boundary

DEC-050 approves owner-controlled sharing only. It does not authorize implementation, production database migrations, permission changes, external notification providers, live notification delivery, deployment or live data changes.


## DEC-051 — Default sharing state

DEC-051 sets the sharing preference to disabled by default for every new declaration. The owner must explicitly opt in per declaration. This is not a persistent business-wide default, and cashiers never see the expected return time. The server must treat an omitted client value as false and omit the time from manager responses unless current sharing is explicitly enabled. See document 44.


## DEC-052 — Audience choice

The owner may share a scheduled return time with all currently authorized managers in scope or selected eligible managers. Sharing remains disabled by default under DEC-051; cashiers never receive the time. Current eligibility and audience must be checked server-side on every read. See document 45.


## DEC-053 — Selected manager eligibility changes

When a selected manager loses eligibility, access stops immediately and the owner is notified to review the audience. The system does not automatically substitute another manager. Restored eligibility requires owner confirmation/reselection. See document 46.


## DEC-054 — No preselected backup

The initial release does not support backup-manager preselection. If a selected manager loses eligibility, access stops and the owner is notified to manually update the audience. See document 47.
