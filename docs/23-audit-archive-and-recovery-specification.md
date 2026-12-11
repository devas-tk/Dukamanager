# Audit Archive and Recovery Specification

**Document status:** Detailed technical-design draft  
**Owner decision:** DEC-029 — Option B approved on 11 December 2026  
**Scope:** Audit-event archival, integrity checkpoints, monitoring and recovery design  
**Implementation status:** Not implemented. This document does not authorize application implementation, production migrations, provider selection, production deployment or retention-policy activation.

## 1. Approved architecture direction

The owner selected Option B: a protected independent audit archive with signed periodic integrity checkpoints.

- PostgreSQL remains the operational audit store and source of truth for application audit events.
- Critical business actions and their required operational audit events follow DEC-028: where they share a database transaction, they commit atomically; required audit-write failure rolls back the action.
- Archive delivery is asynchronous and durable. An independent archive outage after the operational transaction commits does not reverse the valid business action.
- Archive storage must be independently controlled from ordinary application and operational database permissions and protected against ordinary modification or deletion.
- Periodic manifests/checkpoints provide cryptographic evidence for archived batches. Checkpoint signing credentials must be managed separately from the application and database administration boundary.
- Integrity mismatches and unreconciled recovery differences become controlled, attributable incidents; the system must not silently overwrite or choose between conflicting evidence.
- Recovery from archive/backup evidence requires a documented reconciliation process and owner authorization before normal service resumes.

Option B is an architecture direction, not a selection of a cloud provider, storage class, retention period, signing algorithm, key-management product or deployment topology.

## 2. Logical components and trust boundaries

1. **Operational audit store (PostgreSQL):** stores immutable-by-ordinary-workflow audit events, stable event IDs, event ordering metadata and archive-delivery state.
2. **Transactional archive-outbox record:** created in the same transaction as the operational audit event where the database boundary permits. It identifies the event to archive without making the external archive call part of the business transaction.
3. **Archive delivery worker:** reads pending archive work, sends the original event and required metadata, and records acknowledgements/retry state. Delivery is at-least-once; the archive must deduplicate by stable event identity.
4. **Independent protected archive:** stores the original event envelope and archive receipt/metadata in a separately controlled administrative boundary. Protection against ordinary overwrite/deletion is required; exact immutability/retention-lock mechanism remains a provider and legal review item.
5. **Checkpoint builder and signer:** periodically builds a manifest for a defined, contiguous archive batch and obtains a signature through separately controlled key custody. Private signing material must not be stored in application configuration, source control or the operational database.
6. **Verification service:** independently verifies archived event digests, manifest signatures, batch continuity and checkpoint linkage; reports mismatches for investigation.
7. **Monitoring and recovery workflow:** exposes archive lag/failure, verification results, unresolved discrepancies and recovery status to authorized roles.

The archive and signing trust boundaries must not be administered solely through the same ordinary application credentials used to modify business data.

## 3. Event identity, envelope and delivery semantics

Each audit event retains a globally unique stable event ID, business scope, event type, actor reference where applicable, occurrence timestamp, recorded timestamp, correlation/causation references, schema version and canonical payload representation or protected payload reference.

- The original event is preserved; later corrections are new linked events.
- Archive retries reuse the same event ID and identical canonical content.
- The archive enforces idempotent acceptance by event ID and detects a repeated ID with different content as an integrity/conflict incident.
- Archive acknowledgements identify the event or batch accepted and the archive receipt/version.
- The operational record distinguishes pending, delivered, retryable failure, quarantined/permanent failure and verification-mismatch states.
- Delivery order is tracked using a stable per-business or per-stream sequence. The exact sequence scope and partitioning require detailed schema review; timestamps alone are not a reliable ordering mechanism.
- Acknowledgement loss is treated as an unknown outcome: query/retry using the same event identity, never create a replacement event.
- Archive completion does not change the underlying business transaction or its financial state.

Where a cross-service action cannot share the same database transaction, use a durable outbox/inbox or equivalent reliable hand-off. Define the boundary and failure semantics explicitly; do not claim atomicity across independent systems.

