# DEC-058 — Personal notification preferences and owner-controlled business defaults

**Status:** Approved by the owner on 12 December 2026.

## Decision

Adopt the hybrid governance model:
- Each user controls their own personal notification-centre display preferences.
- The owner controls business-wide defaults and business-level notification policy settings.
- Business-wide settings may establish defaults and permissible constraints, but do not allow the owner to impersonate another user or alter that user's personal preference record.
- Personal preferences cannot weaken mandatory business, security, privacy, authorization or notification-delivery requirements.

## Required safeguards

- Personal preferences are scoped to the authenticated user. A user cannot read or change another user's personal preferences.
- Owner-controlled settings are scoped to the relevant business and require current owner authorization.
- Managers and cashiers may configure their own permitted personal display preferences, but cannot change business-wide defaults or another user's preferences.
- The server enforces authorization and scope on every preference read and write.
- Neither personal nor business-wide preferences grant access to notifications, counts, previews or linked business records.
- Mandatory security and operational notifications cannot be suppressed where policy requires delivery to an authorized recipient.
- Preference changes are attributable and auditable, with actor, scope, changed setting and timestamp.
- Existing global defaults and business-specific overrides under DEC-057 remain the preference hierarchy; this decision defines who may configure the relevant layers.
- Personal display preferences must not alter notification read state or underlying business operations unless a separate explicit user action is defined.

## Open design details

- Exact personal settings that users may control (for example, default view, filters and display density).
- Exact owner-controlled business defaults and non-overridable policy settings.
- Whether owners may configure defaults for newly added users and how existing users are affected.
- First-use defaults and migration of existing preferences.
- API/DTO permission contracts, audit event details, UI and acceptance tests.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
