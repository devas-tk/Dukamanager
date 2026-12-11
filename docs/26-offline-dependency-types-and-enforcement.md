# 26 — Offline Dependency Types and Enforcement

**Status:** Detailed technical-design draft. DEC-032 dependency architecture explicitly approved by the owner on 11 December 2026. This document develops dependency types and enforcement; it does not authorize implementation, production migrations or deployment.

## 1. Core model

Represent each dependency as a directed edge from a dependent operation to a prerequisite operation. Both endpoints use stable operation IDs. The edge records the dependency type and creation/audit metadata. The server, not the client, determines whether the edge is valid and whether its prerequisite outcome permits processing.

## 2. Proposed dependency types

These are proposed technical categories for further design, not yet a separately approved final enumeration:

| Type | Meaning | Example |
|---|---|---|
| `requires_accepted_operation` | A prerequisite operation must be accepted first. | Payment submission refers to its sale operation. |
| `requires_domain_record` | A prerequisite authoritative domain record must exist. | Return references an accepted original sale. |
| `requires_resolution` | A conflict/recovery decision must be completed before proceeding. | Recovery action waits for owner-authorized case resolution. |
| `same_atomic_workflow` | Effects belong inside one server transaction, not a separately scheduled queue dependency. | Sale, required stock movement and operational financial records. |

The last category is a workflow annotation, not a queue edge that can be independently scheduled. Final names and exact allowed edge mappings require review against all domain workflows.

## 3. Domain examples

### 3.1 Sale and inventory

The offline sale submission is the operation identity. On server acceptance, sale creation and required inventory/financial/audit effects are coordinated atomically according to the sale domain transaction. Do not create separate replayable queue operations for internal effects that must commit together.

### 3.2 Payment

A separately submitted payment operation references the sale operation or authoritative sale record it belongs to. It cannot be processed as a payment for a nonexistent/unaccepted sale. Synchronization acceptance of the payment submission does not establish provider confirmation. M-Pesa provider events are independently authenticated, correlated and idempotently reconciled.

### 3.3 Receipt

Official receipt numbering and assignment are server-controlled within the accepted sale workflow. A provisional offline receipt reference is not a separate authority to issue an official receipt. Any separately queued receipt delivery/printing task must reference the accepted sale/official receipt record.

### 3.4 Returns and refunds

A return references the original accepted sale. A refund references the accepted return and original payment as required by the payment workflow. The original sale/payment records remain immutable; reversals and corrections are linked records.

### 3.5 Purchase and goods receipt

A goods receipt references its purchase order when one exists. A direct purchase may follow its separately defined direct-purchase workflow. Stock and landed-cost effects are committed atomically as required by the accepted goods-receipt transaction.

## 4. Validation requirements

Before accepting a dependency edge, the server validates:
- dependent and prerequisite operation identities exist or are validly staged for the same submission graph;
- both belong to the same business and compatible shop-location scope;
- originating device/user context is authorized for the operation and business;
- the dependency type is permitted for the dependent operation type;
- the prerequisite has an outcome/state that satisfies the required dependency;
- no self-reference or directed cycle is introduced;
- the edge does not bypass an atomic domain workflow or payment-verification rule.

Client-provided dependency declarations are requests, not trusted authorization. The server derives or validates the allowed relationship from the operation type and domain rules.

## 5. Graph rules

The graph must be directed and acyclic. A node may have multiple prerequisites. A prerequisite may have multiple dependents. A dependent operation is eligible only when all mandatory prerequisites are satisfied. Optional relationships must be explicitly typed and cannot be interpreted as mandatory prerequisites by accident.

If a prerequisite is pending, blocked, conflicted, rejected or quarantined, dependent operations remain blocked or receive an explicit domain-specific terminal/review outcome. They are never silently discarded or released. A rejected prerequisite does not become satisfied merely because it is terminal; the dependent workflow must be explicitly cancelled, corrected or resolved through a separate authorized action.

## 6. Concurrent cycle prevention

A naive application-level check followed by insert is insufficient: two concurrent requests can each pass a cycle check and jointly create a cycle. Final implementation must serialize graph mutations within the relevant business scope or use an equivalent database-enforced concurrency strategy, then re-check reachability before committing the new edge. Exact PostgreSQL locking/constraint approach, graph-size limits and deadlock policy remain open for the physical-schema review.

## 7. Safe independent branches

Independent operations may proceed despite a blocked branch only when the server can establish that they do not depend on its outcome and cannot violate shared stock, price, payment, receipt, cash-shift or other business invariants. Priority scheduling never overrides dependency order. Safe parallelism requires explicit resource/conflict controls; timestamps alone do not prove independence.

## 8. Planned acceptance tests (not executed)

1. Valid sale prerequisite allows dependent payment only after sale acceptance.
2. Payment cannot proceed when its sale is absent, blocked or rejected.
3. Return cannot proceed without the accepted original sale.
4. Refund cannot proceed without the required accepted return/payment linkage.
5. Goods receipt validates purchase-order relationship where applicable.
6. Cross-business or incompatible location dependency is rejected.
7. Unauthorized user/device cannot create or use a dependency edge.
8. Self-dependency and direct/indirect cycles are rejected.
9. Concurrent requests attempting to create a cycle cannot both commit.
10. Pending/conflicted/quarantined prerequisite keeps dependents blocked.
11. Rejected prerequisite does not silently release dependents.
12. Sale, inventory and required financial/audit effects remain atomic.
13. Payment provider confirmation remains independent from queue synchronization.
14. Independent safe branch can proceed without releasing blocked dependents.
15. Official receipt number is allocated only by the authoritative server workflow.
16. Corrections preserve original operations and link to authorized resolutions.

## 9. Open items

- Final dependency type enumeration and mapping by operation type.
- Exact edge schema, foreign keys, uniqueness and indexes.
- Whether dependency edges may reference operations in the same submitted batch before server persistence.
- Graph depth/width and maximum number of dependencies.
- PostgreSQL concurrency-safe cycle prevention and locking scope.
- Optional versus mandatory dependency semantics.
- Cancellation/recovery behavior for dependents of rejected prerequisites.
- Safe independent-branch resource-conflict detection.
- API contract for dependency declaration, validation errors and blocked reasons.
- Monitoring and operator visibility for long-blocked dependency chains.

## 10. Scope boundary

DEC-032 approves the dependency architecture principles only. The table of dependency types is a proposal for subsequent review, not a final approved permission or schema contract. No implementation, production migration, new manager override, numeric graph limit or deployment is authorized.
