# 3. Database Specification

## 3.1 Conventions

-   Primary keys: UUID.
-   Timestamps: `TIMESTAMPTZ`, stored in UTC.
-   Money and quantities: `NUMERIC(19,4)` initially; confirm scale and
    rounding policy before implementation.
-   Foreign keys should be explicit.
-   Business-owned records carry `business_id`.
-   Use status fields and deactivation rather than destructive deletion
    for historical entities.
-   Add `created_at`, `updated_at`, and actor fields where appropriate.

## 3.2 Core entities

### Business and access

-   `businesses`: id, name, registration/contact details, currency,
    status.
-   `shop_locations`: id, business_id, name, address, status.
-   `business_settings`: business_id, setting key/value or typed
    configuration.
-   `users`: id, business_id, name, email/phone, password hash, status.
-   `roles`: id, business_id, name, description.
-   `permissions`: id, key, description.
-   `user_roles`: user_id, role_id, assigned_by, assigned_at,
    revoked_at.
-   `role_permissions`: role_id, permission_id.
-   `user_sessions`: id, user_id, token hash, expiry, revoked_at, device
    metadata.

### Catalog

-   `categories`: id, business_id, name, parent_id, status.
-   `units_of_measure`: id, business_id, name, abbreviation.
-   `products`: id, business_id, category_id, unit_id, SKU, barcode,
    name, description, selling_price, reorder_level, status.
-   `product_images`: id, product_id, storage key, sort order.

### Inventory

-   `inventory_balances`: id, business_id, shop_location_id, product_id,
    quantity_on_hand, average_unit_cost, inventory_value, version,
    updated_at.
-   `inventory_movements`: id, business_id, shop_location_id,
    product_id, movement_type, quantity_delta, unit_cost, total_cost,
    reference_type, reference_id, reason, actor_id, occurred_at.
-   `inventory_adjustments`: id, business_id, shop_location_id, status,
    reason, created_by, approved_by, posted_at.

`inventory_balances` must be unique on
`(business_id, shop_location_id, product_id)`. Movements are the
traceable stock ledger; balances are the current operational projection.

### Suppliers and purchasing

-   `suppliers`: id, business_id, name, contact details, status.
-   `purchase_orders`: id, business_id, supplier_id, order_number,
    status, ordered_at, expected_at.
-   `purchase_order_items`: id, purchase_order_id, product_id,
    ordered_quantity, expected_unit_cost.
-   `goods_receipts`: id, business_id, purchase_order_id,
    receipt_number, status, received_at, received_by.
-   `goods_receipt_items`: id, goods_receipt_id, product_id,
    accepted_quantity, rejected_quantity, actual_unit_cost.
-   `supplier_payments`: id, business_id, supplier_id, amount, method,
    reference, status, paid_at.

An order is not a stock receipt. Only accepted goods-receipt quantities
affect inventory.

### Sales and payments

-   `customers`: id, business_id, name, optional contact details,
    status. No credit-account fields in the initial release.
-   `sales`: id, business_id, shop_location_id, cashier_id, customer_id
    nullable, sale_number, subtotal, discount_total, tax_total,
    grand_total, confirmed_paid_total, status, source, idempotency_key,
    completed_at.
-   `sales_items`: id, sale_id, product_id, product_name_snapshot,
    SKU_snapshot, quantity, unit_selling_price, discount_amount,
    tax_amount, unit_cost_snapshot, line_total, cost_of_goods_sold.
-   `sale_payments`: id, sale_id, method, amount, status,
    provider_reference, provider_transaction_id, recorded_by,
    confirmed_at.
-   `sales_returns`: id, business_id, original_sale_id, return_number,
    status, reason, created_by, approved_by, completed_at.
-   `sales_return_items`: id, return_id, original_sale_item_id,
    quantity, valuation_amount, disposition.

A completed sale must be fully paid. Enforce this in the transactional
application service; a simple row-level check constraint cannot safely
validate totals across payment rows.

### Expenses and finance

-   `expense_categories`: id, business_id, name, status.
-   `expenses`: id, business_id, shop_location_id, category_id, amount,
    description, payment_method, reference, incurred_at, created_by,
    status.
-   `cash_accounts`: id, business_id, name, account_type, status.
-   `financial_transactions`: id, business_id, account_id,
    transaction_type, amount, source_type, source_id, occurred_at,
    recorded_by.

Keep sales revenue, payments received, inventory purchases, cost of
goods sold, and operating expenses distinct. Inventory purchases are not
automatically operating expenses.

### POS and synchronization

-   `cashier_shifts`: id, business_id, shop_location_id, cashier_id,
    opened_at, opening_float, closed_at, closing_amount, status.
-   `pos_devices`: id, business_id, device_identifier, name, status,
    last_seen_at.
-   `offline_sync_records`: id, business_id, device_id, cashier_id,
    client_transaction_id, transaction_type, payload_hash, status,
    server_reference_id, received_at, processed_at, rejection_reason.

Unique constraint: `(business_id, client_transaction_id)`. A repeated ID
with the same payload returns the original result; the same ID with a
different payload is rejected.

### Audit and notifications

-   `audit_logs`: id, business_id, actor_id, action, entity_type,
    entity_id, old_values, new_values, reason, request_id, occurred_at.
-   `notifications`: id, business_id, recipient_id, type, payload,
    status, created_at, read_at.

## 3.3 Important constraints and indexes

-   Unique SKU per business, subject to the chosen inactive-product
    policy.
-   Unique non-empty barcode per business.
-   Unique inventory balance per business/location/product.
-   Nonnegative prices, payment amounts, and valid quantities.
-   No negative stock in the initial policy.
-   Unique sale number within the relevant business/location numbering
    scope.
-   Unique idempotency key for sale creation.
-   Completed sales require full confirmed payment.
-   Completed sales and posted movements cannot be hard-deleted.
-   Every stock mutation has a corresponding movement record.
-   Historical cost and product-description snapshots remain immutable.
-   Add indexes for product search, low-stock checks, inventory movement
    history, sales by date/status, payment provider references, purchase
    orders, expenses, audit history, and pending sync records.

## 3.4 Transaction boundaries

### Goods receipt

Validate supplier and purchase order; validate accepted quantities and
actual cost; lock the relevant balance; calculate the new weighted
average; update balance; append movement; post receipt; update
purchase-order status; commit atomically.

### Sale completion

Validate sale and full payment; lock stock balances in a consistent
order; snapshot costs; create sale, lines, payments, financial
transactions, and stock movements; update balances; mark completed;
commit atomically.

### Offline synchronization

Check idempotency record; compare payload hash; validate device and
cashier; validate product, price, payment and stock rules; invoke the
normal sale-completion transaction; store the final sync outcome.
Replays must not create a second sale.

## 3.5 Financial calculations

-   Net sales: gross sale amounts less discounts and returns, with tax
    presentation defined by the approved tax policy.
-   COGS: sum of immutable sale-line cost snapshots, adjusted through
    approved return policy.
-   Gross profit: net sales less COGS.
-   Operating profit: gross profit less operating expenses, subject to
    final accounting policy.
-   Cash flow: actual inflows and outflows, reported separately from
    profit.
-   Inventory valuation: sum of quantity on hand multiplied by current
    weighted-average cost, reconciled to the inventory ledger.

## 3.6 Retention and integrity

Keep financial, sale, and inventory history. Correct posted records
through reversal or adjustment entries. Audit logs should be
append-only. Deactivated users remain identifiable on historical
records. Backups must be encrypted, access-controlled, and periodically
restored in a test environment.