## 4. Canonicalization, digests and signed checkpoints

DEC-026 approved SHA-256 over a deterministic, versioned canonical representation for offline evidence. The same principle applies to archive verification, subject to a documented canonical event-envelope specification.

The canonicalization specification must define:
- included fields and excluded transport-only fields;
- stable field ordering and UTF-8 encoding;
- numeric, timestamp, null and Unicode normalization rules;
- payload schema and canonicalization version;
- treatment of optional fields and unknown future fields;
- algorithm identifier and future algorithm-agility metadata.

A checkpoint manifest should include:
- manifest ID and format/version;
- business/stream scope;
- first and last included sequence identifiers;
- event count and batch boundary;
- digest(s) covering the exact archived event envelopes;
- previous checkpoint digest/reference;
- creation time and archive confirmation time;
- digest algorithm and canonicalization version;
- signing-key identifier and signature metadata.

The selected batch-digest construction (for example, a digest over a deterministic ordered manifest of event digests) must be specified and tested before implementation. A chained manifest makes omission, reordering or alteration detectable relative to a trusted prior checkpoint; it does not by itself prevent an administrator from replacing all copies or compromising the signing key.

Signing keys require separate access control, protected storage, rotation and recovery procedures. Key loss must not make historical records unverifiable; preserve verification material and key identifiers according to a reviewed lifecycle policy. Key compromise requires an incident process that identifies affected checkpoints and establishes a new trusted checkpoint boundary.

## 5. Failure states and operational behavior

| Condition | Required behavior |
|---|---|
| Archive temporarily unavailable | Keep archive work pending; retry with bounded backoff and jitter; alert on sustained lag. |
| Archive acknowledgement lost | Query/retry with the same event ID; archive deduplicates. |
| Same event ID, same digest | Return the original archive receipt; do not create a duplicate. |
| Same event ID, different digest | Quarantine as an integrity/conflict incident; preserve both observations. |
| Permanent schema/validation rejection | Stop unchanged retries; quarantine and alert authorized operators. |
| Checkpoint signing service unavailable | Preserve archived events and pending checkpoint work; do not fabricate an unsigned checkpoint as verified. |
| Signature or digest mismatch | Mark verification failed, preserve evidence, restrict affected recovery actions and open an incident. |
| Archive backlog exceeds approved threshold | Alert owner/authorized operators; do not silently discard events. |
| Archive storage capacity or account failure | Raise operational incident and follow documented continuity plan; no automatic evidence deletion. |

Exact retry limits, backoff, alert thresholds, queue capacity, escalation and service-level objectives remain open. Archive delivery must not become a hidden dependency that blocks every otherwise valid business operation after its operational audit event has committed, consistent with DEC-028.

## 6. Access control and separation of duties

- Ordinary application users and application service accounts cannot update/delete existing operational audit events.
- Archive write credentials are narrowly scoped to append/create or provider-equivalent protected writes; they must not grant routine archive deletion or retention-policy administration.
- Archive administration is separated from ordinary application/database administration where practical.
- Signing operations are restricted to an approved signing service or protected key facility; application users cannot retrieve private key material.
- Verification can be performed by a restricted service and reviewed by authorized personnel.
- Audit access, archive exports, permission changes, signing-key administration, verification failures and recovery actions are themselves attributable and monitored.
- Business isolation and least privilege apply to archive search and export. Customer and payment data are minimized or masked in routine views.
- Emergency access is time-bound, justified, attributable and reviewed after use.

The exact role matrix, archive provider permissions, privileged-administrator model and separation-of-duties controls require explicit security review before production.

## 7. Recovery and reconciliation procedure

Recovery must distinguish database restoration from evidence verification.

