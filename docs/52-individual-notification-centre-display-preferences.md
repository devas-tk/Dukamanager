# DEC-059 — Individual notification-centre display preferences

**Status:** Approved by the owner on 12 December 2026.

## Decision

Users may configure the following personal notification-centre display preferences:

1. Default notification-centre view, consistent with DEC-056 and DEC-057.
2. Preferred business filter, subject to current authorization.
3. Read/unread display and sorting.
4. Notification grouping and display density.

These are personal presentation preferences only.

## Mandatory safeguards

- Preferences never grant or expand access to businesses, shops, notifications, counts, previews or linked records.
- Business/shop authorization is enforced server-side for every result and linked view.
- A preferred business that is no longer accessible must not be shown as an accessible filter or disclose its notification metadata.
- Read/unread presentation and sorting must not silently mutate the underlying notification's read state. Any explicit mark-read action is separate, attributable and authorized.
- Grouping and display density cannot omit mandatory notification content, security context or required action information.
- Users cannot suppress mandatory security or critical operational notifications through these display settings.
- Personal preferences remain user-scoped. Users cannot change another user's preferences or business-wide defaults.
- Preference changes are validated, attributable and auditable as defined by DEC-058.
- Business-wide defaults and policy constraints remain owner-controlled; exact precedence and non-overridable constraints remain subject to the approved governance model.

## Open design details

- Exact sort options and deterministic tie-breaking.
- Whether preferred business filter is a global user preference or a per-business contextual preference.
- Grouping categories and behaviour for multi-shop events.
- Supported display-density values and accessibility requirements.
- First-use defaults, API/DTO contracts, persistence, audit events and acceptance tests.
- Exact separation between display of read/unread state and explicit mark-read/mark-unread actions.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
