# DEC-055 — Unified notification centre with business filtering

**Status:** Approved by the owner on 12 December 2026.

## Decision

Adopt a unified notification centre for an owner who manages multiple businesses, with clear business identification and business-specific filtering.

## Required behaviour

- Present notifications in one unified centre rather than requiring users to switch between separate notification inboxes.
- Clearly identify the business and, where relevant, shop location associated with each notification.
- Provide filters for an individual business and an all-businesses view.
- Preserve the notification's originating business and shop scope as immutable context.
- Enforce authorization independently for every business and shop. A notification being visible in the unified list does not grant access to its linked record.
- Recheck current identity, role, permission and business/shop scope when a notification or linked view is opened.
- Do not expose another business's notification content, counts, previews or linked records to a user who lacks access to that business.
- Keep notification actions informational; opening, reading, acknowledging or filtering notifications must not approve, reject, cancel or otherwise execute a business operation.
- Preserve stable notification identity, duplicate suppression, safe retry and auditable delivery outcomes.
- Keep the Phase 1 channel in-app. This decision does not select or authorize email, SMS, push or an external provider.

## Rationale

A unified centre gives multi-business owners one place to monitor work, while business labels and filters reduce ambiguity. Per-business authorization and server-side filtering prevent convenience features from weakening tenant isolation.

## Open design details

- Whether unread counts are shown globally and per business.
- Default filter and persistence of a user's filter choice.
- How notifications are grouped when they concern more than one shop in the same business.
- Search, pagination, retention and bulk-read behaviour.
- Cross-business notification preference and API/view-model contracts.
- Acceptance tests for isolation, counts, previews, filters and linked-view authorization.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
