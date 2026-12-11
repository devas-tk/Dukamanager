# Notification Channel Architecture

**Decision:** DEC-041  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Staged delivery-channel architecture for Dukamanager notifications  
**Implementation status:** Design only; implementation and external-provider integration are not authorized.

## 1. Purpose

Define a manageable initial notification channel while preserving a controlled path to additional channels as actual operational needs become clear.

## 2. Approved staged architecture

### Phase 1 — In-app notifications

In-app notifications are the mandatory initial channel. The initial design includes:

- A notification centre within Dukamanager.
- Unread/read status and links to the relevant authorization-checked application view.
- Support for the notification events approved in DEC-040.
- Durable notification records, stable event/notification identities, duplicate suppression and safe retry.
- Role- and business/shop-scoped visibility.
- Notification delivery status kept separate from cancellation requests and business-operation state.

In-app notification creation and delivery must not bypass the safeguards in DEC-040. Opening, acknowledging or dismissing a notification is informational and cannot approve, reject, withdraw or execute a cancellation.

### Phase 2 — Email

Email may be added after the initial application and in-app notification workflow have been validated. Before enabling it, complete a separate channel design covering provider selection, sender/domain configuration, recipient verification, consent and preferences, content minimization, access-safe links, delivery status, retry, bounce/complaint handling, cost and operational monitoring.

Email is not enabled or provider-authorized by this decision.

### Phase 3 — SMS or push

SMS and/or push notifications may be evaluated only when observed usage and operational need justify their additional cost and complexity. Selection requires a separate review of user need, delivery reliability, consent/preferences, privacy, provider capabilities, device/platform support, operating cost and fallback behavior.

This decision does not select or authorize an SMS, push or other external provider.

## 3. Cross-channel invariants

- The underlying application remains the authoritative place to review and act on a request.
- External notification content must not expose credentials, tokens, full payment details or unnecessary customer/personal data.
- Links must open an authorization-checked application view; permissions are re-evaluated at access time.
- Channel delivery, retries, acknowledgements and failures never alter business or cancellation state.
- Use stable notification identities and idempotent processing to suppress duplicate logical notifications.
- A channel failure must not delete the notification or change the underlying request. Retry and escalation policies remain subject to detailed design.
- Channel-specific preferences, consent, retention and privacy controls must be designed before enabling an external channel.
- No channel may be treated as proof that a user has approved or completed a business action.

## 4. Deferred details

Still open are in-app refresh/realtime behavior, exact notification API and event contracts, unread/read semantics, retention, recipient mapping, detailed reminder scheduling semantics and timezone handling, configuration bounds, preferences, email provider and delivery policies, and the evidence required before considering SMS or push. Reminder intervals, default quiet hours and escalation direction are approved separately in DEC-042 and Document 35.

## 5. Acceptance coverage

Planned tests must verify in-app notification creation and visibility, role/business isolation, link authorization rechecks, duplicate suppression, safe retry, separation of notification and business state, and the absence of unintended state changes. Future email/SMS/push channels require channel-specific privacy, consent, delivery, failure and cost validation before activation. Tests are planned, not executed.

## 6. Authorization boundary

DEC-041 approves the staged channel architecture only. It does not authorize application implementation, production database migrations, external provider selection or integration, sending real email/SMS/push notifications, deployment or live data changes.
