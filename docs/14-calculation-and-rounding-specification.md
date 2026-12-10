# 14 — Calculation and Rounding Specification (Design Draft)

**Status:** Milestone 2 calculation design draft. The algorithms below are proposed engineering rules for review and test design. They do not constitute accounting, tax or KRA approval, and do not authorize implementation or migrations. Any production precision, tax rounding and accounting treatment must be validated before release.

## 1. Numeric policy and calculation order

### 1.1 Numeric representations
- Use decimal arithmetic end-to-end; never use binary floating-point for money, quantities, rates or costs.
- Persist money and quantity using explicit PostgreSQL `NUMERIC` precision/scale. The current physical-schema draft uses `NUMERIC(19,4)` for monetary values and quantities, and `NUMERIC(19,8)` for unit conversion factors.
- API monetary values are decimal strings. JSON numbers are not accepted for money fields.
- Preserve source inputs and calculated snapshots separately: entered quantity/unit/price, conversion factor/version, pre-discount amount, allocated discount, tax basis/rate/treatment, rounded tax, final line amount and cost basis.
- All calculation functions must be deterministic and versioned. Store a `calculation_version` on posted sale/receipt documents so later algorithm changes do not rewrite historical results.

### 1.2 Proposed calculation stages
For each sale line:
1. Validate quantity and unit conversion.
2. Convert sold quantity to base inventory units.
3. Calculate gross line value.
4. Allocate order-level discount to eligible lines.
5. Calculate taxable basis according to the configured tax-inclusive/exclusive mode and tax treatment.
6. Calculate line tax and final line total.
7. Calculate inventory cost/COGS from the applicable immutable cost snapshot.
8. Aggregate rounded line values into the sale totals.
9. Validate tender/payment and complete the transaction atomically.

The server is authoritative. The browser may preview values but cannot submit authoritative totals or tax amounts.

## 2. Unit conversion

Let:
- (q_s) = entered quantity in the selected sale/purchase unit;
- (f) = approved conversion factor to the product base unit;
- (q_b) = quantity in base units.

[
q_b = q_s 	imes f
]

Rules:
- Require (q_s > 0) for sale/purchase lines and (f > 0).
- Use the conversion factor and version effective when the transaction is posted.
- Preserve the entered unit, entered quantity, base quantity, factor and conversion version on each line.
- Do not modify historical line quantities when a conversion is later changed.
- Reject a conversion if it would exceed the supported base-quantity precision; do not silently truncate.

Example: 3 cartons with an approved factor of 12 each per carton produces 36 base units.

## 3. Moving weighted-average inventory cost

For a product/location/costing pool, let:
- (Q_o) = quantity on hand before receipt;
- (V_o) = inventory value before receipt;
- (Q_r) = accepted receipt quantity in base units;
- (C_r) = fully allocated accepted receipt cost per base unit;
- (V_r) = accepted receipt value, including eligible allocated landed cost;
- (Q_n) and (V_n) = quantity and value after receipt.

[
V_n = V_o + V_r
]
[
Q_n = Q_o + Q_r
]
[
C_n = rac{V_n}{Q_n} quad (Q_n > 0)
]

Equivalent weighted-average expression:
[
C_n = rac{(Q_o 	imes C_o) + V_r}{Q_o+Q_r}
]

Rules:
- Recalculate only on accepted receipt postings and approved inventory value adjustments that change the costing pool.
- Rejected/unaccepted quantities do not enter inventory quantity or value.
- Supplier invoice settlement does not itself change inventory.
- Use base-unit quantities and fully allocated accepted receipt value.
- Lock the relevant inventory balance before calculating; update balance and append movement rows in one database transaction.
- If resulting quantity is zero, average cost is set to zero only after the corresponding value has also been reconciled to zero through an explicit adjustment/reversal. Do not discard residual value silently.
- A sale snapshots the applicable cost before decrementing stock. COGS is based on the sold base quantity multiplied by that immutable cost snapshot, with the same documented precision/rounding policy.
- Negative inventory is rejected.

Example:
- Existing stock: 10 units valued at KSh 1,000 (average KSh 100).
- Accepted receipt: 10 units with total accepted cost KSh 1,200.
- New stock: 20 units; new value KSh 2,200; new average cost KSh 110.
- Sale of 3 units at that cost snapshot records COGS of KSh 330 before any final currency presentation rounding.

