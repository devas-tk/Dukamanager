# Backup Manager Preselection for Expected-Return-Time Sharing

**Decision:** DEC-054  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Whether owners may preselect backup managers for expected-return-time sharing  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Set the initial-release policy for backup manager nomination when a manager selected to view an owner's expected return time becomes unavailable or ineligible.

## 2. Approved policy — No backup preselection for initial release

1. The initial release will not support preselecting one or more backup managers for expected-return-time sharing.
2. If a selected manager loses eligibility, their access stops immediately under DEC-053.
3. The system notifies the owner through the approved in-app notification channel that the audience needs review.
4. The owner must manually choose another currently eligible manager or change the audience to all currently authorized managers.
5. No manager is automatically substituted, promoted, added or granted disclosure because another manager became unavailable.
6. If the owner is unavailable, the audience remains unchanged except for immediate revocation of access from ineligible users. No manager may modify the owner's audience.
7. Cashiers never receive the expected return time.
8. This policy affects disclosure only. It does not transfer approval authority, change owner-only decisions, or alter pending request states.
9. A future backup-manager feature may be reconsidered after operational evidence and a separate design decision. DEC-054 does not authorize such a feature.

## 3. Rationale

- Keeps disclosure decisions explicit and owner-controlled.
- Avoids accidental disclosure to a backup who may no longer need the information.
- Reduces initial-release complexity around backup ordering, eligibility changes, stale nominations and simultaneous changes.
- Aligns with DEC-053's immediate revocation and owner-notification safeguards.

## 4. Examples

- Manager A is selected and loses eligibility: A loses access; the owner is notified; no backup is automatically selected.
- Owner is available: owner selects Manager B or switches to all authorized managers.
- Owner is unavailable: no manager changes the audience; owner-only control remains intact.
- Cashier: never sees the expected return time.

## 5. Open details

- Whether a backup-manager feature should be reconsidered after launch.
- Any future selection limit, ranking, eligibility revalidation and notification design.
- Operational evidence required before revisiting this decision.

## 6. Planned acceptance tests

Tests must verify that no backup-manager nomination field or automatic substitution is available in the initial-release design; loss of selected-manager eligibility revokes access; owner receives the audience-review notification; only the owner can update the audience; owner unavailability does not transfer audience control; and cashiers never receive the expected return time. Tests are planned, not executed.

## 7. Authorization boundary

DEC-054 approves no backup-manager preselection for the initial release. It does not authorize implementation, production database migrations, permission changes, external notification providers, live notification delivery, deployment or live data changes.