1. Declare and record the incident; preserve affected systems and evidence.
2. Restrict risky write paths as appropriate without destroying queued operations or source records.
3. Identify the latest known-good database backup and latest independently verified signed archive checkpoint.
4. Restore the database into an isolated recovery environment.
5. Verify database audit events and archived envelopes against canonical digests, signatures, sequence continuity and checkpoint linkage.
6. Compare event identities and business references to identify missing, duplicate, reordered or conflicting records.
7. Reconcile only through attributable, linked recovery records. Do not replay archived audit events as business commands or recreate sales/payments/stock movements merely to make counts match.
8. Preserve unresolved discrepancies for investigation and owner decision.
9. Obtain owner authorization and required technical/security review before reopening affected workflows.
10. Record recovery completion, residual limitations and follow-up actions in the audit trail.

The archive is not a substitute for encrypted database backups, database point-in-time recovery or tested application/configuration recovery. Backup cadence, recovery-point objective and recovery-time objective must be consistent with the broader deployment recovery plan.

## 8. Monitoring and operational reporting

Authorized operators should be able to see:
- oldest pending archive event and archive lag;
- pending, delivered, retrying, quarantined and failed counts;
- last successful archive acknowledgement;
- last successful checkpoint and verification;
- checkpoint sequence gaps and integrity mismatches;
- signing-service availability and key lifecycle alerts;
- recovery status and unresolved reconciliation cases.

Monitoring is read-only with respect to business transactions. It cannot alter, approve, delete or rewrite source records. Alert channels, thresholds, escalation and diagnostic retention remain open.

## 9. Cost and deployment evaluation

Option B adds costs in:
- independent archive storage and retention;
- event transfer and archive request operations;
- checkpoint generation, signing and verification;
- protected key management;
- monitoring, alerting and operational logs;
- backup/recovery exercises and administration.

Cost depends on event volume, average event size, retention/legal holds, retrieval frequency, archive region, immutability features, transfer rates and key-management pricing. Do not select a provider or promise a monthly price until these inputs and deployment requirements are known.

For the single-shop launch, implement the design in stages and avoid enterprise-scale multi-region complexity unless a documented risk or availability requirement justifies it. Cost optimization must not weaken the approved independence, evidence preservation or recovery properties.

## 10. Open decisions and required reviews

The following remain open and are not implicitly approved by DEC-029:
- archive provider, region, storage class and exact immutability/retention-lock capability;
- archive retention schedules, legal holds, privacy review and authorized disposal;
- event-envelope schema, canonicalization rules and sequence scope;
- batch digest construction, signature format and algorithm-agility plan;
- signing-key custody, rotation, revocation, backup and recovery;
- archive/database administrator separation and emergency access;
- retry limits, backoff, backlog thresholds, alerts and escalation;
- verification cadence and incident response runbooks;
- recovery-point/recovery-time targets and restore-test schedule;
- estimated operating cost and service-provider terms.

Before production, review applicable Kenyan privacy, records-retention and business requirements with qualified advisers and confirm provider security, contractual and data-location terms.

## 11. Planned acceptance tests

These are design requirements, not evidence of implementation or execution:

- Archive delivery is durable across worker restart and process interruption.
- Duplicate delivery of the same event ID and digest produces one logical archive record.
- Reuse of an event ID with altered content is quarantined and raises an alert.
- Archive outage preserves pending work and does not reverse a valid committed business action.
- Recovery from lost acknowledgement does not duplicate archive records.
- Checkpoint manifests cover the declared contiguous event range and verify against archived events.
- Altered, omitted, reordered or substituted archived events cause verification failure.
- Invalid signatures and unavailable/rotated signing keys are handled without falsely marking checkpoints verified.
- Archive and signing credentials cannot be used by ordinary application accounts to delete evidence or retrieve private keys.
- Recovery restores from database backup and reconciles against the independent archive without replaying business commands.
- Recovery discrepancies remain unresolved until an attributable authorized decision is recorded.
- Sensitive archive access, export, permission changes, key events and recovery actions are audited.
- Retention/legal-hold behavior prevents unauthorized disposal once those policies are approved and configured.

## 12. Scope boundary

DEC-029 Option B approves the architecture direction only. It does not authorize implementation, production migrations, deployment, provider selection, retention periods, key-custody configuration, legal conclusions or irreversible archive-policy activation. These require further design, risk/cost review and explicit approvals where sensitive.