### 3.1 Approved costing pool and batch traceability
The owner approved one moving weighted-average pool per product/location (DEC-002, 11 December 2026). Batch IDs, quantities, expiry and disposition are separate traceability dimensions and do not create separate valuation pools.

- Recalculate one product/location average using all accepted quantities and accepted inventory value in that pool.
- Batch quantity balances are tracked separately and must reconcile to the product/location quantity.
- Inventory movements may identify the physical batch while carrying the shared product/location cost snapshot.
- Physical sale allocation follows owner-approved Hybrid FEFO (earliest eligible expiry first), with reasoned authorized overrides and oldest-received-first fallback for products without expiry dates. This does not alter product/location moving-average COGS. Detailed expiry-disposition and offline batch-selection rules remain open.
- Sale COGS uses the shared product/location cost snapshot at sale posting, not a batch-specific average.

### 3.2 Selling price and purchase-cost history
Normal selling price is independent of supplier purchase cost and inventory valuation. A price change alone never changes inventory value or historical COGS.

- Each normal selling-price change creates an immutable, effective-dated version scoped to product/location. Future changes may be scheduled; effective periods must not overlap.
- Temporary promotions remain separate from normal price versions. Promotion stacking and eligibility are not yet approved.
- Each accepted goods-receipt line preserves supplier unit price, currency, conversion snapshot, line discount, accepted quantity, eligible landed-cost allocation, final accepted inventory value and effective accepted cost per base unit.
- Recalculate weighted average only when accepted receipt value/quantity or an approved inventory value adjustment is posted.
- At sale completion, snapshot the normal price version, normal price, applied promotion (if any), actual charged price, discount/tax values, product/location cost snapshot and calculation versions.
- Later supplier costs, normal prices, promotions or tax configuration must not mutate completed sale snapshots.
- Margin shown during price maintenance is an estimate. Automatic repricing, price floors, minimum-margin blocks and inventory write-down rules are not approved.

See document 22 for the full pricing and cost-history contract.

## 4. Eligible landed-cost allocation

For one eligible additional cost amount (L), allocate to accepted receipt lines in proportion to each line's eligible pre-allocation purchase value (B_i).

[
A_i = L 	imes rac{B_i}{sum_j B_j}
]

Where:
- (A_i) = landed cost allocated to line (i);
- (B_i) = accepted line purchase value before landed-cost allocation;
- (L) = eligible freight, delivery, handling or other approved cost.

Rules:
- Allocate only across accepted goods and only across lines eligible for that cost category.
- A zero total allocation basis with a positive landed cost is an exception requiring review; do not divide by zero or allocate arbitrarily.
- Calculate provisional shares at high decimal precision.
- Round each allocation to the configured posting precision.
- Assign any residual rounding difference deterministically to the eligible line with the largest unrounded remainder; tie-break by stable line UUID ascending.
- Persist the source cost, eligible basis, unrounded calculation inputs, posted allocated amount, rounding residual and allocation algorithm version.
- Verify (sum A_i = L) at the chosen posting precision before commit.
- Receipt acceptance, allocation rows, inventory value updates and movements are one atomic transaction.

Example (illustrative):
- Eligible line bases: KSh 600 and KSh 400.
- Eligible freight: KSh 100.
- Proportional shares: KSh 60 and KSh 40.
- Allocations sum exactly to KSh 100.

## 5. Order-level discount allocation

For eligible sale lines, allocate an order-level discount (D) by each line's pre-discount gross value (G_i):

[
D_i = D 	imes rac{G_i}{sum_j G_j}
]

Rules:
- Calculate line-level discounts first, then determine the remaining order-level discount amount to allocate.
- Exclude lines that are explicitly ineligible under the configured promotion rules.
- Do not allocate a discount beyond the eligible gross amount of a line.
- Use high precision for provisional shares, then apply the configured posting precision and deterministic residual allocation (largest unrounded remainder, stable line UUID as tie-break).
- Persist original order discount and each line allocation separately.
- Verify that allocated line discounts sum exactly to the order-level discount at posting precision.
- Reject an order discount greater than the eligible remaining gross amount.
- Do not mutate a completed sale to correct a discount; use an approved reversal/refund workflow.

