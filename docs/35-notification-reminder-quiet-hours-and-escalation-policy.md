# Notification Reminder, Quiet-Hours and Escalation Policy

**Decision:** DEC-042  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Routine reminders and escalation for pending cancellation-request approvals  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Set a predictable reminder policy for cancellation requests awaiting review while avoiding excessive notifications and unnecessary night-time interruptions.

## 2. Approved initial schedule

The initial schedule is measured from the cancellation request submission time:

| Elapsed time | Notification action |
|---|---|
| Immediately | Notify the designated authorized approver when approval is required |
| 4 hours | Send the first pending reminder if the request remains unresolved |
| 12 hours | Send the second pending reminder if the request remains unresolved |
| 24 hours | Escalate the unresolved request to the owner |
| 48 hours | Send a further reminder to the owner if the request remains unresolved |

The schedule is an initial policy, not a promise that delivery occurs at the exact instant. Quiet hours may defer routine reminders. The underlying request expiry deadline remains governed separately by DEC-039 and is never extended by reminder scheduling.

## 3. Quiet hours

- Default quiet hours are 9:00 PM to 7:00 AM in the business's configured local time zone.
- Routine cancellation reminders and routine owner escalations that become due during quiet hours are deferred until quiet hours end.
- The owner may configure quiet hours for the business.
- A deferred reminder does not reset its elapsed-time age, change the request expiry deadline or create multiple reminders for the same scheduled event.
- Critical security alerts are outside this routine cancellation-reminder policy and must follow a separately designed security-alert policy.

## 4. Escalation and authority

- The designated authorized approver receives the initial approval-required notification and pending reminders.
- If the request remains unresolved at 24 hours, notify the owner.
- If it remains unresolved at 48 hours, send a further owner reminder.
- Escalation informs responsible people; it does not grant new permissions.
- A reminder, escalation, notification open/read action or acknowledgement never approves, rejects, withdraws or executes cancellation.
- Existing DEC-024, DEC-038 and DEC-039 authority, approval, withdrawal and expiry safeguards remain unchanged.

## 5. Suppression, terminal outcomes and audit

- Stop all future reminders when the request is approved, rejected, withdrawn or expired.
- Recheck authoritative request state immediately before creating/sending each reminder.
- Use stable reminder identities and idempotent processing to prevent duplicate logical reminders, including after retries or scheduler restarts.
- Record reminder creation, deferral, delivery outcome and escalation in attributable audit/notification history.
- Delivery failure does not alter the request or underlying operation; it is handled through safe retry and monitoring.
- Recipients must remain authorized for the relevant business/shop scope. Notification content must be privacy-minimized.
- Reminder scheduling and delivery state remain separate from cancellation-request and business-operation state.

## 6. Configuration and details still open

The owner-approved defaults may be configured, but detailed configuration controls remain to be designed:
- exact owner configuration permissions and permitted bounds;
- timezone source and daylight-saving behavior where applicable;
- whether the 4/12/24/48-hour intervals use elapsed or business hours (the initial proposal is elapsed hours);
- behavior when a reminder is deferred across a terminal state or repeated quiet-hour window;
- recipient mapping for multiple approvers and changes in authorization;
- scheduler reliability, retry/backoff, API/event contracts, UI presentation and operational monitoring.

No reminder may be sent to a user whose access has been revoked or whose business/shop authorization no longer applies.

## 7. Acceptance tests

Planned tests must verify:
1. Approval-required notification is created for the designated authorized approver.
2. Pending reminders are scheduled at the approved 4-hour and 12-hour intervals when the request remains unresolved.
3. Owner escalation occurs at 24 hours and the further owner reminder at 48 hours.
4. Routine reminders due during 9:00 PM–7:00 AM are deferred and become eligible after quiet hours.
5. Business-local timezone configuration is respected.
6. A terminal request state suppresses all future reminders, including deferred reminders.
7. Reminder retries and scheduler restarts do not create duplicate logical reminders.
8. A reminder or escalation never changes request, operation, payment or inventory state.
9. Expiry deadlines are unchanged by reminder deferral or delivery.
10. Authorization is rechecked for recipients and linked views.
11. Delivery failures remain separate from request state and are safely retryable.
12. Reminder and escalation history is attributable and auditable.

