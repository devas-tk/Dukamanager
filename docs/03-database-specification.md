# 03 — Database Specification

## Conventions
- UUID primary keys.
- UTC `TIMESTAMPTZ` timestamps.
- Monetary and measured values use suitable fixed precision such as `NUMERIC(19,4)`.
- Foreign keys and unique constraints enforce durable invariants.
- Business-owned records include `business_id`; shop-specific records include `shop_location_id` for future expansion.
- Never use floating-point types for money or inventory valuation.

## Core entities

### Business and identity
`businesses`, `shop_locations`, `business_settings`, `users`, `roles`, `permissions`, `user_roles`, `role_permissions`, `user_sessions`.

### Catalog and inventory
`categories`, `units_of_measure`, `products`, `product_price_versions`, `promotions`, `promotion_products`, `product_unit_conversions`, `product_images`, `product_batches`, `inventory_balances`, `inventory_batch_balances`, `inventory_movements`, `inventory_adjustments`, `stocktakes`, `stocktake_items`.

### Suppliers and purchasing
`suppliers`, `purchase_orders`, `purchase_order_items`, `goods_receipts`, `goods_receipt_items`, `landed_cost_allocations`, `supplier_invoices` (or invoice metadata linked to receipts), `supplier_payments`.

### Sales and payments
`sales`, `sale_items`, `sale_payments`, `customers`, `sales_returns`, `sales_return_items`, `payment_provider_events`, `receipt_sequences`.

### Finance and operations
`expense_categories`, `expenses`, `cash_accounts`, `financial_transactions`, `cashier_shifts`, `cashier_shift_movements`.

### Offline, tax and audit
`pos_devices`, `offline_sync_records`, `tax_submissions`, `audit_logs`, `notifications`.

## Important fields and invariants
- `inventory_balances`: one business/shop/product valuation pool with total quantity, inventory value and moving-average unit cost; no batch dimension.
- `inventory_batch_balances`: optional quantity-only business/shop/product/batch traceability balances; no independent batch valuation. Batch quantities plus explicitly unbatched quantity reconcile to total product/location stock.
- `product_price_versions`: immutable, effective-dated normal selling-price history, including scheduled changes, actor and reason.
- `inventory_movements`: movement type, quantity delta, unit-cost snapshot, source document, actor and timestamp.
- `products`: base inventory unit, reorder threshold, optional batch/expiry tracking policy; current normal price is resolved from effective price history rather than a mutable product price field.
- `product_unit_conversions`: product, source unit, base unit, conversion factor, effective/version metadata; historical sale/purchase lines retain the conversion snapshot used.
- `product_batches`: product, location, batch/lot number, optional expiry date and disposition; batch tracking is enabled only for selected products.
- `goods_receipt_items`: immutable supplier unit-price, discount, accepted quantity, eligible landed-cost and final accepted-cost snapshots.
- `sale_items`: immutable normal price version, promotion/discount/tax and product/location cost snapshots.
- `stocktakes` / `stocktake_items`: count session, assigned counter, system quantity snapshot, physical count, variance, reason and approval status.
- `landed_cost_allocations`: source receipt/cost, eligible cost category, allocation basis, allocated amount and rounding/remainder record.
- `sales`: status, payment status, totals, tax snapshot, provisional offline ID, official receipt number and timestamps.
- `sales_items`: product description/SKU snapshot, quantity and unit snapshot, unit price, proportional discount allocation, tax snapshot, unit cost snapshot and line totals.
- `sale_payments`: method, amount, status, provider, provider transaction reference, idempotency key and confirmation timestamp.
- `payment_provider_events`: provider event ID, verification outcome, payload digest, processing status; unique provider event identifier.
- `receipt_sequences`: business-scoped sequence state; allocate atomically. Never recycle issued numbers.
- `offline_sync_records`: device, client transaction ID, payload hash, received time, processing status and conflict details; unique device/client transaction key.
- `sales_returns` and `sales_return_items`: original sale/line references, inspection outcome, accepted quantity, condition, refund amount and stock disposition.
- `cashier_shifts`: cashier, opening float, opened/closed timestamps, expected close, counted close, variance and review state.
- `tax_submissions`: document reference, provider/KRA route, submission state, provider reference, retry count, last error and timestamps.

## Constraints
- Unique SKU/barcode within a business where present.
- One inventory valuation balance per business/shop/product; optional separate quantity-only batch balances reconcile to that pool.
- No negative available stock at launch.
- Quantities and monetary values satisfy domain-specific checks.
- Unit conversion factors must be positive; conversion history is retained.
- Unique provider event and offline idempotency identifiers within their provider/device/business scopes.
- Official receipt number unique within its issuing business/series and never reused.
- Completed sales must be fully paid by confirmed payment records.
- No hard deletion of completed sales, issued receipts, payments or stock movements.
- All stock changes reference an auditable movement.
- Return quantities cannot exceed eligible sold quantities, accounting for prior accepted returns.

## Transaction boundaries
- Goods receipt acceptance, landed-cost allocation, inventory movement and weighted-average recalculation are atomic.
- Sale completion, stock decrement, payment-state validation and official receipt allocation are atomic where applicable.
- Refund approval, refund record and stock disposition use explicit state transitions and linked source-linked financial activity records; these are not double-entry journal entries in Phase 1.
- Offline replay is idempotent and stores the original result.
- Stocktake adjustment posts only after approval and creates a movement; it does not overwrite the count history.
- Cashier shift close calculates expected cash from recorded movements and stores the counted amount separately.

## Financial reporting
Revenue, payment receipts, purchases, COGS and operating expenses are separate facts. COGS derives from immutable sale-line cost snapshots. Do not calculate profit by subtracting all purchases from sales.

## Physical design items for implementation planning
Define exact columns, keys, indexes, delete behavior, batch depletion policy, effective-dated price constraints, unit conversion versioning, landed-cost rounding/remainder rules, discount/tax rounding order, supplier invoice representation and retention constraints before migrations. Product and workflow directions have been reviewed; these are detailed engineering decisions.
