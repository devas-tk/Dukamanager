# Cancellation Request Withdrawal and Expiry

**Decision:** DEC-039  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Lifecycle of cancellation requests under the DEC-038 workflow  
**Implementation status:** Design only; implementation is not authorized.

## 1. Purpose

Define how a cancellation request may be withdrawn or expire without accidentally changing the underlying business operation.

A cancellation request is a separate workflow record. Its withdrawal or expiry does not cancel, reverse, delete or otherwise alter the underlying operation.

## 2. Approved policy

1. **Withdrawal before final execution:** A cancellation request may be withdrawn before cancellation is finally executed, subject to authorization and the request's current state.
2. **No withdrawal after execution:** Once cancellation has been durably recorded, the request cannot be withdrawn to restore the operation. Any required correction must use a separate linked business workflow.
3. **Expiry of stale requests:** Cancellation requests may expire after a configurable period when no final execution has occurred. The period must be configurable through an appropriately authorized administrative policy.
4. **No automatic operation cancellation:** Expiry or withdrawal closes only the request workflow. It never automatically cancels the underlying operation or releases dependent operations.
5. **Fresh request required:** If cancellation is still needed after withdrawal or expiry, submit a new request and repeat current status, eligibility, dependency and authorization checks.
6. **Preserve history:** Retain the original request, requester, reason, approval/review history, withdrawal or expiry event, actor or system process, timestamps and outcome under the applicable retention and access controls.
7. **Race-safe finalization:** Withdrawal, expiry and final cancellation execution must be concurrency-safe. Only one valid terminal outcome may win. If cancellation has already committed, a late withdrawal/expiry must not undo it. If withdrawal/expiry commits first, the old request cannot later execute.
8. **No stale approval reuse:** A new request must not inherit an earlier approval. All checks and approvals must be made against the new request and current operation state.

## 3. Authorization and automation

- Withdrawal is permission-checked against the requester's authority and the request's current state.
- Automated expiry may close an eligible stale request but must not perform a business cancellation.
- Expiry processing must be idempotent, auditable and safe to retry.
- Existing owner, manager and cashier boundaries remain unchanged. This decision grants no new permission or delegation.
- Exact permission keys, authorized withdrawal roles, expiry thresholds and any exception policy remain open for detailed design.

## 4. Conceptual request outcomes

The future API and user interface should distinguish:
- open or awaiting review/approval;
- withdrawn before execution;
- expired before execution;
- cancellation executed;
- rejected or otherwise closed.

These are conceptual outcomes, not final enum values, database columns or API response names.

## 5. Required acceptance tests

1. An authorized withdrawal before execution closes only the request.
2. An unauthorized withdrawal is rejected and audited.
3. Expiry closes only the request and never cancels the underlying operation.
4. A new request after withdrawal/expiry receives a new identity and fresh checks/approvals.
5. A previous approval cannot be reused by a new request.
6. A request cannot be withdrawn after cancellation execution has durably committed.
7. Concurrent withdrawal, expiry and execution produce one durable terminal outcome without duplicate effects.
8. Retried expiry processing is idempotent.
9. Original request and approval history remain preserved after withdrawal or expiry.
10. Dependent operations remain preserved and are not automatically released or cancelled by request withdrawal/expiry.
11. Required audit persistence failure prevents the relevant state transition from committing where audit and workflow state share a transaction.

## 6. Open details

Further design is required for:
- default expiry period and configurable range;
- who may configure expiry policy;
- which roles may withdraw each request category;
- notification and escalation before/after expiry;
- treatment of requests already awaiting external provider status;
- exact state/event names, API contracts and concurrency implementation;
- retention, archival and privacy requirements.

No numeric expiry duration or new role permission is approved by this decision.

## 7. Authorization boundary

DEC-039 approves request withdrawal and expiry policy direction only. It does not authorize application implementation, production database migrations, production integrations, deployment or live data changes.


## DEC-040 — Expiry and withdrawal notifications

The owner approved notifications for withdrawal, expiry and approaching expiry, plus pending reminders, under [Document 33](33-cancellation-workflow-notifications-and-reminders.md). Notifications do not alter request state, extend expiry deadlines or change the underlying operation. Reminders stop when the request is withdrawn, expires or otherwise reaches a terminal outcome.
