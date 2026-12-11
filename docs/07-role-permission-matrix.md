# Role and Permission Matrix

**Status:** Owner-reviewed role baseline; detailed limits remain configurable.
**Scope:** Single-location launch; roles are scoped to a business.

## 1. Authorization principles

- Deny access by default. Every protected API operation requires an explicit permission.
- Enforce authorization in the API, not only in the user interface.
- Resolve the user's business scope on the server; never trust a client-supplied business identifier as proof of access.
- Record high-risk actions in the append-only audit log.
- Do not allow a cashier or manager to manually mark an M-Pesa transaction as provider-confirmed.
- Separate permission to perform an action from permission to approve or reverse it.

## 2. Role summary

| Capability | Owner | Manager | Cashier / Staff |
|---|---:|---:|---:|
| View operational dashboard | Yes | Yes | Limited |
| Manage business settings and integrations | Yes | No | No |
| Create cashier/staff accounts | Yes | Yes | No |
| Assign or change owner role | Yes, subject to ownership safeguards | No | No |
| Manage products and categories | Yes | Yes | View |
| Receive stock | Yes | Yes | If granted |
| Approve stock adjustments | Yes | Yes, audited | No |
| Inspect expired batches and record inspection | Yes | Yes, audited | No |
| Propose/dispatch supplier returns for expired stock | Yes | Yes, permission-controlled and audited | No |
| Approve expired-stock write-offs | Yes | No by default; owner may explicitly delegate | No |
| Manage suppliers and purchases | Yes | Yes | No |
| Process POS sales and cash payments | Yes | Yes | Yes |
| View business-wide financial reports | Yes | Yes | Own shift / permitted views |
| Approve refunds | Yes | Yes, audited | No |
| Process returns | Yes | Yes | Within configured limits |
| Open and close own cashier shift | Yes | Yes | Yes |
| Review shift discrepancies | Yes | Yes | No |
| View audit history | Yes | Limited | No |
| Configure payment / tax integrations | Yes | No | No |

## 3. Suggested permission keys

Use stable machine-readable keys, grouped by module:

- `dashboard.read`
- `users.read`, `users.create`, `users.update`, `users.assign_roles`, `users.deactivate`
- `roles.read`, `roles.manage`
- `products.read`, `products.create`, `products.update`, `products.archive`
- `inventory.read`, `inventory.receive`, `inventory.adjust`, `inventory.approve_adjustment`
- `inventory.expired_stock.inspect`, `inventory.expired_stock.supplier_return.propose`, `inventory.expired_stock.supplier_return.dispatch`, `inventory.expired_stock.write_off.approve`
- `suppliers.read`, `suppliers.manage`
- `purchases.read`, `purchases.create`, `purchases.approve`
- `sales.read`, `sales.create`, `sales.void`
- `payments.read`, `payments.record_cash`, `payments.reconcile`
- `returns.create`, `returns.approve`, `refunds.approve`
- `expenses.read`, `expenses.create`, `expenses.approve`
- `reports.read`, `reports.export`
- `shifts.open`, `shifts.close`, `shifts.review`
- `tax.read`, `tax.submit`, `tax.configure`
- `settings.read`, `settings.manage`
- `audit.read`

## 4. High-risk controls and approved manager authority

The owner approved that managers may:
- Create cashier/staff accounts (not grant or transfer the owner role).
- Approve refunds.
- Approve stock adjustments.
- View business-wide financial reports.

These manager actions must be permission-checked and audited. Owner-configured thresholds and limits should govern exceptional refunds, adjustments and discounts. The exact monetary/quantity thresholds remain a configuration decision to settle before implementation.

For DEC-015 expired-stock handling, managers may inspect batches. Supplier-return proposal and dispatch permissions are separately checked and audited. Write-off approval is owner-only by default because it irreversibly reduces inventory value; the owner may explicitly delegate the dedicated `inventory.expired_stock.write_off.approve` permission after setting a control policy. Never infer write-off approval from the general `inventory.approve_adjustment` permission.

Additional controls:
1. Only an authorized owner may grant the owner role or change business ownership.
2. Role changes, user deactivation, stock adjustments, expired-stock inspections/dispositions, sale voids, refunds, expense approvals, and settings changes must be audited.
3. A completed sale is not deleted. Corrections use a controlled return, refund, or reversal workflow.
4. Cashier permissions must not bypass payment verification or stock-integrity rules.
5. The initial release uses fixed built-in role bundles; custom roles can follow after the permission model is tested.

## 5. Review record

The owner approved the four manager permissions listed above during the architecture review on 11 December 2026. Final overall architecture sign-off remains pending.

## Offline conflict investigation and resolution (DEC-024)

The approved role direction for offline conflicts is:
- **Cashier:** may view status of their own submitted operations and provide explanations/supporting information; cannot approve or execute conflict resolutions.
- **Manager:** may investigate ordinary operational conflicts and resolve/propose resolutions only within explicitly granted permissions and established business rules.
- **Owner:** may review all business cases, approve elevated resolutions and authorize exceptional recovery actions.
- **System:** may classify, retry and preserve evidence automatically, but cannot bypass human approval or financial/security controls.

Elevated financial, payment-verification, inventory-integrity, security or privacy exceptions require owner authorization unless a separate explicit delegation policy is approved. Exact permission keys, thresholds, assignment/escalation, separation-of-duties and evidence requirements remain detailed-design items. This section records the role direction; it does not grant unrestricted manager override authority.

## Evidence and accountability for offline conflicts (DEC-025)

Every investigated offline conflict must have a proportionate evidence record: original operation/device identifiers, original submitted transaction and payload hash, server conflict/rejection reason, relevant authoritative business records, investigator explanation and proposal, required approver identity/decision, timestamps and final outcome. Cashiers may supply explanations/supporting information for their own operations; this does not grant approval authority. Managers and owners act within the authority defined in DEC-024 and explicitly granted permissions. Evidence access must be role-controlled and limited to what is needed; unnecessary customer/payment details must be masked or excluded. Exact permission keys and evidence-field visibility remain open. This decision does not expand manager override authority or authorize implementation.
