# Cancellation Request and Approval Workflow

**Decision:** DEC-038  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Dukamanager cancellation requests for offline operations and related business workflows  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define the controlled workflow from a user's cancellation request through eligibility checks, dependency-impact review, authorization and final recording.

A cancellation request is not a cancellation. No operation changes to a cancelled outcome and no business effect is reversed merely because a request was submitted.

## 2. Approved workflow

1. **Submit request.** An authenticated user requests cancellation of an identified operation and provides a reason. The original operation identity and submitted evidence remain unchanged.
2. **Check current status.** The system checks the authoritative server outcome using the original stable operation identity. If the submission outcome is unknown, it must resolve that outcome through durable server lookup before proceeding.
3. **Evaluate eligibility.** The system applies DEC-037's operation-specific eligibility rules and relevant business preconditions. Ineligible operations are not cancelled; accepted operations are directed to the appropriate linked domain correction workflow.
4. **Assess dependencies.** The system identifies affected direct and transitive dependents and presents the impact for review. Dependents are preserved; cancellation never cascades automatically.
5. **Determine authorization.** The system checks the requester's permissions and the authorization level required for this operation and its consequences. Existing owner, manager and cashier boundaries apply. This decision creates no new permission delegation.
6. **Obtain approval when required.** If the requester lacks authority to make the final decision, the request remains awaiting an authorized decision. The approver can approve or reject with an attributable decision. Elevated payment, financial, inventory-integrity, security and privacy exceptions require owner authorization unless separately and explicitly delegated.
7. **Revalidate before execution.** Immediately before recording cancellation, the system rechecks authoritative operation status, eligibility, dependencies and authorization. If relevant facts changed, it must stop and return the request for review rather than act on stale checks.
8. **Record final outcome.** Only after all required checks and approvals succeed may the system record cancellation for an eligible not-yet-accepted operation. Rejection, ineligibility, unresolved outcome or changed preconditions are recorded as non-cancellation outcomes.
9. **Preserve evidence.** Retain the original operation and payload, request reason, requester, approver and decision where applicable, dependency-impact context, timestamps, checks and final outcome under the approved retention and access controls.

## 3. Authorization boundaries

- Cashiers retain the ability to view their own operation status and provide explanations/supporting information; they cannot approve or execute conflict resolutions outside their existing permissions.
- Managers may investigate and act only within explicitly granted permissions and established business rules.
- Owners retain business-wide oversight and approval of elevated exceptions under the existing owner-authority policy.
- No role receives new authority merely through this workflow decision.
- Exact permission keys, approval thresholds, separation-of-duties rules and operation-specific approver mapping remain open for detailed design.

## 4. Workflow invariants

- A request never changes the operation's accepted business state.
- Unknown outcomes are resolved before a cancellation decision.
- Accepted operations are immutable and require linked domain correction workflows.
- Cancellation does not cascade to dependents.
- Authorization, idempotency, transaction integrity and required audit persistence apply to every final decision.
- A repeated request or interrupted response must not create duplicate cancellation or business effects; return the durable prior outcome where the same request identity is retried.
- A failed eligibility, authorization or audit check cannot be bypassed by the requester or approver.

## 5. Conceptual request outcomes

The future API and user interface should communicate distinct outcomes, including:
- awaiting checks or review;
- awaiting authorized approval;
- approved and cancellation recorded;
- rejected by an authorized reviewer;
- ineligible for cancellation;
- unresolved server/provider outcome;
- operation already accepted and requiring a linked correction workflow;
- re-review required because relevant facts changed.

These are conceptual workflow outcomes, not final enum values, database columns or API response names.

## 6. Required acceptance tests

1. Submitting a request alone never cancels an operation.
2. An unknown operation outcome triggers durable server lookup before eligibility is decided.
3. Ineligible and already-accepted operations cannot be cancelled through this workflow.
4. Dependency impact is identified and shown; dependents are never automatically cancelled.
5. A user without sufficient permission cannot approve or execute the cancellation.
6. Requests requiring elevated approval remain pending until an authorized decision is recorded.
7. Elevated financial, payment, inventory-integrity, security and privacy exceptions enforce owner authorization unless separately delegated.
8. Eligibility, operation status, dependencies and permissions are revalidated immediately before execution.
9. Changed facts return the request for review and do not permit stale approval to execute.
10. Request, approval, rejection and final execution are attributable and auditable.
11. Repeated or interrupted requests do not create duplicate cancellation or business effects.
12. Required audit persistence failure prevents the final cancellation action from committing where audit and action share a transaction.
13. Original operation payload, digest, dependency declarations and evidence remain preserved.

## 7. Open details

Further design is required for:
- exact permission keys and approver mapping per operation subtype;
- whether requester and approver must always be different for specified categories;
- approval thresholds and separation-of-duties rules;
- request expiry, withdrawal and reassignment;
- precise state/event names, API contracts and UI behavior;
- evidence fields, retention and escalation timing.

These details are not approved by implication and must be resolved before implementation.

## 8. Authorization boundary

DEC-038 approves the cancellation request and approval workflow architecture only. It does not authorize application implementation, production database migrations, production integrations, deployment or live data changes.


## DEC-039 — Withdrawal and expiry of requests

The owner approved the request withdrawal/expiry policy in [Document 32](32-cancellation-request-withdrawal-and-expiry.md). A request may be withdrawn before final execution subject to authorization and current state, or expire after an authorized configurable period. Neither withdrawal nor expiry cancels the underlying operation or automatically changes dependent operations. A new request requires fresh checks and approvals. Preserve request history and ensure concurrency-safe terminal outcomes.


## DEC-040 — Workflow notifications

The owner approved lifecycle notifications and reminders under [Document 33](33-cancellation-workflow-notifications-and-reminders.md). Notify relevant authorized users about submission, required approval, pending reminders, approval/rejection, withdrawal, expiry and approaching expiry. Notifications are informational only; they cannot perform workflow decisions. Recipient authorization, privacy minimization, duplicate suppression and safe delivery retries are required.