Tests are planned, not executed.

## 8. Authorization boundary

DEC-042 approves the reminder schedule and quiet-hours/escalation direction only. It does not authorize application implementation, production database migrations, external notification provider selection or integration, live external delivery, deployment or live data changes.


## DEC-043 — Multiple-approver assignment and fallback

The owner approved a hybrid policy: one currently eligible primary approver receives the immediate notification; other currently eligible approvers receive a fallback notification if the primary has not acted within a separately configurable interval. The owner may reassign the primary. Owner-only cases remain routed to the owner, and fallback does not grant permission. The fallback interval must be finalized so it does not duplicate or conflict with the 4-hour/12-hour reminders and 24-hour/48-hour owner escalations above. Current authorization is rechecked before any decision, and only one final decision may commit. See [Document 36](36-approver-assignment-and-fallback-policy.md).


## DEC-044 — No eligible approver

If no eligible manager is available, the request remains pending and the owner is notified. Owner-only cases remain routed to the owner. Applicable DEC-042 reminders and escalations continue subject to quiet hours and terminal-state suppression; no reminder or escalation changes request state or creates approval authority. See [Document 37](37-no-eligible-approver-pending-and-escalation-policy.md).


## DEC-045 — Owner-only requests

Reminder and escalation schedules remain informational. Owner unavailability does not authorize manager fallback, auto-approval or auto-cancellation. The owner-only request remains pending until an authorized decision or a separately approved mechanism exists. See [Document 38](38-owner-unavailability-and-owner-only-approval.md).


## DEC-046 — Owner-unavailability status

Notifications and reminders may communicate an owner-declared unavailability period or a limited system-detected account-access condition to authorized recipients where appropriate. Do not infer unavailability from inactivity, missed notifications or delayed responses. Keep security details private. Availability status and notifications remain informational and do not transfer approval authority or alter owner-only request state. See [Document 39](39-owner-unavailability-detection-and-declaration.md).


## DEC-047 — Owner-declaration expiry warning

A warning before a scheduled owner-unavailability declaration end is approved in principle. The lead time remains open. The warning is informational; it does not extend the declaration, change a pending request or transfer approval authority. Suppress it if the declaration has already ended or been replaced. See [Document 40](40-owner-unavailability-declaration-duration-and-expiry.md).


## DEC-048 — Role-based visibility of owner-unavailability status

**Status: Approved — owner explicitly approved on 12 December 2026.** Adopt role-based, least-privilege visibility:

- Owners may view the full owner-unavailability declaration and its relevant history within their authorized business scope.
- Managers may view only the operational information necessary to understand and handle pending owner-only approvals. They must not receive private absence reasons or sensitive account-security details merely because they are managers.
- Cashiers may see only the operational fact that an owner-only approval is pending; they must not see personal availability details, declaration reasons or sensitive account-security information.
- Sensitive account-security details remain restricted to specifically authorized roles and workflows.
- Visibility grants no approval, delegation, reassignment or cancellation authority. Existing owner-only approval requirements remain unchanged.
- All views and access to sensitive declaration/security details must follow authorization checks, business/shop scope and privacy-minimization requirements. Links must re-check access when opened.

**Still open:** exact permission keys and field-level view model, multi-owner scope, access to declaration history, audit events for sensitive views, owner/manager UI wording, and acceptance-test/API contracts. See document 41. Design approval only; implementation and production changes remain unauthorized.


## DEC-049 — Notification content and role visibility

Notification content and previews must respect the role-specific visibility matrix in document 42. Managers receive only operationally necessary approval status; cashiers receive only the fact that an owner-only approval is pending. Do not expose declaration dates/reasons or account-security details in ordinary notification previews. Links must reauthorize at open time. Notifications remain informational and do not grant authority.
