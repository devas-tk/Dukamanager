# Dependency Failure, Cancellation and Recovery Specification

**Decision:** DEC-035  
**Status:** Approved  
**Approval date:** 11 December 2026  
**Scope:** Dukamanager offline synchronization and dependency processing  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define safe behavior when an offline operation's prerequisite fails, is rejected, requires correction or is explicitly cancelled. The design preserves transaction evidence and prevents dependent operations from proceeding on assumptions that are no longer valid.

## 2. Approved rules

### 2.1 Preserve dependents after prerequisite failure

A failed or rejected prerequisite does not automatically delete, discard or cancel dependent operations. Dependents remain blocked. Their original queue records, submitted dependency declarations and supporting evidence remain available for investigation and recovery.

### 2.2 Correct through a new linked operation

A correction is submitted as a new operation with its own stable operation identity and idempotency scope. It references the original operation and records the correction relationship. The original rejected operation and payload are not rewritten or replaced.

### 2.3 Revalidate each dependent

Acceptance of a corrected prerequisite does not automatically release its dependents. Each dependent is independently revalidated against:
- the authoritative outcome of the corrected prerequisite;
- the dependent's own business rules and required domain records;
- current server-side inventory, payment, authorization and other relevant state; and
- its remaining dependency requirements.

A dependent remains blocked if any prerequisite or domain condition is unresolved or invalid.

### 2.4 Explicit cancellation only

Cancellation must be an explicit, permission-checked, attributable and auditable action. It must preserve the original operation, dependency declaration and evidence. Cancellation is not equivalent to deleting a queue record. The system records who initiated and authorized the action, when it occurred, the affected operation(s), the reason and the outcome.

### 2.5 Dependency declarations are not silently mutable

Once an operation has been submitted, its original dependency declarations are preserved. Any authorized correction to a dependency relationship is represented as a separate recorded action and validated against business scope, authorization, permitted dependency types, graph acyclicity and approved graph limits.

### 2.6 Preserve existing authority boundaries

- Cashiers may view their own operation status and provide explanations or supporting information; they cannot approve conflict resolution.
- Managers may investigate and act only within explicitly granted permissions and established business rules.
- Elevated payment, financial, inventory-integrity, security and privacy exceptions require owner authorization unless a separate explicit delegation is approved.
- No role may bypass payment-provider verification, idempotency, transaction integrity or audit requirements.

## 3. Example

A sale operation is rejected because the server cannot accept the submitted stock allocation. A payment operation and receipt operation depend on that sale.

1. The sale remains recorded as rejected with its original evidence.
2. The payment and receipt operations remain blocked; neither is deleted or automatically cancelled.
3. A corrected sale is submitted as a new linked operation.
4. After the corrected sale is accepted, the server independently revalidates the payment and receipt operations.
5. Only dependents whose prerequisites and domain conditions are satisfied may proceed. Any dependent that remains invalid stays blocked for investigation or explicit cancellation.

## 4. Audit and integrity requirements

Record the original and linked operation identities, dependency context, actor, timestamp, reason, authorization decision, evidence references and final outcome. Preserve payload digests and original evidence under the approved evidence-integrity controls. Minimize or mask customer and payment data in diagnostics and audit views.

Resolution requests must be idempotent. Repeating a completed cancellation or correction request with the same identity and unchanged content must return the durable prior outcome rather than duplicate effects.

## 5. Required tests

- Prerequisite failure leaves all dependents blocked and preserved.
- No automatic cascade deletion or cancellation occurs.
- Correction creates a new linked operation and leaves the original unchanged.
- Every dependent is revalidated independently after prerequisite correction.
- Explicit cancellation enforces authorization and audit requirements and preserves original evidence.
- Unauthorized dependency-declaration mutation is rejected.
- Retry and interruption do not duplicate correction, cancellation or business effects.
- Existing cashier, manager and owner authority boundaries are enforced.

## 6. Open design details

The following are not decided by DEC-035:
- Which operation types are eligible for cancellation and under what business conditions.
- Exact cancellation state/event representation and API request/response contract.
- Domain-specific revalidation rules and handling of partially accepted dependency branches.
- Exact permission keys, separation-of-duties requirements and evidence fields.
- Local queue and server persistence representation for cancellation and correction.
- Recovery scheduling and user-facing status/message behavior.

These details require further technical design. They must not be guessed during implementation.

## 7. Authorization boundary

This decision approves the architecture and specification only. It does not authorize application implementation, production database migrations, production integrations, deployment or live data changes.

## DEC-036 — Cancellation eligibility and accepted operations

- Cancellation of an eligible not-yet-accepted operation is explicit, authorized and auditable; it never erases the original operation or evidence.
- An unknown submission outcome must first be resolved against the server's durable record using the original operation identity.
- An accepted operation is not cancelled or deleted. Any correction uses a separate linked business workflow.
- Cancellation does not cascade to dependents. Each dependent remains preserved and is independently reviewed and resolved.
- Operation-specific eligibility, dependent handling and API/state details remain open.


## DEC-037 — Operation-specific eligibility

The owner approved the conservative operation-category cancellation eligibility direction in [Document 30](30-operation-specific-cancellation-eligibility-matrix.md). Cancellation remains limited to eligible not-yet-accepted operations; unknown outcomes require durable lookup; accepted operations require linked domain corrections; payment/refund status requires authoritative provider verification; and dependent operations are never automatically cancelled. The detailed matrix and required tests are recorded in Document 30.
