# Role and Permission Matrix

**Status:** Proposed baseline — owner review required  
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
| Manage business settings | Yes | No | No |
| Manage users and role assignments | Yes | Limited, if delegated | No |
| Manage products and categories | Yes | Yes | View |
| Receive and adjust stock | Yes | Yes | Only if granted |
| Create and manage suppliers / purchases | Yes | Yes | No |
| Process POS sales and cash payments | Yes | Yes | Yes |
| View all sales and reports | Yes | Yes | Own shift / permitted views |
| Record expenses | Yes | Yes | No, unless delegated |
| Process returns | Yes | Yes | Only within configured limits |
| Approve exceptional adjustments | Yes | Delegated limits | No |
| Open and close own cashier shift | Yes | Yes | Yes |
| View audit history | Yes | Limited | No |
| Configure payment / tax integrations | Yes | No | No |

## 3. Suggested permission keys

Use stable machine-readable keys, grouped by module:

- `dashboard.read`
- `users.read`, `users.create`, `users.update`, `users.assign_roles`, `users.deactivate`
- `roles.read`, `roles.manage`
- `products.read`, `products.create`, `products.update`, `products.archive`
- `inventory.read`, `inventory.receive`, `inventory.adjust`, `inventory.approve_adjustment`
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

## 4. High-risk controls

1. Only an authorized owner may grant the owner role or change business ownership.
2. Role changes, user deactivation, stock adjustments, sale voids, refunds, expense approvals, and settings changes must be audited.
3. A completed sale is not deleted. Corrections use a controlled void, return, or reversal workflow.
4. Cashier permissions should be configurable by the owner, but must not bypass payment verification or stock-integrity rules.
5. The initial release should use fixed built-in role bundles. Fine-grained custom roles can follow after the permission model is tested.

## 5. Decisions requiring owner approval

Confirm whether managers may create users, approve refunds, approve stock adjustments, and view business-wide financial reports. Until confirmed, apply the more restrictive permission.
