# DEC-060 — Individual, bulk and mark-all-as-read actions

**Status:** Approved by the owner on 12 December 2026.

## Decision

The notification centre supports all three read-state actions:
1. Mark one notification as read.
2. Mark a selected set of notifications as read in one bulk action.
3. Mark all notifications as read within the user's authorized notification scope.

## Required safeguards

- Every action is performed only for notifications the authenticated user is currently authorized to access.
- "Mark all as read" applies to the user's authorized notification scope, not to notifications belonging to inaccessible businesses, users or shops.
- When a business filter is active, the interface must clearly communicate whether the action applies to that business or the entire authorized scope. The action's scope must be explicit before execution.
- Bulk operations must not silently include notifications outside the user's selected or clearly disclosed scope.
- Read-state changes are attributable and auditable, including actor, affected scope, action and timestamp. The design must avoid unnecessarily large per-notification audit payloads while retaining sufficient evidence.
- Repeated submissions must be safe and idempotent; concurrent read-state changes must not corrupt notification records.
- Marking a notification as read is informational only. It must never approve, reject, withdraw, expire or execute a cancellation request or any other business operation.
- Read-state changes do not delete notifications or their underlying business records.
- Grouping must not hide unread notifications or misrepresent unread counts. Group-level actions must clearly identify the notifications affected.
- Authorization is rechecked by the server at action time, not inferred from a previously rendered list.
- Mandatory security and critical operational notifications remain subject to their delivery and visibility requirements; marking them read does not suppress required escalation or alter their underlying security/business state.

## Open design details

- Exact scope semantics for "mark all" with active filters and pagination.
- Confirmation UX for broad-scope actions and handling newly arriving notifications during the action.
- Whether read state is per user or shared within a business (personal per-user state is the intended direction, subject to final data-model review).
- Undo behavior, if any, and concurrency semantics.
- Audit event granularity, API contracts, idempotency and acceptance tests.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
