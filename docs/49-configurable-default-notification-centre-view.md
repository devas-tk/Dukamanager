# DEC-056 — Configurable default notification-centre view

**Status:** Approved by the owner on 12 December 2026.

## Decision

The unified notification centre supports an owner-configurable default view. The owner may choose either:
- All businesses they are currently authorized to access; or
- One preferred business they are currently authorized to access.

The configured choice determines the initial view when the notification centre is opened. The user may still switch filters during use.

## Required safeguards

- The selected default is a display preference only; it does not grant or expand access.
- The server must independently enforce current identity, role, permission and business/shop scope for every notification, count, preview and linked record.
- If the preferred business is no longer accessible, the system must not reveal its notifications or metadata. It should fall back to a safe authorized view and prompt the user to update the preference without exposing inaccessible business details.
- A user's last-used filter must not silently override the explicitly configured default unless a future decision defines that behaviour.
- Preference changes must be attributable and scoped to the user; they must not change business records or notification state.
- The unified centre continues to label each notification with its business and provide business-specific filtering.
- Cashier, manager and owner visibility remains governed by existing role and business/shop authorization rules.

## Open design details

- Initial system default for users who have not configured a preference.
- Whether the preference is per user globally or separately configurable for each business context.
- Whether a selected preferred business must be re-confirmed after access is restored.
- Preference storage, API/view-model contract, UI behaviour and acceptance tests.
- Interaction with unread counts, pagination, search and multi-shop grouping.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
