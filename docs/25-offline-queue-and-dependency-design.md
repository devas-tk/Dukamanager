# 25 — Offline Queue and Dependency Design

**Status:** Detailed technical-design draft. DEC-031 logical queue structure explicitly approved by the owner on 11 December 2026. This document advances the next dependency-design topic; it does not authorize implementation, production migrations or deployment.

## 1. Purpose

Specify how offline operations are represented, linked and processed without mutating original evidence or violating dependency order. Synchronization lifecycle states are defined in document 24. This document focuses on logical queue records and dependency semantics.

## 2. Approved logical record groups (DEC-031)

1. **Immutable operation envelope and original business payload.** Identifies the operation and preserves exactly what the device submitted.
2. **Dependency records.** Explicitly identifies prerequisite operation identities and dependency relationships.
3. **Mutable synchronization-processing metadata.** Tracks attempts, scheduling, processing status and transport diagnostics without changing the original submission.
4. **Server outcome and linked resolution records.** Stores authoritative result references, conflict decisions and corrective actions separately from the original operation.

## 3. Logical envelope

The envelope should identify, subject to final schema review:
- stable operation UUID;
- originating device identity;
- business and shop-location scope;
- initiating user identity;
- operation type and schema version;
- creation timestamp in UTC;
- canonicalization version and payload digest;
- dependency-set reference or version.

The exact uniqueness scope and field names remain open. The identity must be stable across retries and must not be regenerated when the client restarts or reconnects.

## 4. Original business payload

The payload preserves the exact submitted business intent and relevant snapshots, such as product identifiers, quantities, submitted prices/discount/tax snapshots, provisional references and payment-submission references where applicable. It must not be reconstructed from a later product catalogue or silently refreshed before replay. Server-side validation still determines whether it can be accepted. Sensitive fields must be minimized; full payment credentials, secrets and unnecessary personal data must not be stored in the queue or diagnostic logs.

## 5. Processing metadata

Mutable processing metadata is stored separately and may include current synchronization state, attempt count, last-attempt time, next eligible retry time, last classified error, last server contact and processing lease/claim data. Updates to these fields must not change the canonical original envelope or payload digest. Retry scheduling values and queue capacity limits remain open.

## 6. Dependency model

Represent dependencies as explicit directed edges from a dependent operation to a prerequisite operation identity. A dependency is satisfied only when the prerequisite has a server-confirmed outcome that permits the dependent operation to proceed. Local completion or mere transmission does not satisfy a dependency.

Examples:
- A payment submission references the sale operation it relates to.
- A receipt operation references the accepted sale workflow; official receipt allocation remains server-controlled.
- A follow-up inventory or return operation references the accepted originating business operation where the domain workflow requires it.
- A correction references the original operation and the authorized resolution/correction record; it does not replace the original.

The exact operation-to-dependency mapping must be finalized against domain workflows and API contracts. Do not create artificial dependencies where operations are genuinely independent.

## 7. Ordering, cycles and independent branches

The dependency graph must be acyclic. The server validates referenced operation identities, business/device scope, allowed dependency type and graph consistency before processing. A missing, rejected, conflicted, quarantined or otherwise unresolved prerequisite keeps the dependent operation blocked unless a separately specified domain rule provides a safe terminal response. Queue priority never overrides dependency order (DEC-020).

Independent branches may proceed only when the server can establish that they do not share mutable resources or violate transaction invariants. A batch containing multiple operations must not be treated as one atomic transaction unless the domain contract explicitly defines it that way. Exact branch scheduling, cycle detection response and safe-parallelism rules remain open.

## 8. Server outcomes and corrections

The server outcome is a separate authoritative record associated with the stable operation identity. It records the durable result and relevant domain identifiers/version references. If the client loses the response, an outcome lookup returns this original result. Corrections and conflict resolutions are separate linked records with actor, reason, evidence and approval references. Neither client retries nor staff corrections may overwrite the original submission or accepted result.

## 9. Schema evolution

Every operation envelope identifies its schema version. The server must explicitly support, migrate through a defined compatibility adapter, or reject an unsupported version with a stable reason; it must not guess the meaning of unknown fields. Canonicalization version is separately recorded so payload verification remains reproducible when serialization rules evolve. Exact compatibility window and retirement policy remain open.

