# Owner Unavailability Detection and Declaration

**Decision:** DEC-046  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Identifying and communicating owner unavailability for owner-only approval workflows  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define how Dukamanager may identify owner unavailability without treating absence, inactivity or technical access problems as permission to transfer owner-only authority.

## 2. Approved hybrid approach

1. **Owner declaration:** The owner may explicitly declare a period of unavailability. The declaration is informational and may include an expected return time where the owner chooses to provide one.
2. **Limited system detection:** The system may identify objective access conditions such as account lockout or a confirmed account-access failure. Detection must be based on reliable system events, not assumptions about a person's intentions or circumstances.
3. **No inference from inactivity alone:** Lack of login activity, a missed notification, an unread reminder or a delayed response is not sufficient to declare the owner unavailable.
4. **Status communication:** The system may display the declared/detected condition to appropriately authorized users and use approved notification channels to communicate pending owner-only requests.
5. **No authority change:** A declaration or detected access condition never grants approval rights to another user, changes an owner-only requirement, or authorizes automatic approval, rejection, withdrawal, expiry or cancellation.
6. **Pending preservation:** Owner-only requests remain pending with their original operation, evidence, dependencies and review history preserved, consistent with DEC-045.
7. **Revalidation:** Before the owner makes a decision, recheck current account status, authorization, business scope, request status, dependencies and evidence.

## 3. Status and privacy safeguards

- Keep owner-declared unavailability distinct from system-detected account-access problems; do not present them as interchangeable facts.
- Record the source, actor or system event, declaration/detection time and any stated end time where applicable.
- Restrict visibility to information needed for the user's authorized operational role.
- Do not expose sensitive account-security details in general notifications or dashboards.
- Do not infer health, travel, family circumstances, motives or other personal reasons for unavailability.
- Owner declarations may be updated or ended by the owner; changes are attributable and audited.
- A technical access problem must be handled through the applicable account-recovery/security process, not by appointing an approver.

## 4. Relationship to prior decisions

- DEC-043 permits fallback only among users already eligible for the specific approval.
- DEC-044 keeps requests pending when no eligible approver is available.
- DEC-045 prohibits implied delegation when owner-only approval is required and the owner is unavailable.
- DEC-046 defines a hybrid way to declare or identify unavailability; it does not change those authority rules.

## 5. Open details

- Exact declaration duration options and whether an end time is optional.
- Which owner roles, if any, may view or update a declaration in a multi-owner configuration.
- Exact account-access events that qualify for system detection and how false positives are corrected.
- Visibility and notification recipients for the availability indicator.
- Whether and how a declaration automatically expires at its stated end time.
- API/state representation, audit event schema, UI and acceptance-test fixtures.

## 6. Planned acceptance tests

Tests must verify that an owner can declare and end an unavailability period; a confirmed account lockout/access failure may be surfaced as a distinct system-detected condition; inactivity, missed notifications and delayed responses alone do not trigger an unavailable status; availability status never grants permissions or changes request state; owner-only requests remain pending; security details are not disclosed to unauthorized users; and all declarations, detections and changes are attributable and auditable. Tests are planned, not executed.

## 7. Authorization boundary

DEC-046 approves the hybrid detection/declaration direction only. It does not authorize implementation, production database migrations, permission changes, emergency delegation, account-recovery implementation, external notification providers, live notification delivery, deployment or live data changes.


## DEC-047 — Declaration duration and expiry

The owner-approved hybrid duration policy allows a scheduled end or an open-ended declaration. Scheduled declarations automatically end at the selected instant, with a pre-expiry warning once the lead time is finalized. Owners may update, extend or end declarations early. Expiry affects only the availability indicator and never changes approval authority or pending request state. See [Document 40](40-owner-unavailability-declaration-duration-and-expiry.md).
