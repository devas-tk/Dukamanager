# DEC-062 — Categories eligible for business-wide acknowledgement

**Status:** Approved by the owner on 12 December 2026.

## Decision

Business-wide acknowledgement is limited to designated important operational notifications. Routine and informational notifications do not require business acknowledgement.

The initial eligible categories are:

1. **Critical inventory issues** requiring management attention.
2. **Significant synchronization failures** that affect business operations.
3. **Important unresolved cancellation or approval requests.**
4. **Security incidents** requiring owner attention.

## Category safeguards

- A notification is eligible only when its category and severity meet an explicitly defined rule; ordinary inventory warnings, routine sync retries and routine approval updates are not automatically elevated.
- Security incidents are routed only to currently authorized recipients under the security incident workflow. Their acknowledgement does not disclose restricted security details to unauthorized users.
- Cancellation and approval acknowledgement records awareness only. It does not approve, reject, withdraw, expire, reassign or execute cancellation, nor does it change the underlying request.
- Inventory acknowledgement does not adjust stock, authorize a write-off, approve a supplier return or change inventory eligibility.
- Synchronization acknowledgement does not retry, accept, reject, cancel or resolve queued operations.
- Acknowledgement never substitutes for a required approval, investigation, remediation or other business action.
- Acknowledgement does not suppress mandatory delivery, reminders, escalation or security controls unless a separate approved policy explicitly defines that effect.
- Every acknowledgement is attributable, timestamped, scoped and auditable. Current authorization is rechecked by the server at action time.
- Personal read state remains separate and independent under DEC-061.

## Excluded categories

The following do not require business-wide acknowledgement by default:
- Routine low-stock warnings.
- Ordinary reminders.
- Informational notifications.
- Routine synchronization progress or transient retry notices.
- General status updates that do not require management attention.

A future category may be added only through a separately documented and approved decision.

## Open design details

- Exact severity thresholds and classification rules for each eligible category.
- Which role may acknowledge each category, subject to separate permission approval.
- Business-wide versus shop-specific acknowledgement scope.
- Required acknowledgement evidence and any reason/comment rules.
- Reminder and escalation behaviour after acknowledgement, without implying remediation.
- Duplicate, grouped and recurring event handling.
- API/state contracts, UI, audit retention and acceptance tests.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, permission changes, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
