# Core Data Dictionary and Database Conventions

**Status:** Proposed baseline — final schema review required before migrations.

## 1. Shared conventions

| Concern | Convention |
|---|---|
| Primary keys | UUID |
| Currency | ISO currency code; launch default KES |
| Monetary values | `NUMERIC(19,4)` |
| Quantities and unit costs | `NUMERIC(19,4)`, subject to product unit rules |
| Timestamps | PostgreSQL `TIMESTAMPTZ`, stored and handled in UTC |
| Creation metadata | `created_at`, `created_by` where applicable |
| Update metadata | `updated_at`, `updated_by` where applicable |
| Business scope | `business_id` on business-owned records |
| Location scope | `shop_location_id` on location-dependent records |
| Concurrency | Version/concurrency token for balances and mutable aggregates |
| Deletion | Archive/reference where history exists; no hard-delete of posted financial or stock records |

Use explicit precision and scale in EF Core mappings. Do not use floating-point types for money.

## 2. Core entity groups

### Business and access
- `businesses`: tenant/business identity, legal/display names, status, default currency and timestamps.
- `shop_locations`: business location name, address/contact details and active status.
- `business_settings`: configurable receipt, tax, inventory, and POS settings.
- `users`: application identity and account status.
- `roles`, `permissions`, `user_roles`, `role_permissions`: business-scoped authorization assignments and grants.
- `user_sessions`: session lifecycle, rotation and revocation metadata.

### Catalog and inventory
- `categories`: business-scoped product classification.
- `units_of_measure`: controlled unit definitions and conversion metadata where supported.
- `products`: SKU/barcode, name, category, unit, selling price, reorder threshold and active status.
- `product_images`: image metadata and storage reference.
- `inventory_balances`: current quantity and moving weighted-average cost per location/product.
- `inventory_movements`: append-only receipt, sale, return, adjustment and reversal entries.
- `inventory_adjustments`: reason, requested quantity change, approval and audit references.

### Purchasing and suppliers
- `suppliers`: supplier identity and contact details.
- `purchase_orders`, `purchase_order_items`: ordered goods and agreed costs.
- `goods_receipts`, `goods_receipt_items`: actual accepted quantities and cost components.
- `supplier_payments`: supplier settlement records and references.

### Sales, payments and returns
- `customers`: optional customer profile; customer credit is disabled at launch.
- `sales`, `sale_items`: sale header and immutable item/price/cost snapshots.
- `sale_payments`: payment method, amount, status, provider reference and confirmation metadata.
- `payment_provider_events`: provider event identifiers, payload reference, verification and processing status.
- `sales_returns`, `sales_return_items`: approved returned quantities and condition/disposition.
- `receipt_sequences`: concurrency-safe number allocation by business and applicable sequence scope.

### Cash, expenses and reporting
- `cash_accounts`: controlled cash/bank/mobile-money account references.
- `financial_transactions`: posted financial ledger entries linked to source documents.
- `expense_categories`, `expenses`: operating expense classification and records.
- `cashier_shifts`: cashier, device/location, opening float, expected and counted close values.
- `cashier_shift_movements`: authorized float additions, removals and other cash movements.

### Offline, compliance and audit
- `pos_devices`: registered POS device identity and status.
- `offline_sync_records`: client operation ID, device, received time, processing status and result.
- `tax_submissions`: tax/eTIMS submission state and provider references.
- `audit_logs`: actor, action, entity, timestamp, correlation ID and safe before/after metadata.
- `notifications`: user-facing operational notification records.

## 3. Required constraints and indexes

- Unique product SKU and non-empty barcode within the agreed business scope.
- Unique inventory balance for `(business_id, shop_location_id, product_id)`.
- Non-negative inventory quantity; negative stock prohibited at launch.
- Non-negative amounts and quantities where the business meaning requires it.
- Unique provider event ID within provider/account scope.
- Unique client operation ID within device/business scope for offline idempotency.
- Unique receipt number within its business/sequence scope.
- Unique role assignment for an active user/role/business combination.
- Foreign keys must prevent cross-business references.
- Index common lookup paths: business, location, status, created time, product, sale number, provider reference and sync status.
- Indexes for pending jobs should use partial predicates where appropriate.

## 4. Historical integrity

- Posted sales, sale items, payments, stock movements, and financial transactions must not be physically deleted.
- Corrections use reversals or linked adjustment records, preserving the original record.
- Sale item cost snapshots remain unchanged when later purchases change the weighted-average cost.
- Record actor, reason and correlation identifier for sensitive changes.
- Store only the provider payload data needed for verification, reconciliation and audit; protect secrets and personal data.

## 5. Open schema decisions

Finalize landed-cost allocation, discount allocation, tax-inclusive versus tax-exclusive price representation, product batch/expiry tracking, unit conversion rules, and retention periods before production migrations.
