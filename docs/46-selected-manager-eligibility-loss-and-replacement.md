# Selected Manager Eligibility Loss and Replacement

**Decision:** DEC-053  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Selected-manager expected-return-time sharing when a selected manager becomes unavailable or ineligible  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define how selected-manager sharing responds when a selected manager leaves the business, loses required authorization, becomes inactive, or otherwise ceases to be eligible.

## 2. Approved policy — Hybrid (stop access and notify owner)

1. If a selected manager becomes unavailable or loses required role, permission, account eligibility or business/shop scope, the system immediately stops disclosing the scheduled expected return time to that manager.
2. The system does not automatically substitute, add or disclose the time to another manager.
3. The owner is notified that the selected audience needs review and may choose another currently eligible manager or change the audience to all currently authorized managers.
4. Until the owner changes the audience, the remaining selected managers (if any) retain access only while they remain currently eligible. If no selected eligible managers remain, no manager receives the time.
5. If a selected manager later becomes eligible again, access does not resume automatically merely because the identity remains in the saved selection. The server must re-evaluate eligibility and the current audience; the owner must confirm or reselect the manager before access resumes.
6. The owner may remove or replace selected managers, or choose all authorized managers, through an attributable and audited change.
7. If the owner is unavailable, no manager gains authority to modify the owner's disclosure audience by virtue of being a manager or being selected previously. The current audience remains in effect, subject to immediate eligibility checks.
8. Cashiers never receive the expected return time.
9. This policy affects disclosure only. It does not transfer approval authority, change owner-only decisions, alter pending cancellation requests, or change notification escalation authority.
10. Personal absence reasons and sensitive account-security details remain restricted.

## 3. Notification and privacy safeguards

- Notify the owner through the approved in-app notification channel that a selected manager is no longer eligible and the audience requires review.
- The notification must not include sensitive account-security details or unnecessary personal information about the manager.
- Notification delivery failure does not restore access, change the audience or disclose the time to another person.
- Do not notify an ineligible manager with the expected return time.
- Recheck current owner authorization before allowing audience changes.
- Notification links must reauthorize access when opened.
- Audit the eligibility change as observed by the system, owner notification creation/delivery outcome, and any subsequent owner audience change.
- Duplicate notifications must be suppressed using stable event/notification identity.

## 4. Examples

- Manager A is selected and loses manager permission: A immediately loses access; the owner is notified; no other manager is automatically added.
- Manager A leaves the business: A loses access; the owner may select Manager B.
- All selected managers become ineligible: no manager sees the time until the owner changes the audience.
- Manager A regains eligibility later: access does not silently resume; owner confirmation/reselection is required.
- Owner is unavailable: no manager can change the audience or inherit owner authority.
- Cashier: never sees the expected return time.

## 5. Open details

- Exact definition and event sources for manager unavailability versus loss of eligibility.
- Notification wording and whether multiple eligibility changes are grouped.
- Whether an owner can preselect a backup manager (not approved by this decision).
- API/event contracts, audience state representation and audit event schema.
- Multi-location audience behavior and cache invalidation mechanics.

## 6. Planned acceptance tests

Tests must verify immediate access removal on loss of role, permission, account eligibility or scope; no automatic substitution; owner notification through in-app notifications; no sensitive details in notification content; remaining selected eligible managers retain access only within scope; no selected eligible managers means no manager disclosure; restored eligibility does not silently restore access without owner confirmation; owner-only audience changes remain owner-controlled; notification failure does not restore access; duplicates are suppressed; cashiers never receive the time; and no approval authority or pending request state changes. Tests are planned, not executed.

## 7. Authorization boundary

DEC-053 approves the hybrid access-removal and owner-notification policy only. It does not authorize automatic substitution, backup-manager preselection, permission delegation, implementation, production database migrations, external notification providers, live notification delivery, deployment or live data changes.


## DEC-054 — No backup preselection

DEC-054 confirms that the initial release will not support backup-manager preselection. When a selected manager becomes ineligible, access stops and the owner is notified; the owner must manually choose a replacement or change the audience. No automatic substitution occurs, and owner unavailability does not transfer audience control. See document 47.
