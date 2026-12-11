# Cancellation Eligibility and Accepted-Operation Reversal

**Decision:** DEC-036  
**Status:** Approved  
**Approval date:** 11 December 2026  
**Scope:** Dukamanager offline operation lifecycle and business transaction integrity  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define when a submitted operation may be cancelled and when an already accepted business operation must instead be corrected through a separate business workflow.

## 2. Approved rules

### 2.1 Not-yet-accepted operations

An operation that has not been accepted by the server may be eligible for explicit cancellation, subject to operation-specific eligibility, authorization, dependency impact review and an auditable outcome. Cancellation does not erase the original operation or its evidence.

### 2.2 Unknown outcome

When the client cannot determine whether submission succeeded, the server must first look up the durable outcome using the original stable operation identity and idempotency scope. The client must not assume that a timeout or lost response means the operation was not accepted. Cancellation must not proceed on an unresolved outcome.

### 2.3 Accepted operations

An accepted operation must not be cancelled by deleting, rewriting or changing its original record. Corrective action must use the appropriate linked business workflow, such as a return, refund, reversal or inventory adjustment, according to the operation type and authorization rules. The original transaction remains traceable.

### 2.4 Dependencies

Cancellation of a not-yet-accepted operation does not automatically cancel dependent operations. Each dependent remains preserved and blocked until it is independently reviewed, revalidated, explicitly cancelled or otherwise resolved under its own rules.

### 2.5 Authorization and audit

Every cancellation requires an explicit authorized action and an attributable audit record. Elevated payment, financial and inventory-integrity cases require owner authorization unless a separate explicit delegation is approved. Existing cashier and manager boundaries remain in force.

## 3. Examples

- A queued stock-count submission that has never reached the server may be eligible for cancellation after permission and dependency checks.
- A sale submission times out. The system first checks the server using the original operation ID; it must not create a second sale or cancel based on the timeout alone.
- A sale is already accepted. It remains immutable; a return/refund workflow or other approved correction is used instead of cancellation.

## 4. Required tests

- Eligible unaccepted operation cancellation is authorized, idempotent and audited.
- An unknown outcome is resolved by server lookup before cancellation is considered.
- An accepted operation cannot be erased or cancelled through the offline queue lifecycle.
- Corrective workflows preserve links to the original accepted transaction.
- Cancellation does not cascade to dependent operations.
- Dependent operations remain preserved until individually resolved.
- Elevated payment, financial and inventory-integrity actions enforce owner approval unless explicitly delegated.
- Retries and interrupted requests do not duplicate cancellation or corrective business effects.

## 5. Open design details

- Operation-by-operation cancellation eligibility matrix.
- Exact cancellation states, events, API contracts and user-facing behavior.
- Which corrective workflow applies to each accepted operation type and the associated permission keys.
- Handling partially accepted dependency branches and dependent operations after cancellation.
- Evidence and reason requirements, retention and escalation thresholds.

These details require further technical design and must not be inferred during implementation.

## 6. Authorization boundary

This decision approves architecture and specification only. It does not authorize application implementation, production database migrations, production integrations, deployment or live data changes.


## DEC-037 — Operation-specific eligibility matrix

The owner approved the operation-category eligibility direction in [Document 30](30-operation-specific-cancellation-eligibility-matrix.md). Drafts, queued sales, stock-count submissions and purchase orders may be eligible before acceptance subject to their business preconditions. Goods receipts and inventory adjustments are restricted once accepted; payments and refunds require authoritative provider-state verification and elevated controls; original security/audit evidence is never erased. Cancellation never cascades to dependents. Exact subtype rules and API/state contracts remain open.


## DEC-038 — Request and approval workflow

The owner approved the cancellation request/approval workflow in [Document 31](31-cancellation-request-and-approval-workflow.md). A request is distinct from cancellation and must not itself alter operation state. The workflow checks authoritative status, eligibility and dependency impact, enforces existing permissions, obtains approval where required, revalidates immediately before execution and records the outcome. Accepted operations still require linked domain corrections; dependent operations are not automatically cancelled.
