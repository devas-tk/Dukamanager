# Owner-Unavailability Declaration Duration and Expiry

**Decision:** DEC-047  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Duration, reminders and expiry of owner-declared unavailability  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define how an owner controls the duration of a manual unavailability declaration while preventing stale status from being mistaken for a change in approval authority.

## 2. Approved hybrid duration policy

1. When declaring unavailability, the owner may provide a scheduled end date and time.
2. The owner may instead choose an open-ended declaration with no scheduled end.
3. A declaration with a scheduled end automatically becomes inactive at that end time.
4. The system should provide a warning before a scheduled end, subject to a separately finalized warning lead time and the approved notification-channel policy.
5. The owner may update, extend or end their declaration early. Each change is attributable and audited.
6. An open-ended declaration remains active until the owner ends it or a separately authorized account/governance process changes its status. The system must not invent an expiry time.
7. Expiry or manual ending changes only the availability indicator. It does not approve, reject, withdraw, expire or cancel pending business operations, and it never transfers approval authority.
8. System-detected account-access conditions remain distinct from owner declarations and are resolved through the applicable account/security process.

## 3. Time and concurrency safeguards

- Store scheduled instants in a timezone-safe form; display them using the business/owner's configured timezone.
- Validate that a scheduled end is in the future when the declaration is created or updated.
- Expiry processing must be idempotent and auditable.
- If an owner edits or ends a declaration concurrently with automatic expiry, serialize the outcome so one valid final status is recorded; stale expiry work must not overwrite a newer owner action.
- A warning must be suppressed if the declaration has already ended or been replaced.
- A missed warning or delivery failure must not extend the declaration or alter any approval workflow.

## 4. Open details

- Available duration presets, if any, and maximum permitted scheduled duration.
- Warning lead time and whether multiple warnings are useful.
- Exact timezone source and handling of timezone changes.
- Whether an owner may set a declaration to begin in the future.
- Multi-owner visibility and who may view or amend another owner's declaration.
- API/state representation, audit event schema, notification content and acceptance-test fixtures.

## 5. Planned acceptance tests

Tests must verify scheduled and open-ended declarations; automatic expiry at the configured instant; early owner ending and extension; warning delivery before expiry without duplicates; suppression after early ending or replacement; timezone-safe display and storage; concurrent owner edits versus expiry; and proof that ending/expiry never changes pending requests or grants approval authority. Tests are planned, not executed.

## 6. Authorization boundary

DEC-047 approves the declaration-duration direction only. It does not authorize implementation, production database migrations, permission changes, emergency delegation, external notification provider selection or integration, live notification delivery, deployment or live data changes.


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.
