# Operation-Specific Cancellation Eligibility Matrix

**Decision:** DEC-037  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Dukamanager offline synchronization, operation cancellation and business transaction integrity  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define conservative operation-specific eligibility for cancelling submitted or queued work. Cancellation is a controlled lifecycle action, not deletion of the original operation and not a mechanism for reversing accepted business effects.

## 2. Approved universal safeguards

1. Cancellation is limited to operations that have not been accepted and are eligible under their operation-specific business rules.
2. Before cancellation, resolve any unknown submission outcome by querying the authoritative server record with the original stable operation identity.
3. Cancellation must not erase or rewrite the original operation, payload, dependency declarations or evidence.
4. Cancellation never automatically cascades to dependent operations. Preserve and independently review each dependent.
5. Cancellation is permission-checked, attributable, reasoned where required, idempotent and audited.
6. Accepted operations are immutable. Use the appropriate linked return, refund, reversal or inventory-adjustment workflow.
7. Payment-provider status must be authoritatively checked before any payment/refund cancellation or correction decision.
8. Existing role boundaries remain in force. Elevated payment, financial and inventory-integrity cases require owner authorization unless a separate explicit delegation is approved.
9. No cancellation may bypass idempotency, transaction integrity, payment verification, dependency constraints or required audit persistence.

## 3. Approved eligibility direction by operation category

| Operation category | Approved direction | Important condition |
|---|---|---|
| Local draft not submitted | May be cancelled by an authorized user | No server-accepted business effect exists; preserve any required local audit trail |
| Queued sale | May be eligible before acceptance | Check server outcome, stock/business rules, dependencies and permissions; accepted sale requires a linked correction workflow |
| Stock-count submission | May be eligible before acceptance | Preserve count evidence; accepted stock adjustments require a linked correction |
| Purchase order | May be eligible before acceptance | Must respect supplier/business commitments and any downstream receipt/payment dependencies; exact conditions remain to be specified |
| Goods receipt | Restrict cancellation | Accepted receipt and inventory effects require linked corrective workflow, not erasure |
| Payment operation | High-control cancellation | Resolve provider and server status first; no cancellation based solely on timeout or client assertion |
| Refund operation | High-control cancellation | Verify provider status and original payment; owner authorization for elevated financial cases unless explicitly delegated |
| Inventory adjustment | Restrict cancellation | Accepted adjustment requires a linked, authorized correction preserving stock history |
| Security/audit evidence | Original evidence is never erased | Corrections or disposition are separate audited records under retention and access controls |

The matrix establishes the approved policy direction. It does not yet define every business precondition or authorize a particular endpoint or permission key.

## 4. Dependency handling

- Before cancellation, identify direct and transitive dependents and show the impact to the authorized reviewer.
- Do not cancel dependents automatically.
- Keep affected dependents preserved and blocked until independently revalidated, explicitly cancelled if eligible, or otherwise resolved under their own rules.
- Any correction to dependency declarations is a separate authorized and auditable action subject to graph constraints.
- A cancellation result for one operation does not imply that any dependent is safe to proceed.

## 5. Required lifecycle behavior

The future API/state design must distinguish at least:
- cancellation requested;
- cancellation accepted/recorded for an eligible unaccepted operation;
- cancellation rejected as ineligible or unauthorized;
- outcome lookup required/unknown;
- operation already accepted and therefore requires a domain correction workflow.

These are conceptual outcomes, not final enum values or API names. Exact state names, event names, request/response schemas and permission keys remain open.

## 6. Required acceptance tests

1. Local draft cancellation creates no server business effect and preserves required evidence.
2. Eligible queued operations can be cancelled only before authoritative acceptance.
3. Unknown submission outcomes trigger server lookup before cancellation.
4. Accepted sales, goods receipts, payments, refunds and inventory adjustments cannot be erased through queue cancellation.
5. Payment/refund decisions require authoritative provider-state handling.
6. Cancellation does not cascade to direct or transitive dependents.
7. Dependency impact is visible and each dependent is independently resolved.
8. Unauthorized roles cannot cancel restricted operation categories.
9. Elevated financial/inventory-integrity cases enforce owner authorization unless explicit delegation exists.
10. Duplicate or interrupted cancellation requests return the durable prior outcome without duplicate effects.
11. Required audit failure prevents a cancellation action from committing where audit and action share a transaction.
12. Original operation payload, digest, dependencies and evidence remain preserved.

## 7. Open details

Further design is required for:
- precise preconditions and eligibility by individual operation subtype;
- supplier commitment and purchase-order cancellation conditions;
- payment-provider cancellation/reversal capabilities and status mapping;
- dependency-impact display and review workflow;
- exact permission keys, separation of duties and reason/evidence fields;
- cancellation state/event and API contracts;
- local queue behavior and recovery after device loss;
- retention and user-facing messages.

These details must not be inferred during implementation.

## 8. Authorization boundary

DEC-037 approves this architecture direction and eligibility matrix only. It does not authorize application implementation, production database migrations, production integrations, deployment or live data changes.


## DEC-038 — Applying the cancellation workflow

The owner approved the request-and-approval workflow in [Document 31](31-cancellation-request-and-approval-workflow.md). The eligibility matrix is applied after authoritative status resolution. A request does not cancel an operation; dependency impact and authorization are reviewed, approval is obtained where required, and all material facts are revalidated immediately before execution. Changed facts require renewed review. The operation-category eligibility and safeguards in this document remain in force.