Example:
- Line A gross KSh 600; line B gross KSh 400; order discount KSh 50.
- Allocation: A KSh 30; B KSh 20.
- Net pre-tax line bases are reduced by those allocated amounts according to the applicable tax treatment.

## 6. Tax calculation framework — subject to Kenya validation

Tax calculation must use a versioned tax configuration and item-level snapshots. This section defines computational shapes only; it does not set rates, determine legal tax treatment or establish eTIMS compliance.

For an exclusive-price line:
[
TaxableBasis = NetLineAmount
]
[
TaxAmount = TaxableBasis 	imes TaxRate
]
[
LineTotal = TaxableBasis + TaxAmount
]

For an inclusive-price line:
[
TaxableBasis = rac{NetLineAmount}{1+TaxRate}
]
[
TaxAmount = NetLineAmount - TaxableBasis
]
[
LineTotal = NetLineAmount
]

Rules:
- Apply tax only after applicable line and allocated order discounts.
- Preserve tax code, rate, treatment, price mode, taxable basis, tax amount, tax configuration version and calculation version on each posted line.
- Exempt, zero-rated and out-of-scope treatments must be distinct values; a zero rate alone must not be used to infer the legal treatment.
- Use only tax configurations that have been reviewed for the business and effective transaction date.
- The tax engine must support multiple tax components if the approved KRA route requires them; do not assume a single-rate model is sufficient.
- Define whether rounding occurs per tax component, per line or at document level only after Kenya-specific accounting/tax validation. The production rounding mode and scale remain unresolved.
- Tax totals must be computed from the stored line snapshots; reports must not recompute historical tax using today's settings.
- A tax configuration change is effective-dated and never retroactively alters posted documents.

## 7. Sale totals and tender reconciliation

Proposed sale aggregation:
- `subtotal`: sum of gross line amounts before discounts and tax treatment.
- `discount_total`: sum of line discounts plus allocated order-level discounts, without double counting.
- `tax_total`: sum of posted line tax amounts under the approved tax rounding policy.
- `total`: sum of final line totals under the approved tax and currency rounding policy.
- `amount_paid`: sum of confirmed payment amounts allocated to the sale, net of provider-confirmed reversals/refunds as represented by linked payment records.

Rules:
- Compute all authoritative values on the server.
- A completed sale must meet the confirmed-payment condition; pending M-Pesa is not confirmed tender.
- Cash tender, cash received and change due are distinct values. Change due is not revenue and must not be counted as a second payment.
- Do not mark a payment confirmed from a client assertion, screenshot or locally queued offline claim.
- Any difference caused by the final approved currency rounding policy must be explicit and reproducible, never hidden in an arbitrary line.

## 8. Returns, refunds and inventory restoration

For each return line:
- Validate requested return quantity against sold quantity less previously accepted return quantities.
- Require inspection and disposition before stock changes.
- Refund value is derived from the original sale line's recorded unit price, discount allocation and tax snapshot, prorated according to the approved partial-return policy.
- A resaleable accepted return restores quantity using the original sale-line cost basis, not today's average cost.
- Damaged, expired or non-resaleable goods do not increase available saleable stock; record the approved disposition and any write-off movement separately.
- Cash refunds are recorded by an authorized user and linked to the original tender. Electronic refunds/reversals remain pending until provider confirmation.
- Preserve original sale, payment and inventory movement history; create linked reversal/refund records.
- Cumulative accepted return quantity and cumulative refund value must be checked under a transaction lock to prevent concurrent over-return.

Unresolved: tax reversal/credit-note treatment, rounding of partial quantity returns and whether discounts are prorated by quantity or by the original line's net amount require accounting and KRA route validation.

## 9. Cashier shift reconciliation

Expected cash is derived from immutable cash movements for the shift:

[
ExpectedClose = OpeningFloat + CashSales + CashIn - CashRefunds - CashOut - CashDrops
]

Only movements classified as affecting the drawer are included. M-Pesa and other non-cash tenders are excluded. Change given to a customer is already reflected in net cash tender and must not be subtracted a second time.

[
Variance = CountedClose - ExpectedClose
]

Rules:
- Store opening float, every drawer movement, expected close, counted close and variance separately.
- Require reason and review for variances according to the owner-approved threshold configuration.
- A manager review does not overwrite the count or movement ledger; it appends a review record.
- Reopening or correcting a closed shift uses an audited adjustment/reopen process; never rewrite historical movements.

