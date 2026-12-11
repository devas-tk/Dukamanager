# 24 — Offline Synchronization State Machine

**Status:** Detailed technical-design draft. DEC-030 lifecycle and transition principles explicitly approved by the owner on 11 December 2026. This approval authorizes design documentation only, not implementation, production migrations or deployment.

## 1. Purpose and scope

Define the lifecycle of an offline operation from durable local creation through server processing, retry, conflict investigation and final outcome. Synchronization state is distinct from the business state of a sale, payment, receipt, inventory movement or other domain record.

The server remains authoritative. A client-side status or successful local write is not proof of server acceptance.

## 2. Approved lifecycle states (DEC-030)

| State | Meaning |
|---|---|
| `queued` | Operation is durably stored locally and awaits submission. |
| `submitting` | Client is transmitting the operation or awaiting the server response. |
| `pending` | Server has received the operation but processing or a prerequisite is not yet complete. |
| `accepted` | Server confirms the operation's authoritative result has committed durably. |
| `retry_wait` | A transient failure or uncertain transport outcome requires a safe retry after outcome lookup. |
| `blocked` | A required dependency or prerequisite is unresolved. |
| `conflict` | Submitted content or requested effect conflicts with authoritative server state or a prior operation identity. |
| `rejected` | A permanent validation or business-rule failure prevents acceptance of this exact submission. |
| `quarantined` | The operation/evidence requires controlled investigation and must not be automatically replayed or discarded. |

These are synchronization states, not payment or sale states. A sale may be synchronization-accepted while its electronic payment remains pending provider verification, subject to the separately approved payment and sale-completion rules.

## 3. Transition principles

- A locally created operation enters `queued` only after its durable local record and stable operation identity are saved.
- A queued operation may enter `submitting` only when the client has connectivity and submits with its original operation identity.
- The server validates the authenticated user session, enrolled-device status, business/location scope, authorization, dependencies, idempotency identity, payload integrity and applicable business rules.
- `accepted` is returned only after the authoritative server-side transaction and required records have committed. A response lost after commit is recovered by querying the original operation identity and returning the original durable result.
- A transient transport or service failure enters `retry_wait`; the client/server must first determine whether the operation already committed. Unknown outcome is not equivalent to known failure.
- A permanent validation/business-rule failure enters `rejected`; the unchanged operation is not repeatedly retried. A corrected submission is a new attributable operation linked to the rejected original where appropriate.
- An unresolved prerequisite enters `blocked`. Dependents remain blocked until the prerequisite reaches an allowed outcome.
- A conflict enters `conflict` and follows DEC-018, DEC-024 and DEC-025. No last-write-wins or silent server-state overwrite is permitted.
- Integrity mismatch, altered-content replay, suspicious identity reuse or exhausted retry handling requiring investigation enters `quarantined` as appropriate. Original payload and evidence remain preserved.
- An accepted operation is terminal for that exact operation identity. Corrections require separate linked auditable operations; the original accepted result is never rewritten.
- Rejected is terminal for that exact submitted content. Any permitted corrected attempt is a new operation, not mutation of the original.
- State transitions, reasons, attempts and timestamps are attributable and auditable. Client state is reconciled with server state after reconnect.

## 4. Idempotency and unknown outcomes

Each operation has a stable unique ID scoped to its originating enrolled device/business context and a deterministic payload digest with canonicalization version metadata. The exact identity composition and canonical envelope are still schema-design items.

- Same identity and same canonical content: return the original durable server outcome; do not repeat effects.
- Same identity and different content: reject/hold as an integrity conflict and preserve both the original and attempted evidence.
- If the server may have committed but the response was lost, query by stable identity before resubmitting.
- Retries preserve the original identity and payload. They must not create duplicate sales, payments, refunds, receipts or stock movements.
- Hashes support change detection; they do not independently authenticate a user/device or prevent a privileged administrator from changing both content and hash. Apply DEC-026 and DEC-029 protections.

## 5. Dependency and ordering rules

Operations declare dependencies on prerequisite operation identities or authoritative records. A payment cannot be processed before its sale prerequisite; dependent receipt, stock and financial effects must follow their applicable atomic server-side workflow. Priority classes in DEC-020 influence scheduling only and never override dependencies.

If a prerequisite is blocked, conflicted, rejected or quarantined, dependent operations remain blocked or are moved to an explicitly defined terminal/review state; they are not silently discarded. Independent branches may proceed only where the server can prove that doing so preserves transaction invariants. Exact dependency graph schema, cycle prevention and branch scheduling remain open.

## 6. Separation from domain/payment states

Synchronization acceptance means the server accepted the submitted operation. It does not itself mean:
- an M-Pesa/card provider has confirmed payment;
- a payment has been reconciled;
- a sale meets the full-confirmed-payment completion rule;
- an official receipt number has been assigned unless the sale workflow confirms that assignment;
- a return, refund, tax submission or supplier settlement has completed.

Payment-provider events and payment lifecycle states remain independently verified and idempotent. Offline electronic payment submissions remain pending until trusted provider verification.

## 7. Authorization and conflict handling

Apply the approved DEC-016 through DEC-025 controls:
- Validate user session and device lifecycle status before processing.
- Cashiers may view their own operation status and provide explanations/evidence, but cannot approve or execute conflict resolutions.
- Managers may investigate ordinary operational conflicts only within explicitly granted permissions and business rules.
- Owners review elevated financial, payment-verification, inventory-integrity, security and privacy exceptions unless a separate delegation is explicitly approved.
- Preserve original submissions and supporting evidence. Corrections are separate linked actions.
- A revoked device cannot submit new operations for acceptance. Recovery of previously queued data requires owner-authorized review and duplicate/integrity checks.

