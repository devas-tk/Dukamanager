# DEC-063 — Four-level notification severity classification

**Status:** Approved by the owner on 12 December 2026.

## Decision

Use four notification severity levels:

1. **Informational** — communicates routine status; no immediate action is required.
2. **Warning** — indicates a condition that may need attention.
3. **High** — indicates a material operational issue requiring management attention.
4. **Critical** — indicates an urgent issue requiring immediate priority and, where applicable, owner or security attention.

## Classification principles

- Severity is assigned by defined, documented system rules based on notification category and evidence, not arbitrary user selection.
- Each eligible notification category must have explicit classification criteria and examples.
- Critical notifications receive immediate priority under the applicable delivery and escalation policy.
- High and critical notifications may qualify for business-wide acknowledgement only where the category and severity rules approved under DEC-062 say so.
- Severity alone does not grant access, approval authority or permission to act.
- Acknowledgement records awareness only and does not resolve, remediate or execute the underlying business operation.
- Authorized personnel may review a classification where a correction workflow permits it; every change must be attributable, justified and audited.
- Severity must not be lowered merely to avoid alerts, escalation, acknowledgement or required review.
- Reclassification does not erase the original classification or notification evidence.
- Severity and notification state (delivery, personal read state, business acknowledgement and underlying business-operation state) remain distinct.

## Initial illustrative mapping

| Level | Illustrative example |
|---|---|
| Informational | Routine stock update or synchronization progress |
| Warning | Stock approaching its configured reorder threshold |
| High | Synchronization failure materially affecting sales or operations |
| Critical | Suspected unauthorized access requiring urgent security response |

These examples illustrate the levels; they do not replace the detailed category-specific rules still to be designed.

## Open design details

- Exact objective thresholds, evidence and rule versioning for each category.
- Whether and how severity may change as an incident evolves.
- Critical notification routing, recipient eligibility and delivery guarantees.
- Interaction with quiet hours and reminder/escalation schedules.
- Which High/Critical combinations qualify for business acknowledgement.
- Reclassification authority, correction workflow and audit requirements.
- API/event contracts, UI indicators, accessibility, retention and acceptance tests.

## Scope boundary

This is an architecture decision only. It does not authorize application implementation, production database migrations, permission changes, external notification integrations, live delivery or deployment. Those remain separately gated by completion and explicit owner authorization of the implementation-ready technical design.
