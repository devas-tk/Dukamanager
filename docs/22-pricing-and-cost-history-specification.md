# 22 — Product Pricing and Cost History Specification

**Status:** Owner-approved design direction, 11 December 2026. Detailed engineering specification; not an implementation migration and not authorization to deploy.

## 1. Purpose and approved model

Dukamanager separates four related but different concepts:

1. **Supplier purchase cost:** actual cost recorded for goods accepted on a particular supplier receipt, including allocated discounts and eligible landed costs.
2. **Inventory valuation cost:** moving weighted-average cost for one product at one shop location.
3. **Normal selling price:** a versioned, effective-dated price offered by the shop.
4. **Transaction price and cost snapshots:** immutable values captured when a sale is completed.

Batch and expiry data provide traceability; they do not create independent valuation pools in the approved launch model.

The owner-approved direction is:
- one moving weighted-average costing pool per product/location;
- batch quantities and expiry tracked independently for traceability;
- selling prices maintained in immutable, versioned history, with future effective dates supported;
- temporary promotions/discounts represented separately from the normal selling price;
- completed transaction snapshots are never rewritten by later price or cost changes.

## 2. Price and cost independence

A change in market selling price does not itself change inventory purchase cost or moving-average valuation.

Examples:
- If supplier purchase prices rise, the moving average changes when a new receipt is accepted and its accepted cost is posted.
- If supplier purchase prices fall, the moving average changes on a later accepted receipt using the lower accepted cost.
- If the shop lowers its selling price while purchase cost is unchanged, only the selling price changes. Existing inventory value does not automatically fall.
- If the shop raises its selling price, inventory valuation does not increase.

Any inventory write-down or market-value impairment policy is outside this product-pricing design and requires qualified accounting review before adoption.

## 3. Normal selling-price history

### 3.1 Effective-dated price versions

Each normal selling-price version must retain:
- immutable price-version UUID;
- business, shop location and product scope;
- monotonically increasing version number within that scope;
- currency code;
- selling price as a nonnegative decimal;
- effective-from instant and optional effective-to instant;
- status: draft, scheduled, active, superseded or cancelled;
- reason for change;
- creator and creation timestamp;
- optional approver and approval timestamp where the business later enables approval;
- source/version metadata needed to reproduce a sale calculation.

A price edit creates a new version. It never overwrites the previous price value or effective period. The API must reject overlapping effective periods for the same product/location/normal-price type. A scheduled version may become active automatically at its effective time; activation must be deterministic and auditable.

For the single-location launch, one normal selling price applies to each active product at that location. A product must have a valid current or scheduled initial price before it can be made available for POS sales. The schema retains location scope to support future multiple locations without changing the meaning of existing records.

### 3.2 Price changes and scheduling

Authorized owner/manager users may:
- inspect current and historical prices;
- create an immediate price change;
- schedule a future price change;
- cancel a future version before it becomes effective, with a reason;
- view the actor, timestamp, reason and prior/new price.

The system must not silently reprice an in-progress or offline sale. If the displayed price version is no longer valid at server acceptance, return a stale-price conflict for explicit cashier/customer resolution. The exact offline stale-price risk policy remains governed by the separate offline decision.

No automatic price change is triggered merely because supplier cost changes. The system may show an estimated margin warning, but it must not automatically alter the selling price.

## 4. Promotions and temporary discounts

Promotions are separate from normal price history. A promotion may define a temporary percentage or fixed discount per base unit, eligible products, location scope, start/end instants, status, version and authorized creator. The physical model stores promotion headers separately from eligible-product rows.

Promotion rules must not overwrite the normal selling price. The completed sale stores the normal price version, normal unit price, applied promotion identity/version where applicable, actual applied unit price after promotion, and discount allocation. Promotion discount is an audit component of the overall discount total and must not be deducted twice.

The following remain explicit design gates before promotion implementation:
- whether promotions can be combined with line or order discounts;
- priority when more than one promotion matches;
- eligibility conditions, quantity thresholds and customer targeting;
- who may create/approve promotions and any limits;
- treatment of promotions during offline operation.

Until those rules are approved, the server must reject ambiguous or conflicting promotion combinations rather than guessing. Existing owner-approved proportional order-discount allocation remains unchanged.

## 5. Purchase-cost history and accepted receipt snapshots

Every accepted goods-receipt line is an immutable purchase-cost observation. It must preserve:
- supplier and supplier invoice/receipt references where available;
- product, location, optional batch and base-unit quantity;
- entered purchase unit, conversion factor and conversion version;
- supplier-stated unit purchase price and currency;
- line discount allocation;
- accepted quantity and accepted purchase value;
- eligible landed-cost allocations linked to their source cost records;
- final accepted inventory value and effective accepted cost per base unit;
- calculation version, posting timestamp and actor.

Rejected quantities do not enter inventory valuation. Supplier invoice settlement does not change inventory cost. A later supplier price change does not rewrite earlier receipt lines.

The moving-average pool is recalculated only when accepted stock and its eligible allocated costs are posted, or when an explicitly approved inventory value adjustment is posted. Cost changes are not retroactive.

## 6. Inventory valuation and batch traceability

For each product/location, maintain:
- total quantity on hand;
- total inventory value;
- moving average unit cost;
- costing calculation version;
- row version and last update.

For batch-tracked products, maintain separate batch quantity balances with product/location/batch identity and expiry/disposition data. Batch balances plus the product/location balance's explicitly recorded unbatched quantity must equal total product/location quantity. Batch rows do not hold independent average costs and do not create separate valuation pools.

