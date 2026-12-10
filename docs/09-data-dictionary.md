# Core Data Dictionary and Database Conventions

**Status:** Owner-reviewed logical baseline; physical schema and migration design remain to be completed.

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
- `business_settings`: configurable receipt, tax, inventory, POS, discount and approval settings.
- `users`: application identity and account status.
- `roles`, `permissions`, `user_roles`, `role_permissions`: business-scoped authorization assignments and grants.
- `user_sessions`: session lifecycle, rotation and revocation metadata.

### Catalog and inventory
- `categories`: business-scoped product classification.
- `units_of_measure`: controlled unit definitions and conversion metadata.
- `products`: SKU/barcode, name, category, base unit, reorder threshold, tracking settings and active status; current normal price is resolved from price history.
- `product_price_versions`: immutable effective-dated normal selling prices, including scheduled changes and audit reasons.
- `promotions`, `promotion_products`: separate temporary promotion definitions and eligible-product links; stacking/eligibility rules remain open.
- `product_unit_conversions`: fixed, approved conversions between a product's purchase/sale units and its base inventory unit.
- `product_batches`: optional batch/lot identifier, expiry date and product/location association where batch tracking is enabled.
- `product_images`: image metadata and storage reference.
- `inventory_balances`: total quantity, inventory value and moving weighted-average cost per product/location.
- `inventory_batch_balances`: quantity-only batch traceability balances; no independent batch valuation. Batch and explicitly unbatched quantities reconcile to the total product/location quantity.
- `inventory_movements`: append-only receipt, sale, customer-return, supplier-return, expiry-write-off, adjustment and reversal entries.
- `batch_expiry_dispositions`, `batch_expiry_disposition_actions`: inspection cases and immutable supplier-return/write-off action history for expired batches.
- `inventory_adjustments`: reason, counted quantity/difference, approval and audit references.
- Expired-stock disposition actions link the original goods receipt, batch, inspection, supplier acceptance or write-off approval, inventory movement and Phase 1 operational loss record.
- `stocktakes`, `stocktake_items`: count sessions, counted quantities, variances and approval status.

### Purchasing and suppliers
- `suppliers`: supplier identity and contact details.
- `purchase_orders`, `purchase_order_items`: ordered goods and agreed costs.
- `goods_receipts`, `goods_receipt_items`: actual accepted/rejected quantities and cost components.
- `landed_cost_allocations`: eligible additional purchase costs allocated proportionally by each received line's pre-allocation purchase value.
- `supplier_payments`: supplier settlement records and references.

### Sales, payments and returns
- `customers`: optional customer profile; customer credit is disabled at launch.
- `sales`, `sale_items`: sale header and immutable item/price/cost/tax/discount snapshots.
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
- Exactly one valuation balance per business/location/product; separate optional batch quantity balances reconcile to that pool.
- Non-negative inventory quantity; negative stock prohibited at launch.
- Non-negative amounts and quantities where the business meaning requires it.
- Unique provider event ID within provider/account scope.
- Unique client operation ID within device/business scope for offline idempotency.
- Unique receipt number within its business/sequence scope.
- Unique role assignment for an active user/role/business combination.
- Unit conversions must be positive, explicit and versioned/effectively dated so historical transactions retain their original conversion.
- Foreign keys must prevent cross-business references.
- Index common lookup paths: business, location, status, created time, product, sale number, provider reference and sync status.
- Indexes for pending jobs should use partial predicates where appropriate.

## 4. Historical integrity

- Posted sales, sale items, payments, stock movements, and financial transactions must not be physically deleted.
- Corrections use reversals or linked adjustment records, preserving the original record.
- Sale item cost, price, discount, tax and unit-conversion snapshots remain unchanged after posting.
- Record actor, reason and correlation identifier for sensitive changes.
- Store only the provider payload data needed for verification, reconciliation and audit; protect secrets and personal data.

## 5. Decisions resolved during owner review

The owner approved the following logical rules:
- Eligible freight, delivery and handling costs are included in inventory cost and allocated proportionally by received line purchase value.
- Order-level discounts are allocated proportionally by each line's pre-discount value; original and allocated values are retained.
- Tax-inclusive or tax-exclusive pricing is configurable; tax is snapshotted per sale line, including applicable exempt/zero-rated treatment.
- Batch numbers and expiry dates are optional product tracking capabilities. Product/location moving-average costing with batch traceability and Hybrid FEFO physical sale allocation are approved; authorized overrides require a reason, and no-expiry products use oldest-received-first.
- Normal selling-price history is versioned and effective-dated; accepted receipt cost history and completed-sale price/cost snapshots are immutable.
- Products have a base inventory unit; approved conversion factors support purchasing and selling in alternate units.
- Stocktakes compare physical counts to recorded quantities; discrepancies require a reason and authorized approval.
- Low-stock thresholds are configurable; replenishment suggestions do not automatically create purchase orders.
- Supplier purchases may begin with a purchase order or be recorded directly; stock changes only on accepted goods receipt.

## 6. Remaining physical-schema work

The logical decisions above are approved, but implementation planning must still define exact columns, foreign keys, delete behavior, indexes, precision, detailed expiry-disposition and offline batch-selection behavior, effective-dated price constraints, unit-conversion versioning, landed-cost rounding/remainders, discount/tax rounding order, data retention schedules and migration constraints. These are technical design tasks, not unresolved owner product choices.
