# Default Expected-Return-Time Sharing Preference

**Decision:** DEC-051  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Default manager disclosure preference for owner-unavailability declarations  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Establish a privacy-preserving default for disclosure of an owner's scheduled expected return time.

## 2. Approved policy

1. Expected-return-time sharing is **disabled by default** for every new owner-unavailability declaration.
2. The owner may explicitly enable sharing for an individual declaration.
3. When sharing is enabled, currently authorized managers within the relevant business/shop scope may see the scheduled end time for operational planning.
4. When sharing is disabled, managers receive only the minimum operational status needed for pending owner-only approvals.
5. Cashiers never see the expected return time, regardless of the sharing setting.
6. An open-ended declaration has no scheduled return time to disclose.
7. The setting is per declaration. DEC-051 does not establish a persistent business-wide or user-wide default preference.
8. The owner may change the setting during an active declaration; changes must be attributable and audited and apply to subsequent authorized views.
9. Sharing or changing the setting never grants approval authority, delegates an owner-only decision, or changes the state of any pending request.
10. Personal absence reasons and sensitive account-security details remain restricted under DEC-048/049 and are not disclosed by enabling expected-return-time sharing.

## 3. Enforcement safeguards

- The server must default the sharing field to false when a declaration is created, including when the client omits the field.
- The server must omit the scheduled end time from manager responses while sharing is disabled; hiding it only in the frontend is insufficient.
- Enforce current role, permission and business/shop scope on every read.
- Recheck the current setting when notification/request links are opened and prevent stale cache disclosure after a setting change.
- Do not include the time in cashier views or general notification previews.
- Audit setting changes and protected access under the approved audit policy.

## 4. Examples

- New declaration: sharing is off; manager sees only operational approval status.
- Owner explicitly enables sharing: authorized manager sees the scheduled return time.
- Owner disables sharing later: subsequent manager views omit the time.
- Cashier: sees only that owner approval is pending, irrespective of the setting.

## 5. Open details

- Exact API field and persistence representation.
- Whether the owner may select particular managers rather than all authorized managers in scope.
- Timezone/display rules and cache invalidation mechanics.
- Audit event schema and UI wording.
- Whether any future persistent preference should be considered; it is not approved by this decision.

## 6. Planned acceptance tests

Tests must verify new declarations default to sharing=false; omitted client fields cannot enable sharing; explicit owner opt-in enables disclosure only to authorized managers in scope; opt-out removes the time from subsequent server responses; cashiers never receive the time; open-ended declarations disclose no time; stale caches/notification previews do not leak the time; changes are audited; and no setting changes approval authority or pending request state. Tests are planned, not executed.

## 7. Authorization boundary

DEC-051 approves the per-declaration disabled-by-default policy only. It does not authorize implementation, production database migrations, permission changes, external notification providers, live notification delivery, deployment or live data changes.


## DEC-052 — Audience after opt-in

DEC-052 does not change the disabled-by-default rule. After explicitly enabling sharing for a declaration, the owner may choose all currently authorized managers in scope or selected eligible managers. Cashiers never receive the time. See document 45.
