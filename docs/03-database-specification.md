# 03 — Database Specification

## Conventions
- UUID primary keys.
- UTC `TIMESTAMPTZ` timestamps.
- Monetary and measured values use suitable fixed precision such as `NUMERIC(19,4)`.
- Foreign keys and unique constraints enforce durable invariants.
- Business-owned records include `business_id`; shop-specific records include `shop_location_id` for future expansion.

## Core entities
### Business and identity
`businesses`, `shop_locations`, `business_settings`, `users`, `roles`, `permissions`, `user_roles`, `role_permissions`, `user_sessions`.

### Catalog and inventory
`categories`, `units_of_measure`, `products`, `product_images`, `inventory_balances`, `inventory_movements`, `inventory_adjustments`.

### Suppliers and purchasing
`suppliers`, `purchase_orders`, `purchase_order_items`, `goods_receipts`, `goods_receipt_items`, `supplier_payments`.

### Sales and payments
`sales`, `sales_items`, `sale_payments`, `customers`, `sales_returns`, `sales_return_items`, `payment_provider_events`.

### Finance and operations
`expense_categories`, `expenses`, `cash_accounts`, `financial_transactions`, `cashier_shifts`, `cashier_shift_movements`.

### Offline, tax and audit
`pos_devices`, `offline_sync_records`, `receipt_sequences`, `tax_submissions`, `audit_logs`, `notifications`.

## Important fields and invariants
- `inventory_balances`: business, shop, product, quantity, average unit cost, version; unique per business/shop/product.
- `inventory_movements`: movement type, quantity delta, unit-cost snapshot, source document, actor and timestamp.
- `sales`: status, payment status, totals, tax snapshot, provisional offline ID, official receipt number and timestamps.
- `sales_items`: product description/SKU snapshot, quantity, unit price, discount/tax snapshot, unit cost snapshot and line totals.
- `sale_payments`: method, amount, status, provider, provider transaction reference, idempotency key and confirmation timestamp.
- `payment_provider_events`: provider event ID, signature/verification outcome, payload digest, processing status; unique provider event identifier.
- `receipt_sequences`: business-scoped sequence state; allocate atomically. Never recycle issued numbers.
- `offline_sync_records`: device, client transaction ID, payload hash, received time, processing status and conflict details; unique device/client transaction key.
- `sales_returns` and `sales_return_items`: original sale/line references, inspection outcome, accepted quantity, condition, refund amount and stock disposition.
- `cashier_shifts`: cashier, opening float, opened/closed timestamps, expected close, counted close, variance and review state.
- `tax_submissions`: document reference, provider/KRA route, submission state, provider reference, retry count, last error and timestamps.

## Constraints
- Unique SKU/barcode within a business where present.
- One inventory balance per business/shop/product.
- Quantities and monetary values must satisfy domain-specific nonnegative checks.
- No negative available stock at launch.
- Completed sales must be fully paid by confirmed payment records.
- Unique idempotency keys for offline transaction replay and provider event processing.
- Official receipt number unique within its issuing business/series and never reused.
- No hard deletion of completed sales, issued receipts, payments or stock movements.
- All stock changes must reference an auditable movement.
- Return quantities cannot exceed eligible sold quantities, accounting for prior accepted returns.

## Transaction boundaries
- Goods receipt acceptance, inventory movement and weighted-average recalculation are atomic.
- Sale completion, stock decrement, payment-state validation and official receipt allocation are atomic where applicable.
- Refund approval, refund record and stock disposition are coordinated with explicit state transitions.
- Offline replay is idempotent and stores the original result.
- Cashier shift close calculates expected cash from recorded movements and stores the counted amount separately.

## Financial reporting
Revenue, payment receipts, purchases, COGS and operating expenses are separate facts. COGS derives from immutable sale-line cost snapshots. Do not calculate profit by subtracting all purchases from sales.
