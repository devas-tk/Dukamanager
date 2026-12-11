# Role-Specific Owner-Unavailability Visibility Matrix

**Decision:** DEC-049  
**Status:** Approved  
**Approval date:** 12 December 2026  
**Scope:** Exact information classes shown to owners, managers and cashiers  
**Implementation status:** Design only; implementation is not authorized.

## 1. Approved starting visibility matrix

| Information class | Owner | Manager | Cashier |
|---|---|---|---|
| Owner availability status | Full status within authorized business scope | Operational status only, where needed for pending approvals | Only that an owner-only approval is pending, where needed to understand workflow |
| Declaration start/end | Full declaration details | Only if operationally necessary; no general access to personal schedule | Hidden |
| Personal reason for unavailability | Declaration detail accessible to the owner under applicable controls | Hidden | Hidden |
| Account-security/access problems | Only through the specifically authorized security workflow; not unrestricted on the general availability screen | Hidden by default; access only through a separately authorized security workflow | Hidden |
| Declaration history | Relevant full history within authorized scope | Relevant workflow history only, where needed for assigned duties | Hidden |
| Approval authority | Existing owner authority only | Existing manager permissions; cannot satisfy owner-only approval | No approval authority |

This matrix is a starting policy for the owner-unavailability feature. It does not override other security, privacy, legal or business-scope controls.

## 2. Field-level enforcement

- The server must construct role-specific response models. It is insufficient to send all fields to the browser and hide them with frontend presentation logic.
- Every request must enforce current identity, permission and business/shop scope.
- Notification previews and ordinary operational screens must contain only the minimum operational status required.
- Sensitive account-security information is not automatically visible merely because a person is an owner. Access must occur through a specifically authorized security workflow with its own audit and access controls.
- Managers may receive only the minimum operational details needed for their assigned workflow; access to declaration start/end is not a general manager entitlement.
- Cashiers receive no declaration schedule, reason or history.
- Authorization must be rechecked when a linked notification or request view is opened and whenever a protected operation is requested.
- Visibility must never grant approval, delegation, reassignment, cancellation or exception authority.

## 3. Examples

- Manager view: “Owner-only approval pending.” Where required for a manager's assigned work, the view may indicate that the request remains pending and cannot be actioned by that manager.
- Cashier view: “This operation is awaiting owner approval.” No declaration dates or reasons are exposed.
- Owner view: declaration status, selected duration and relevant declaration history within authorized scope.
- Account-security detail: accessible only through the separately authorized security workflow, not the general availability panel.

## 4. Open implementation-design details

- Exact permission keys and response DTO/field names.
- Multi-owner and business ownership scope.
- Which manager workflow duties justify seeing a scheduled end time.
- Detailed history-event filtering and audit rules for protected views/exports.
- Notification preview wording, API contracts and error behavior.
- Security/privacy review of the field-level model.

## 5. Planned acceptance tests

Tests must verify each matrix cell; role-specific server response filtering; no unauthorized sensitive fields in network responses; manager access limited to operational necessity; cashier access limited to pending owner-only status; security details restricted to the separate authorized workflow; denial after permission/scope revocation; authorization re-check on linked views; audit of protected views; and proof that visibility never changes approval authority. Tests are planned, not executed.

## 6. Authorization boundary

DEC-049 approves this visibility matrix as the starting policy only. It does not authorize implementation, production migrations, permission changes, security-workflow implementation, external notification providers, live notification delivery, deployment or live data changes.


## DEC-050 — Owner-controlled expected return time

The matrix is refined by DEC-050: the owner may enable sharing of the scheduled return time with authorized managers in scope. When disabled, managers receive operational status only. Cashiers never receive the time. This is a disclosure preference, not a permission or delegation change. See document 43.


## DEC-051 — Default for expected-return-time disclosure

The owner-controlled manager disclosure described in DEC-050 is disabled by default for every new declaration. Only explicit per-declaration owner opt-in enables manager visibility; cashiers never receive the time. See document 44.


## DEC-052 — Manager audience control

Expected-return-time sharing remains off by default. If the owner enables it, the owner chooses all currently authorized managers in scope or selected eligible managers. The selected audience never includes cashiers and does not alter permissions or approval authority. See document 45.


## DEC-053 — Eligibility changes

Selected-manager disclosure is revoked immediately on loss of current role, permission, account eligibility or scope. The owner is notified; another manager is not automatically added. Restored eligibility alone does not restore disclosure. See document 46.


## DEC-054 — Backup-manager restriction

The initial release has no backup-manager nomination or automatic substitution. Only the owner may manually update the audience after a selected manager becomes ineligible. See document 47.
