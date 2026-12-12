# DEC-061 — Personal notification read state with separate operational acknowledgement

**Status:** Approved by the owner on 12 December 2026.

## Decision

Use a hybrid model:
- Notification read/unread state is personal to each authorized user.
- For specifically designated operational notifications, the system may support a separate business-wide acknowledgement state.
- Reading a notification never automatically acknowledges it for the business.
- A business acknowledgement never marks the notification as read for other users.

## Personal read state

- Each user's read state is tracked independently for each notification they are authorized to access.
- One user's read, unread, bulk-read or mark-all-as-read action does not change another user's personal read state.
- Personal read state is scoped to the user and notification identity.
- Authorization is checked by the server whenever notifications or read states are accessed or changed.

## Business-wide operational acknowledgement

- This is a separate workflow state, not a shared read flag.
- It is available only for notification categories explicitly designated as requiring business acknowledgement by a separately approved policy.
- The acknowledgement records the business/shop scope, notification identity, acknowledging actor, timestamp and any required acknowledgement evidence.
- Only users with an explicitly authorized acknowledgement permission may acknowledge a business notification. This decision does not itself grant that permission.
- Acknowledgement does not approve, reject, withdraw, expire or execute the underlying business operation.
- Acknowledgement does not suppress required delivery, reminders, escalation or security controls unless a separate policy explicitly defines that effect and receives approval.
- Users must be able to distinguish personal read state from business acknowledgement state in the interface.
- Where an acknowledgement is required but no eligible actor is available, the notification remains unacknowledged and follows the separately approved escalation policy; no automatic acknowledgement is inferred.

## Audit, integrity and privacy safeguards

- Personal read-state changes and business acknowledgements are attributable and auditable.
- Repeated actions are idempotent; concurrent acknowledgements are handled safely.
- Business/shop scope and current authorization are revalidated by the server at action time.
- Neither state grants access to notification content or linked business records.
- Notification grouping and counts must distinguish personal unread counts from outstanding business acknowledgements.
- Preserve notification records and underlying business evidence; read or acknowledgement actions never delete them.
- Avoid exposing unnecessary customer, payment or personal data in acknowledgement records.

## Open design details

- Which notification categories require business acknowledgement.
- Eligible roles and permission keys, including owner/manager boundaries.
- Whether acknowledgement is required per business or per shop location.
- Whether an acknowledgement may be withdrawn or corrected, and the evidence required.
- Reminder/escalation behaviour for unacknowledged notifications.
- Retention, API/state contracts, UI, concurrency controls and acceptance tests.
- Whether acknowledgement completion is one-person acknowledgement or requires multiple designated roles; no multi-person requirement is approved yet.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, permission changes, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