## 10. Worked calculation examples for automated tests

All figures are illustrative and not a tax/accounting ruling.

| Scenario | Inputs | Expected result |
|---|---|---|
| Weighted average | 10 @ KSh100; receive 10 with accepted value KSh1,200 | 20 units; average KSh110 |
| Sale COGS | Sell 3 units at cost snapshot KSh110 | COGS KSh330 |
| Landed cost | Bases KSh600/KSh400; landed cost KSh100 | Allocations KSh60/KSh40 |
| Order discount | Gross lines KSh600/KSh400; discount KSh50 | Discounts KSh30/KSh20 |
| Unit conversion | 3 cartons; 12 base units/carton | 36 base units |
| Shift close | Float 1,000; cash sales 4,500; cash in 200; refunds 300; cash out 100; cash drops 1,000 | Expected close KSh4,300 |
| Shift variance | Expected KSh4,300; counted KSh4,250 | Variance -KSh50 |

## 11. Calculation acceptance tests

### Inventory and purchasing
- Receipt weighted average is correct for empty and non-empty product/location pools.
- Multiple batches for one product/location contribute to one shared moving-average pool.
- Batch quantities reconcile to the product/location quantity and do not carry separate valuation.
- Selling-price edits do not change inventory valuation or historical COGS.
- Accepted receipt cost history remains immutable after later supplier price changes.
- Completed sale price, promotion, discount, tax and cost snapshots remain immutable after later master-data changes.
- Scheduled normal price versions do not overlap and stale displayed prices produce an explicit conflict.
- Rejected quantity is excluded from stock and valuation.
- Receipt with eligible landed costs reconciles allocations exactly to source cost.
- Zero allocation basis with positive landed cost is rejected for review.
- Concurrent receipts serialize or use optimistic concurrency without lost updates.
- Sale COGS uses immutable cost snapshot and base quantity.
- Sale cannot produce negative available stock.
- Zero-quantity inventory does not silently retain or discard unexplained value.

### Discounts and tax
- Line and order discounts never exceed eligible gross line value.
- Proportional discount allocations sum exactly to the order discount.
- Residual allocation is deterministic for equal remainders.
- Inclusive/exclusive tax examples are correct for configured test rates.
- Exempt, zero-rated and out-of-scope treatments remain distinguishable.
- Historical tax snapshots remain unchanged after configuration changes.
- Rounding test vectors cover half-way values, multiple tax components, fractional quantities and partial returns after the production policy is approved.

### Payments, returns and shifts
- Pending M-Pesa never satisfies completed-sale payment conditions.
- Duplicate payment callback cannot confirm twice.
- Cash change is not double-counted as revenue or tender.
- Return quantity cannot exceed remaining eligible sold quantity under concurrent requests.
- Return stock value uses original sale cost basis.
- Pending electronic refund is not reported as completed cash outflow.
- Shift expected cash is reproducible from drawer movements; non-cash tenders are excluded.
- Variance sign and manager review are consistent and auditable.

## 12. Decisions requiring explicit review before implementation

1. **Batch selection:** Hybrid FEFO is owner-approved; detailed expiry-disposition and offline batch-selection behavior remain open. Costing remains product/location moving average.
2. **Financial model (owner decision recorded):** Phase 1 uses source-linked operational financial activity records under document 21. The future double-entry journal and chart of accounts are deferred to Phase 2 and require separate owner authorization plus qualified Kenyan accountant review. Do not introduce debit/credit fields or account-code dependencies into Phase 1 calculations.
3. **Tax rounding:** currency scale, rounding mode, per-line/component/document calculation order, tax-inclusive decomposition and partial-return treatment require Kenya-specific professional validation and the approved eTIMS route.
4. **Discount and refund rounding:** confirm the residual distribution and partial-return proration policy.
5. **Cash denomination policy:** confirm whether cash tender/change needs a configurable denomination rounding rule; do not assume a rule.
6. **Posting precision:** confirm whether four decimal places are adequate for all product units, costs and tax calculations.

**Next design package:** exact API request/response schemas, state transition tables, validation rules and idempotency/error contracts. The accounting-ledger choice and Kenya tax/rounding questions remain explicit review gates; no implementation is authorized by this draft.
