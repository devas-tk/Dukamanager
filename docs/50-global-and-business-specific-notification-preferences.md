# DEC-057 — Global notification default with business-specific overrides

**Status:** Approved by the owner on 12 December 2026.

## Decision

Use a hybrid preference model:
- A global notification-centre default applies across the user's account.
- The user may optionally configure a business-specific override.
- Where an override exists and the user remains authorized for that business, it takes precedence in that business context.
- Otherwise, the global default applies.

The supported default views remain those established by DEC-056: all businesses the user is currently authorized to access, or one preferred business.

## Required safeguards

- Preferences are presentation settings only and never grant or expand business/shop access.
- The server independently enforces current identity, role, permission and business/shop scope for every notification, count, preview and linked record.
- A business-specific preference must not expose data if access to that business is lost. Inaccessible business preferences and associated data must not be disclosed.
- If a preferred business is no longer accessible, use a safe authorized fallback; do not silently expose another business's data.
- Users may change or clear a business-specific override; clearing it returns that context to the global default.
- Preference changes are attributable and auditable, and do not alter notification read state or underlying business records.
- Existing role-based visibility and notification privacy rules remain unchanged.

## Open design details

- Initial global default for users who have not configured a preference.
- Whether managers may configure their own preferences independently of owners.
- Whether business-specific overrides are available to every role or limited by role.
- Behaviour when the global default changes while overrides exist.
- Preference storage, API/view-model contracts, UI, audit details and acceptance tests.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
