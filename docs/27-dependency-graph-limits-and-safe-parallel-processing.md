# 27 — Dependency Graph Limits and Safe Parallel Processing

**Status:** Detailed technical design. DEC-033 dependency types and relational enforcement direction, and DEC-034 graph limits and initial concurrency policy, were approved by the owner on 11 December 2026. Remaining scheduler, override and implementation details require further review. No implementation, production migration or deployment is authorized.

## 1. Why graph limits matter

A dependency graph that grows without bounds can increase synchronization latency, memory use, query cost and recovery complexity. Limits should protect the service without rejecting ordinary shop workflows or silently losing queued operations.

## 2. Recommended graph model

- One node represents one stable offline operation identity.
- A directed edge represents one approved dependency type: `requires_accepted_operation`, `requires_domain_record` or `requires_resolution`.
- All mandatory prerequisites must be satisfied before a dependent operation is eligible.
- Graphs are acyclic and scoped to one business; shop-location compatibility and user/device authorization are validated separately.
- Atomic domain workflows are not graph edges. Their effects commit together within the relevant server transaction.

## 3. Proposed bounds — not yet approved

I recommend configurable server-side limits rather than hard-coding values into clients:

| Limit | Proposed starting policy | Reason |
|---|---|---|
| Maximum direct prerequisites per operation | 20 | Prevents a single operation from depending on an unbounded set. |
| Maximum dependency-chain depth | 25 | Bounds traversal and helps detect pathological chains. |
| Maximum operations in one submitted sync batch | 100 | Limits request size and transaction pressure; batch processing must still commit domain operations atomically. |
| Maximum dependency edges created in one batch | 500 | Bounds graph validation work. |

These are initial engineering proposals, not owner-approved production limits. The server should reject an over-limit submission with an explicit, actionable validation result; it must retain the original client queue record and must not silently truncate dependencies. Limits should be configurable after load testing and threat modelling.

## 4. Safe parallel processing

Operations may run in parallel only if:
1. all mandatory prerequisites are satisfied;
2. the operations do not share mutable business resources in a way that can violate invariants;
3. each operation independently passes authorization, idempotency and state validation;
4. database concurrency controls protect shared stock, price, cash, receipt and financial records;
5. any required audit event commits consistently with the business action;
6. a failure in one branch does not release dependents in another branch.

A timestamp or absence of a direct dependency edge is not proof that two operations are independent. The server must apply domain-aware conflict checks and locking/version controls.

## 5. Suggested resource-conflict categories

- Inventory: same product/location valuation pool, batch quantity or stocktake scope.
- Sales and pricing: same sale identity, price version or promotion state.
- Payments/refunds: same provider transaction, original payment or refund limit.
- Receipts/tax: same receipt sequence, sale or tax-submission identity.
- Cash shifts: same active shift/cash account or reconciliation period.
- Purchasing: same purchase order, goods receipt or supplier invoice balance.
- Security/recovery: same device, conflict case, audit evidence or privileged approval.

The list is a design aid; final resource keys and conflict rules must be mapped to actual domain commands.

## 6. Fairness and starvation

Priority classes influence scheduling but cannot bypass dependencies. Within an eligible class, use fair scheduling so a repeatedly failing or large branch does not starve unrelated eligible work. Consider aging lower-priority eligible operations, bounded per-device concurrency and per-business quotas. Do not discard lower-priority records under pressure; apply backpressure and surface capacity warnings.

## 7. Failure and retry behavior

- Retry only transient failures, preserving stable operation identity and payload.
- Before retrying an uncertain outcome, query the server by original identity.
- Keep dependents blocked while a prerequisite is pending, conflicted, rejected or quarantined unless an explicit domain resolution changes the workflow.
- A rejected prerequisite does not automatically satisfy the dependency.
- Over-limit or malformed graphs are rejected/held with an actionable reason; original queue evidence is retained.
- A server interruption must not leave partially committed domain effects.

## 8. Planned acceptance tests (not executed)

1. Enforce configured direct-prerequisite, chain-depth, batch-operation and edge-count limits.
2. Reject over-limit graphs without truncating or deleting client records.
3. Permit independent operations to proceed when resource checks establish safety.
4. Serialize or safely coordinate operations that contend for the same stock valuation row.
5. Prevent conflicting payment/refund operations from exceeding authoritative payment state.
6. Preserve receipt sequence uniqueness under parallel sale acceptance.
7. Keep dependents blocked after prerequisite rejection or quarantine.
8. Ensure one branch's failure does not block unrelated safe branches unnecessarily.
9. Demonstrate fairness under sustained eligible queue load.
10. Verify backpressure without silent data loss.

## 9. DEC-034 owner-approved constraints and remaining decisions

- **Approved:** maximum 20 direct prerequisites, dependency-chain depth 25, 100 new operations per synchronization batch and 500 new dependency edges per batch.
- Decide whether approved limits are global service limits or allow owner-controlled per-business overrides; no overrides are approved yet.
- **Approved:** initially one active mutating synchronization operation per POS device and up to two independent mutating operations per business across devices. Fairness and backpressure are required; exact scheduler algorithm remains open.
- Approve domain resource-conflict keys and scheduling granularity.
- Define how an over-limit graph is corrected while preserving immutable original submission evidence.

## 10. Scope boundary

This document is a proposal only. DEC-034 approves the numeric graph limits and initial concurrency policy stated above, but not a final scheduler algorithm, implementation, production migrations or deployment. Those require separate owner decisions and verification through load, concurrency, recovery and security testing.


### DEC-034 — Owner approval

**Approved by owner on 11 December 2026.** Approved limits: 20 direct prerequisites per operation; dependency-chain depth 25; 100 new operations per synchronization batch; 500 new dependency edges per batch. Initial concurrency: one active mutating synchronization operation per POS device and up to two independent mutating operations per business across devices. Shared-resource conflicts must be coordinated; dependency order, fairness and backpressure are mandatory. Over-limit work is not silently truncated or deleted. These limits remain subject to load/concurrency/recovery/security validation before any increase. No implementation, production migration or deployment is authorized.

## DEC-035 — Failure handling across dependency graphs

- Failure of a prerequisite does not automatically cancel or delete any descendant operation. Descendants remain blocked while the failed prerequisite is unresolved.
- A correction is a new linked operation. The original node and its submitted dependency edges remain preserved.
- After correction, each affected dependent is revalidated; graph reachability alone does not imply that a dependent is safe to release.
- Cancellation is explicit and auditable, and does not remove the original node or evidence. Any authorized dependency-edge correction is separately recorded and checked for graph constraints.
- Detailed graph propagation, cancellation eligibility and recovery scheduling rules remain open.