Each inventory movement may reference a batch for traceability and records the shared product/location cost snapshot applicable at posting. A sale allocates physical units using the owner-approved Hybrid FEFO policy: automatically select the earliest-expiring eligible batch first, continuing into later-expiring eligible batches when needed to fulfil the quantity. Authorized staff may override the proposed allocation only with a recorded reason and explicit selected-batch allocation. Expired, damaged and quarantined batches are excluded from sale allocation. For products configured without expiry tracking, oldest-received-first is the default fallback. A batch with a missing expiry date on a product configured for expiry tracking must not be silently treated as a no-expiry product; its sale eligibility requires explicit data-quality handling.

Batch allocation is a physical traceability rule only. Sale COGS continues to use the product/location moving-average cost snapshot; FEFO does not create batch-specific valuation or FIFO costing. Expired-stock disposition follows approved DEC-015; offline batch-selection and disposition behavior remain open and must be separately specified before implementation.

## 7. Completed-sale snapshots

At sale completion, each sale line must preserve at minimum:
- product identity and descriptive snapshots;
- quantity, unit and conversion factor/version;
- normal selling-price version ID and version number;
- normal unit price snapshot;
- applied promotion ID/version and promotion discount snapshot, if any;
- actual applied unit price charged after promotion and before line/order discounts;
- promotion discount amount (also included within the overall discount total, not subtracted a second time), line discount and allocated order discount;
- tax code, rate, treatment, tax amount and tax calculation version;
- product/location moving-average cost snapshot and costing calculation version;
- base-unit quantity and COGS amount;
- currency and transaction timestamps.

These values are immutable after completion. Corrections use the existing linked return, refund, reversal or adjustment workflows. A later price version, supplier receipt, tax configuration or cost change must not alter historical sales, gross margin or COGS.

## 8. Margin visibility

The product detail and price-change workflow may display estimated gross margin using the current product/location moving-average cost and proposed normal selling price. It must clearly label the figure as an estimate and disclose whether tax and promotions are excluded.

A margin warning may be informational. No automatic sale block, minimum margin, price floor or automatic repricing is approved by this decision. Any such business control requires a separate explicit owner decision.

## 9. API and concurrency requirements

- Price history reads are paginated and scoped to the authenticated business/location.
- Price creation requires a new idempotency identity and expected product/pricing version.
- Effective-period overlap is checked under a product/location pricing lock and backed by a database constraint or equivalent transaction-safe invariant.
- Concurrent price edits cannot create two normal prices effective at the same instant.
- Sale completion resolves the applicable server-authoritative price version and snapshots it atomically with the sale.
- If the cashier supplied a displayed price/version and it is stale, the server returns a conflict; it does not silently substitute a different price.
- Offline replay uses the original operation ID and price snapshot. It must return accepted, rejected or review-required explicitly.
- Purchase receipt acceptance locks the product/location valuation row, adds accepted value and quantity, recalculates moving average, and writes immutable receipt/movement snapshots atomically.

## 10. Reporting requirements

Reports should distinguish:
- current normal selling price and effective date;
- price-change history and reasons;
- supplier purchase-cost history by receipt;
- current moving-average inventory cost and valuation;
- estimated current margin;
- actual historical sale price, discount, tax and COGS snapshots.

Do not present estimated margin as realized profit. Do not use current price or current average cost to recompute historical sales.

## 11. Design acceptance criteria

1. A price change creates a new version and preserves the old version.
2. Future price changes activate at the configured effective time without overlapping normal-price periods.
3. Concurrent price edits cannot create conflicting effective prices.
4. A stale displayed price produces an explicit conflict, not silent repricing.
5. A promotion does not mutate normal selling-price history.
6. Accepted supplier receipt cost is preserved even after later supplier price changes.
7. Weighted average changes only on accepted receipt/value postings, not on selling-price edits.
8. Batch quantities plus explicitly unbatched quantity reconcile to the product/location quantity while valuation remains a single pool.
9. Completed sale snapshots remain unchanged after later price, promotion, supplier-cost or tax changes.
10. Historical COGS uses the original sale cost snapshot.
11. Margin warnings are estimates and do not automatically block or reprice sales.
12. All price/cost changes are tenant-scoped, authorized, auditable and idempotent.

## 12. Decisions deliberately not made

This document does not decide:
- promotion stacking, eligibility and approval policy;
- minimum margin, price floor or automatic repricing;
- detailed offline batch-selection and offline expired-stock disposition behavior;
- offline sale eligibility and stale-price acceptance window;
- inventory impairment/write-down policy;
- statutory tax treatment or price display requirements.

These require separate owner decisions or qualified Kenya-specific professional validation as applicable.

**Implementation boundary:** This approved design does not authorize application code, database migrations, live price changes, production integrations or deployment. Those remain subject to final design review and separate implementation authorization.

## Expiry monitoring and early warnings

The inventory experience must provide early warnings for batches approaching expiry. Use configurable warning intervals, initially 30, 14 and 7 calendar days before the expiry date. Alerts show the product, batch, remaining quantity, expiry date and days remaining, and appear in inventory/dashboard views and authorized-user notifications.

These warnings are informational only. They do not trigger automatic markdowns, promotions, FEFO overrides, stock write-offs or supplier returns. Hybrid FEFO continues to govern physical allocation, and expired batches remain ineligible for sale. Once expired, batches follow the separately approved DEC-015 disposition policy: quarantine and manager inspection, linked supplier return where accepted, or authorized reasoned write-off. Offline warning and disposition behavior remain outside the approved scope.