## 10. Security and privacy boundaries

DEC-031 approves logical separation only. Local encryption, browser storage threat controls, key custody, device compromise response, field-level permissions, retention schedules, export and deletion/disposal controls remain separate sensitive design decisions. Use least privilege and data minimization. Diagnostics should use operation references and error categories rather than copying entire business payloads. The server must revalidate identity, authorization, device status, scope, payload integrity and business rules.

## 11. Planned acceptance tests (not executed)

1. Processing metadata updates do not alter original envelope/payload bytes or canonical digest.
2. Stable operation identity survives reload, reconnect and retry.
3. Duplicate same-identity/same-content submissions return one original server outcome.
4. Same identity with altered content is rejected/held as integrity conflict.
5. Dependency edges reference valid operation identities and permitted scope.
6. Cycles are detected and never processed.
7. Dependent payment remains blocked until its sale prerequisite is accepted.
8. Official receipt assignment remains server-side and follows the sale workflow.
9. Rejected/conflicted/quarantined prerequisites do not silently release dependents.
10. Independent branches proceed only when safe under server-validated invariants.
11. Outcome lookup after lost response returns original result.
12. Corrections link to originals and never rewrite them.
13. Unsupported schema versions receive explicit handling.
14. Diagnostics do not expose unnecessary customer/payment data.
15. Revoked devices and unauthorized users cannot submit operations for acceptance.

## 12. Open design decisions

- Exact IndexedDB object stores and server-side tables/columns.
- Operation ID uniqueness scope and idempotency retention.
- Canonical envelope format, digest inputs and canonicalization upgrades.
- Payload size limits and attachment/reference handling.
- Dependency edge schema, allowed edge types, cycle detection and maximum graph depth.
- Safe independent-branch concurrency and shared-resource detection.
- Queue capacity, backpressure, batching, fairness and priority aging.
- Session expiry, reauthentication and device revocation with pending records.
- Local encryption, browser/device key custody and compromised-device response.
- Retention, legal holds, queue expiry and unresolved-operation recovery.
- Exact API outcome lookup and error/status contracts.

## 13. Scope boundary

DEC-031 approves the four logical record groups and separation principles only. It does not approve encryption/key custody, numeric retention or retry settings, new permission delegations, final physical schema, implementation, production migrations or deployment. Sensitive items require separate explicit owner approval.


## Approved dependency architecture (DEC-032)

The owner approved explicit directed dependency relationships referencing stable operation IDs, validated server-side for identity, scope, permitted type and acyclic graph structure. A dependent operation remains blocked until its prerequisite reaches an allowed accepted outcome. Atomic domain effects remain coordinated within the domain transaction rather than being split into separately replayed queue operations. Independent branches may proceed only where safety is established. Payment-provider verification remains separate from synchronization acceptance. Exact dependency types, graph-depth limits, cycle handling, safe parallelism and physical database enforcement are expanded in document 26. This approval does not authorize implementation.


## Approved dependency types and relational model (DEC-033)

The approved dependency types are `requires_accepted_operation`, `requires_domain_record` and `requires_resolution`. Atomic domain workflows are explicitly separate from queue dependency edges. A dedicated relational dependency table is approved in principle, with foreign keys, unique edge constraints, self-reference prevention, valid-type constraints, same-business scope validation and concurrency-safe cycle prevention. Rejected prerequisites do not automatically satisfy or release dependents. Exact schema names and graph limits remain open. See document 27. No implementation is authorized.

## DEC-035 — Preservation and correction of dependency records

- Preserve original queued operation envelopes and dependency declarations when a prerequisite fails.
- Do not cascade-delete, silently cancel or rewrite dependent queue records.
- Corrections are new linked operations with new stable identities; the original operation remains unchanged.
- Revalidate each dependent independently before it can resume.
- Any explicit cancellation or authorized dependency correction is represented separately with actor, reason, timestamp and linked operation references.
- Exact local queue representation and server persistence fields for cancellation/correction remain open.
