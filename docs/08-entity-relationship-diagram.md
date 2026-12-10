# Logical Entity Relationship Diagram

**Status:** Owner-reviewed logical model — physical schema details remain to be finalized before migrations.

The diagram describes the main ownership and transaction relationships. It is intentionally logical rather than a final physical schema.

```mermaid
erDiagram
    BUSINESS ||--o{ SHOP_LOCATION : owns
    BUSINESS ||--o{ APP_USER : has
    BUSINESS ||--o{ PRODUCT : catalogs
    BUSINESS ||--o{ CATEGORY : organizes
    BUSINESS ||--o{ SUPPLIER : works_with
    BUSINESS ||--o{ CUSTOMER : records
    BUSINESS ||--o{ SALE : records
    BUSINESS ||--o{ PURCHASE_ORDER : creates
    BUSINESS ||--o{ EXPENSE : incurs
    BUSINESS ||--o{ CASHIER_SHIFT : operates

    SHOP_LOCATION ||--o{ INVENTORY_BALANCE : holds
    PRODUCT ||--o{ INVENTORY_BALANCE : stocked_as
    PRODUCT ||--o{ PRODUCT_BATCH : tracked_in
    PRODUCT ||--o{ PRODUCT_PRICE_VERSION : priced_by
    PRODUCT ||--o{ PROMOTION_PRODUCT : eligible_for
    PROMOTION ||--o{ PROMOTION_PRODUCT : includes
    PRODUCT ||--o{ PRODUCT_UNIT_CONVERSION : converts
    PRODUCT_BATCH ||--o{ INVENTORY_BATCH_BALANCE : identifies
    PRODUCT ||--o{ INVENTORY_BATCH_BALANCE : batch_quantities
    PRODUCT ||--o{ INVENTORY_MOVEMENT : changes
    SHOP_LOCATION ||--o{ INVENTORY_MOVEMENT : records
    STOCKTAKE ||--o{ STOCKTAKE_ITEM : contains
    PRODUCT ||--o{ STOCKTAKE_ITEM : counted_as

    SUPPLIER ||--o{ PURCHASE_ORDER : receives
    PURCHASE_ORDER ||--o{ PURCHASE_ORDER_ITEM : contains
    PURCHASE_ORDER ||--o{ GOODS_RECEIPT : fulfilled_by
    GOODS_RECEIPT ||--o{ GOODS_RECEIPT_ITEM : contains
    GOODS_RECEIPT ||--o{ LANDED_COST_ALLOCATION : incurs
    PRODUCT ||--o{ GOODS_RECEIPT_ITEM : received_as
    PRODUCT_BATCH ||--o{ GOODS_RECEIPT_ITEM : assigned_to

    SALE ||--o{ SALE_ITEM : contains
    PRODUCT ||--o{ SALE_ITEM : sold_as
    SALE ||--o{ SALE_PAYMENT : settled_by
    CUSTOMER ||--o{ SALE : may_make
    SALE ||--o{ SALES_RETURN : may_have
    SALES_RETURN ||--o{ SALES_RETURN_ITEM : contains

    CASHIER_SHIFT ||--o{ SALE : handles
    CASHIER_SHIFT ||--o{ SHIFT_MOVEMENT : records
    SALE ||--o{ FINANCIAL_TRANSACTION : posts
    EXPENSE ||--o{ FINANCIAL_TRANSACTION : posts

    POS_DEVICE ||--o{ OFFLINE_SYNC_RECORD : submits
    APP_USER ||--o{ AUDIT_LOG : performs
    BUSINESS ||--o{ AUDIT_LOG : scopes
    SALE_PAYMENT ||--o{ PAYMENT_PROVIDER_EVENT : reconciles
    SALE ||--o{ TAX_SUBMISSION : reports
```

## Relationship and integrity notes

- Business-owned records carry `business_id`; location-dependent operational records also carry `shop_location_id`.
- A product has exactly one inventory valuation balance per business/location. Optional batch quantity balances are separate traceability projections and do not hold independent costs; batch and explicitly unbatched quantities reconcile to the total.
- Inventory movements are the traceable ledger of stock changes. The balance is a controlled current-state projection.
- Batch tracking is optional per product; where enabled, batch quantity balances, receipts, movements and sales retain batch identity and expiry context. Sale allocation uses owner-approved Hybrid FEFO, with reasoned authorized overrides; products without expiry dates use oldest-received-first. Detailed expiry disposition and offline batch-selection behavior remain open.
- Normal selling prices are immutable effective-dated product/location versions. Promotions are separate records and do not overwrite normal prices; promotion stacking and eligibility remain open.
- Product unit conversions are explicit and historical transaction lines retain the conversion used.
- Stocktake sessions contain item-level system snapshots and physical counts. Approved variances create inventory movements; count history is retained.
- Goods receipts may be partial. Eligible landed costs are recorded and allocated to accepted receipt lines; supplier invoices and payments are tracked separately.
- A sale contains immutable sale-item snapshots, including description, quantity, unit, normal price version, applied price/promotion, proportional discount allocation, tax and product/location cost snapshots.
- Payments are separate from sales so that cash and provider-confirmed electronic payments can be reconciled independently.
- Returns reference the original sale and sale item. Refunds are linked to the return and original payment where applicable.
- Offline sync records retain client-generated identifiers and server outcomes to support idempotent replay and conflict review.
- Provider callbacks are stored with provider event identifiers and processed idempotently.
- Receipt sequence allocation must be concurrency-safe. Issued receipt numbers are never reused.
- The final physical model must define foreign keys, delete behavior, uniqueness, indexes, precision, and retention for each entity before implementation.
