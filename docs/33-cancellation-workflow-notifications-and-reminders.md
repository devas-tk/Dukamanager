# Cancellation Workflow Notifications and Reminders

**Decision:** DEC-040  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Notifications associated with cancellation requests, approvals, withdrawal and expiry  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Ensure the people responsible for cancellation requests are informed of important workflow events without allowing notifications to alter business state or expose unnecessary sensitive information.

## 2. Approved notification events

The system should notify the relevant authorized users when:

1. A cancellation request is submitted — notify the requester that the request was received.
2. Approval is required — notify the designated authorized approver(s).
3. A request remains pending — send reminders according to an approved reminder policy.
4. A request is approved — notify the requester and relevant authorized participants.
5. A request is rejected — notify the requester with an appropriate reason or status explanation.
6. A request is withdrawn — notify the requester and relevant participants who were actively responsible for its review.
7. A request expires — notify the requester and relevant responsible participants.
8. A request is approaching expiry — notify authorized managers/approvers where their action is needed.

Recipients must be selected using current authorization and business/shop scope. Notifications must not reveal requests or transaction details to users who lack access.

## 3. Notification safety and behavior

- Notifications are informational only. Opening, acknowledging, retrying or dismissing a notification must never approve, reject, withdraw or execute a cancellation.
- Every notification must link to an authorization-checked view of the underlying request; access is re-evaluated when the recipient opens it.
- Notification previews must minimize sensitive transaction, customer and payment information.
- Do not include credentials, authentication tokens, full payment details or unnecessary personal data in notification content.
- Duplicate notifications should be suppressed through stable event/notification identity and idempotent delivery handling.
- Delivery failure must not alter the cancellation request or underlying operation. The notification remains eligible for safe retry and monitoring.
- Notification delivery status must remain separate from cancellation request and business-operation state.
- Preserve an auditable record of notification creation and relevant delivery outcomes, subject to retention and privacy controls.

## 4. Reminders and expiry

- Pending requests may receive reminders and approaching-expiry warnings.
- DEC-042 now approves pending reminders after 4 and 12 hours, owner escalation after 24 hours and a further owner reminder after 48 hours; default quiet hours are 9:00 PM–7:00 AM. Routine reminders due during quiet hours are deferred. Reminder intervals and quiet hours are owner-configurable. See [Document 35](35-notification-reminder-quiet-hours-and-escalation-policy.md).
- Reminders must stop when the request reaches a terminal outcome, is withdrawn or expires.
- A delayed or duplicated reminder must never trigger cancellation or approval.
- Expiry behavior remains governed by DEC-039. Notification delivery does not extend or change an expiry deadline.

## 5. Channels and preferences

DEC-040 left channel selection open. The owner subsequently approved the staged channel architecture in DEC-041 and [Document 34](34-notification-channel-architecture.md): in-app notifications are mandatory for Phase 1; email may be added in Phase 2 after validation and separate channel-specific design; SMS and/or push may be evaluated in Phase 3 only if actual usage justifies the added cost and complexity. This does not select or authorize any external provider or activate external delivery.

Recipient preferences, consent, provider selection, costs, retry policies and channel-specific privacy controls require further design before any external channel is enabled.

## 6. Required acceptance tests

1. Each approved lifecycle event creates the appropriate notification for authorized recipients.
2. Unauthorized users cannot discover requests through notifications or linked views.
3. Notification content and previews minimize sensitive customer/payment information.
4. A notification action cannot approve, reject, withdraw or execute cancellation.
5. Duplicate event delivery does not create duplicate logical notifications.
6. Failed delivery can be retried without changing request or operation state.
7. Reminder schedules stop after terminal request outcomes.
8. Reminders and approaching-expiry alerts do not alter expiry deadlines or business state.
9. Access is rechecked when a notification link is opened.
10. Notification audit evidence is attributable and respects retention/privacy controls.

Tests are planned, not executed.

## 7. Open details

Further design is required for:
- initial channel and channel rollout sequence;
- recipient selection and assignment when multiple approvers exist;
- detailed reminder scheduling semantics, timezone handling, configuration bounds and recipient mapping;
- user preferences, consent and channel opt-outs;
- delivery providers, costs, retry/backoff and monitoring;
- notification retention and privacy controls;
- exact event contracts, API and UI behavior.

No external notification provider or delivery channel is authorized by implication.

## 8. Authorization boundary

DEC-040 approves the cancellation-workflow notification events and safeguards. DEC-041 separately approves the staged channel direction only. Neither decision authorizes application implementation, production database migrations, external provider selection or integration, live email/SMS/push delivery, deployment or live data changes.


## 9. DEC-042 update

The owner approved the initial reminder and escalation policy in DEC-042. Routine reminders are scheduled after 4 and 12 hours; unresolved requests are escalated to the owner after 24 hours, with a further reminder after 48 hours. Default quiet hours are 9:00 PM–7:00 AM, during which routine reminders are deferred. The owner may configure intervals and quiet hours. Reminders stop at terminal outcomes and do not extend expiry or change request/business state. See [Document 35](35-notification-reminder-quiet-hours-and-escalation-policy.md). Exact timezone, configuration bounds and scheduling/API details remain open.


## DEC-043 — Approver assignment and fallback

The owner approved a hybrid primary-approver/fallback policy. Select the primary from users who currently hold the required permission in the relevant business/shop scope and notify that person immediately. If no action occurs within a configurable fallback interval, notify other currently eligible approvers. The owner may reassign the primary approver; owner-only cases remain assigned to the owner. Recheck authorization before a decision, prohibit cashier self-approval, and enforce a single committed decision. Fallback notifications do not grant authority. See [Document 36](36-approver-assignment-and-fallback-policy.md). The fallback interval, tie-break and reassignment details remain open.


## DEC-044 — No eligible approver available

When no eligible manager exists for a manager-approvable cancellation request, notify the owner that approval coverage is unavailable and keep the request pending. Owner-only requests remain routed to the owner; no substitute approver is inferred. Recheck current eligibility as permissions, scope or assignments change. Notifications and reminders remain informational and cannot approve, reject or cancel. See [Document 37](37-no-eligible-approver-pending-and-escalation-policy.md).


## DEC-045 — Owner unavailable

Where owner approval is required but the owner is unavailable, notifications and reminders may inform the owner and authorized participants, but cannot transfer approval authority or change the request outcome. The request remains pending. See [Document 38](38-owner-unavailability-and-owner-only-approval.md).
