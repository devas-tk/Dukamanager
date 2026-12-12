# DEC-064 — Notification severity classification and reclassification authority

**Status:** APPROVED by the owner on 12 December 2026 as part of the consolidated implementation-readiness authorization.

## Recommendation

Adopt a controlled hybrid authority model:

1. **System classification:** The application assigns the initial severity using documented, versioned rules and recorded evidence for the notification category.
2. **Cashier/staff:** May report a suspected misclassification and provide context. They cannot directly change severity.
3. **Manager:** May request a classification review and propose a correction for ordinary operational notifications within their authorized business/shop scope. A proposal does not change severity.
4. **Owner:** May authorize exceptional reclassification of ordinary business notifications, with a recorded reason and preserved original classification.
5. **Security notifications:** Follow a restricted security-review workflow. Ordinary business-role permissions cannot lower, suppress or override a security severity. Any permitted correction requires the specifically authorized security process and retained evidence.

## Mandatory safeguards

- Severity changes are separate, attributable events; preserve the original classification, rule version, evidence, actor, reason, approver and timestamps.
- A reclassification cannot erase the notification or its acknowledgement/read history.
- A lower severity must never be used to avoid required routing, escalation, acknowledgement or review.
- Critical notifications remain critical while a review is pending; a proposal alone has no effect.
- Authorization and business/shop scope are rechecked when a review is submitted and immediately before an authorized change is committed.
- Classification, delivery, personal read state, business acknowledgement and underlying business-operation state remain separate.
- The application must fail safely if required review/audit evidence cannot be persisted.

## Why this is recommended

System rules provide consistency; staff can flag real-world context; managers can help correct ordinary operational mistakes; owner control protects financial and business oversight; and a separate security workflow prevents ordinary business roles from weakening security alerts.

## Still open

- Exact notification-category criteria, thresholds, evidence and rule-version lifecycle.
- Which ordinary categories managers may propose for correction.
- Whether any category permits owner-authorized lowering, and the required evidence.
- Restricted security-review roles and escalation path.
- Review states, API/events, concurrency behavior, UI and acceptance tests.

## Scope boundary

This approval establishes the authority model. Detailed category rules, review APIs/events, acceptance tests and any permission changes require feature-level design and implementation within a separately planned milestone. It does not authorize production migrations, security-policy exceptions, external notification providers, live delivery or deployment.
