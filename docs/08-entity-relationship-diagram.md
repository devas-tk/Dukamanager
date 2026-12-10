# Logical Entity Relationship Diagram

**Status:** Proposed logical model — reconcile with the database specification before migrations.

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
    PRODUCT ||--o{ INVENTORY_MOVEMENT : changes
    SHOP_LOCATION ||--o{ INVENTORY_MOVEMENT : records

    SUPPLIER ||--o{ PURCHASE_ORDER : receives
    PURCHASE_ORDER ||--o{ PURCHASE_ORDER_ITEM : contains
    PURCHASE_ORDER ||--o{ GOODS_RECEIPT : fulfilled_by
    GOODS_RECEIPT ||--o{ GOODS_RECEIPT_ITEM : contains
    PRODUCT ||--o{ GOODS_RECEIPT_ITEM : received_as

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
    SALE ||--o{ RECEIPT_SEQUENCE : references
    SALE_PAYMENT ||--o{ PAYMENT_PROVIDER_EVENT : reconciles
    SALE ||--o{ TAX_SUBMISSION : reports
```

## Relationship and integrity notes

- Business-owned records carry `business_id`; location-dependent operational records also carry `shop_location_id`.
- A product can have one inventory balance per business, location, and product combination.
- Inventory movements are the traceable ledger of stock changes. The balance is a controlled current-state projection.
- A sale contains immutable sale-item snapshots, including description, quantity, unit selling price, discount allocation, and cost snapshot.
- Payments are separate from sales so that cash and provider-confirmed electronic payments can be reconciled independently.
- Returns reference the original sale and sale item. Refunds are linked to the return and original payment where applicable.
- Offline sync records retain client-generated identifiers and server outcomes to support idempotent replay and conflict review.
- Provider callbacks are stored with provider event identifiers and processed idempotently.
- Receipt sequence allocation must be concurrency-safe. Issued receipt numbers are never reused.
- The final physical model must define foreign keys, delete behavior, uniqueness, indexes, precision, and retention for each entity before implementation.