## 8. Retry and quarantine

Transient failures use bounded increasing delays with jitter; exact retry limits, delay schedule, error taxonomy and alert thresholds remain open. Permanent business-rule failures are not retried unchanged. Exhausted retry cases are preserved and quarantined for review, not deleted. Before any retry after an uncertain result, perform outcome lookup by stable identity.

## 9. Local queue durability and client presentation

The client must persist an operation before reporting it as safely queued. It must retain the original identity and content across application restarts, device sleep and network interruption. The UI must distinguish locally queued, submitting, server-pending, accepted, blocked, conflict, rejected and quarantined states. It must not display a server-confirmed success for a locally queued or uncertain operation.

Exact IndexedDB schema, encryption/key strategy, queue capacity, 24-hour queue-expiry behavior, device storage pressure, backup/export and local data minimization remain open design topics.

## 10. Audit and evidence

Record operation receipt, identity, device/user/business scope, canonicalization version and digest, validation outcome, state transitions, retry attempts, dependency holds, conflict evidence, investigator/approver decisions and final outcome. Apply DEC-026 through DEC-029: preserve original evidence, hash deterministically, audit required critical actions atomically, archive durably and verify signed archive checkpoints. Avoid unnecessary customer/payment data in diagnostic evidence.

## 11. Required acceptance tests (planned, not executed)

1. Durable local queue survives reload and temporary browser shutdown.
2. Duplicate same-ID/same-content submission returns one original result and creates no duplicate effects.
3. Same-ID/altered-content replay is rejected/held and evidence preserved.
4. Commit succeeds but response is lost; outcome lookup returns original result without duplicate effects.
5. Network interruption before server receipt safely retries.
6. Network interruption during/after commit resolves through identity lookup.
7. Invalid session or revoked device prevents acceptance.
8. Dependency blocks payment/receipt until prerequisite sale is accepted.
9. A blocked prerequisite does not permit dependent operation reordering.
10. Independent safe branch proceeds only when invariants remain satisfied.
11. Stock conflict does not silently overwrite authoritative inventory.
12. Permanent validation failure is not retried unchanged.
13. Retry exhaustion quarantines and preserves evidence.
14. Electronic payment remains unconfirmed until trusted provider verification.
15. Accepted synchronization does not falsely imply payment settlement or completed sale.
16. Cashier cannot resolve conflicts; manager/owner boundaries are enforced.
17. Corrections create linked actions and preserve originals.
18. Revoked/replaced device recovery follows owner-authorized review.
19. Audit-write failure rolls back a critical action where atomicity is required.
20. Archive outage leaves durable pending archive work and does not undo a valid committed action.
21. State transitions and evidence remain attributable and role-controlled.
22. Concurrent duplicate submissions cannot create duplicate business effects.

## 12. Open detailed-design items

- Exact operation envelope, identifiers and uniqueness scope.
- IndexedDB queue schema and durable-write guarantees.
- Dependency representation, cycle detection and safe independent-branch scheduling.
- State transition table with precise API response codes and retryability.
- Error taxonomy, backoff/jitter, retry limits and quarantine thresholds.
- Queue capacity, backpressure, batching, fairness and priority aging.
- Session expiry and user re-authentication behavior while queued.
- Offline price/catalog version policy and stale-data handling.
- Local payload protection, device storage and privacy controls.
- Queue expiry, unresolved-operation retention and legal holds.
- Conflict case assignment, permissions, evidence access and escalation.
- Customer/receipt handling for accepted, rejected and unresolved offline sales.
- Monitoring thresholds, notification channels and dashboard refresh.
- Payment provider reconciliation and webhook correlation.
- Recovery/export process for lost or damaged devices.
- API contract and OpenAPI schema consolidation.

## 13. Scope boundary

DEC-030 approves the lifecycle and transition principles only. It does not approve new manager overrides, exception delegations, retention periods, retry numeric settings, local encryption/key custody settings, implementation, production migrations, external provider configuration or deployment. These require detailed design and, where sensitive, separate owner approval.

## DEC-035 — Failure, cancellation and recovery rules

- A prerequisite in a failed/rejected state does not automatically cancel or delete dependent operations. Dependents remain blocked pending correction, investigation or explicit cancellation.
- A corrected prerequisite is represented by a new linked operation; it does not overwrite the original operation.
- Acceptance of the corrected prerequisite is necessary but not sufficient to release dependents. Each dependent is revalidated before transition to a processable state.
- Cancellation is an explicit, permission-checked and auditable lifecycle action. It preserves the original operation and evidence.
- The submitted dependency declaration is immutable during ordinary synchronization. A valid correction is separately recorded and checked.
- Exact mapping to the existing synchronization states, including whether cancellation needs a dedicated terminal state or linked resolution outcome, remains open.

## DEC-036 — Cancellation and accepted-operation handling

- A cancellation request may be considered only for an eligible operation not yet accepted by the server.
- For an unknown outcome, perform a durable server lookup using the original stable operation identity before deciding whether cancellation is possible.
- Accepted is a terminal outcome for that operation identity. Do not erase or rewrite the accepted operation; use a linked domain correction workflow.
- Cancellation does not automatically cancel dependent operations. Preserve them for independent review and resolution.
- Exact state/event representation and operation-specific eligibility remain open.


## DEC-037 — Cancellation eligibility constraints

The owner approved the operation-specific cancellation eligibility direction in [Document 30](30-operation-specific-cancellation-eligibility-matrix.md). The future state machine must distinguish eligible unaccepted cancellation, rejected/ineligible cancellation, unresolved outcome requiring durable lookup, and accepted operations requiring linked domain correction. Cancellation must not cascade to dependents. Payment/refund operations require authoritative provider-state handling. Exact state and event names remain open.
