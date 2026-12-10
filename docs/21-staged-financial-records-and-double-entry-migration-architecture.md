# 21 — Staged Financial Records and Double-Entry Migration Architecture

**Status:** Owner-approved staged architecture direction, selected 11 December 2026. Phase 1 uses source-linked operational financial records. Phase 2 may introduce a double-entry journal and chart of accounts without replacing operational source records. Detailed accounting policy and any Phase 2 production activation require qualified Kenyan accountant review and separate owner authorization.

## 1. Decision and scope

The owner selected a staged approach:
- **Phase 1 (launch foundation):** implement source-linked operational financial records. Sales, payments, goods receipts, supplier invoices/payments, expenses, returns/refunds, inventory movements and cash-shift activity remain the authoritative operational source records. Financial summaries are derived from these records and immutable transaction snapshots.
- **Phase 2 (future accounting capability):** add a double-entry journal and chart of accounts. Journal entries will be generated from approved source events. Operational records remain intact and continue to drive POS and inventory workflows.
- **Not authorized:** this design does not authorize application implementation, production migrations, live integrations, opening-balance import or production activation.

Option A is not to be represented as a full double-entry accounting system or as statutory financial statements. A future ledger is a planned extension, not a promise of automatic accounting compliance.

## 2. Goals and non-goals

### Goals
1. Keep initial implementation focused on POS, inventory, purchasing, cash control and operational reporting.
2. Preserve immutable source records and stable source identifiers from the beginning.
3. Make financial totals reproducible from transaction-level detail and explicit snapshots.
4. Prevent double counting between sales, payments, purchases, COGS, expenses, refunds and cash movements.
5. Keep a stable event boundary from operational sources to future accounting postings.
6. Permit later journal backfill or controlled cutover using source history and reconciliation evidence.

### Non-goals for Phase 1
- No chart-of-accounts administration.
- No debit/credit journal, trial balance or formal general ledger.
- No manual journal entry interface.
- No fiscal-period close/reopen engine.
- No claim that operational reports are complete statutory accounts.
- No automated opening-balance import or live accounting migration.

## 3. Phase 1 operational financial model

### 3.1 Source-of-truth records

The operational modules remain authoritative for their own events:
- Sales and sale lines: normal price-version ID, normal and actual charged price snapshots, promotion/discount/tax snapshots, quantity, product/location cost snapshot and calculation versions, sale state and official/provisional receipt references.
- Sale payments: tender type, amount, currency, provider reference, confirmation/settlement state and timestamps.
- Supplier purchase orders and goods receipts: ordered, delivered, accepted/rejected quantities, immutable supplier unit-price history, accepted cost, currency and landed-cost allocations.
- Supplier invoices and supplier payments: supplier liability documents and settlement events, kept distinct from goods receipt and inventory receipt.
- Expenses: category, amount, occurrence date, payee/reference, payment state, approval and settlement details.
- Returns/refunds: original sale/payment links, accepted quantities, disposition, refund request and confirmed refund state.
- Inventory movements: quantity and value/cost effects, immutable original cost snapshots, source type and source ID.
- Cash accounts and cashier shift movements: cash-in/out activity, opening float, expected closing, counted cash and reviewed variance.
- financial_transactions: normalized source-linked financial activity records used for cross-module financial summaries and reconciliation. This record supplements, but does not replace, its originating operational document.

Each normalized financial activity record must include:
- immutable UUID, business and shop-location scope;
- activity type and source type/source ID (and source-line reference where applicable);
- amount, currency, direction or clearly defined signed-value convention;
- occurred-at and recorded-at timestamps;
- state (for example pending, confirmed, reversed or voided) with documented transitions;
- stable source-event key and idempotency identity;
- reversal/correction link where applicable;
- actor/system origin, correlation ID and audit reference;
- calculation/tax/cost snapshot version where the activity depends on a calculation.

The team must choose one consistent amount convention for financial_transactions (nonnegative amount plus direction, or signed amount) and apply it uniformly. Do not mix conventions. Avoid storing duplicate mutable totals that can drift from source documents.

### 3.2 Append-only and correction rules

- Posted/completed source transactions and their financial activity records are not hard-deleted or silently overwritten.
- Corrections use linked reversal, void or adjustment records with a reason, actor and timestamp.
- Preserve original sale, tax, discount, cost, payment and refund snapshots.
- A reversal must reference the original source activity and must not erase its history.
- Draft records may be edited only under explicit state and permission rules before posting/completion.
- All financial reports must identify whether they include pending, confirmed, reversed or provisional records.

### 3.3 Financial categories must remain distinct

Never conflate:
- sale revenue with cash collected;
- a sale with its tender/payment;
- inventory purchase/receipt with COGS;
- supplier invoice with supplier payment;
- expense incurred with expense paid;
- refund requested with refund completed;
- pending M-Pesa initiation with confirmed payment;
- cash-shift variance with an approved accounting adjustment.

Inventory remains an asset in the operational valuation model until the applicable sale/adjustment movement records cost of goods sold or another approved disposition. Exact accounting treatment remains subject to accountant review.

## 4. Phase 1 reporting

Build operational reports from source records and transaction snapshots:
- gross and net sales, discounts and tax snapshots;
- confirmed cash and M-Pesa collections, with pending provider amounts separately labelled;
- COGS and gross profit using immutable sale cost snapshots;
- inventory quantity and valuation;
- supplier receipts, invoices and payments as separate measures;
- expenses incurred and expenses paid as separate measures;
- refunds requested, approved and actually paid;
- cashier shift expected/count/variance reports;
- source-to-payment and provider settlement reconciliation;
- operational financial activity listing with drill-through to the source transaction.

Report definitions must document date basis (occurred, completed, confirmed, settled or recorded), treatment of reversals, inclusion of pending states and rounding. Avoid ambiguous labels such as “profit” if the report omits relevant costs or accounting adjustments. Do not label these reports as a trial balance, balance sheet or statutory financial statements.

## 5. Future-proofing requirements from Phase 1

These are design requirements for the first implementation, not optional cleanup tasks.

1. Stable immutable UUIDs for all source documents and source lines; never use mutable display numbers as the only integration key.
2. Every normalized financial activity has a unique business-scoped source-event identity and deterministic idempotency behavior.
3. Preserve the original source event, amount, currency, effective date, tax/cost/discount snapshots and reversal chain.
4. Store source type, source ID, source line ID and correlation ID in a consistent shape.
5. Keep business and shop-location dimensions explicit and tenant-safe.
6. Preserve immutable effective-dated normal price versions and the exact price/promotion version used by each completed sale.
7. Preserve accepted supplier receipt cost components and product/location moving-average calculation versions; later price/cost changes must not rewrite history.
6. Keep payment provider references and settlement events distinct from sale IDs.
7. Maintain a versioned event/posting contract so future journal mapping rules can be introduced without rewriting source history.
8. Do not put account-code assumptions or debit/credit pseudo-fields into Phase 1 records.
9. Use exact decimal/NUMERIC values and documented rounding; do not use floating-point money.
10. Preserve audit evidence and retention metadata, subject to privacy/legal policy.
11. Make report calculations reproducible from source records and recorded snapshots.
12. Ensure operational financial records can be exported in a documented, complete format for accountant review and future migration.

## 6. Future Phase 2 double-entry architecture

When separately approved, add:
- business-scoped chart of accounts;
- journal entry headers and debit/credit lines;
- posting rules mapped to source event types and versions;
- accounting periods and approved close/reopen controls;
- source-to-journal posting records with idempotency;
- reversal and replacement entries;
- trial balance and account reconciliation;
- migration/import tooling with preview, control totals and exception reporting.

The journal must be an accounting projection of operational source events, not a replacement for the sales, payment, inventory or purchasing systems. A journal posting references the exact source document/event and rule version. Reprocessing a source event cannot create a second journal entry.

### 6.1 Migration/cutover choices still open

The staged decision does not choose the accounting cutover method. Before Phase 2:
- choose an effective cutover date and accounting period;
- decide whether historical source events will be backfilled or only opening balances and forward postings will be used;
- define treatment of pending payments, open supplier invoices, unpaid expenses, inventory valuation and unrefunded returns at cutover;
- reconcile opening balances to approved source reports and external records;
- define mapping for historical source event types and any unmappable exceptions;
- run a parallel/reconciliation period before treating the journal as authoritative;
- obtain accountant approval of opening balances and cutover evidence;
- define rollback and correction procedure before activating production posting.

Do not invent opening balances or infer them from incomplete cash reports.

## 7. Data integrity and concurrency

- Create operational source state and its normalized financial activity in one database transaction where both are local writes.
- Use unique source-event keys and idempotency constraints to prevent duplicate activity on retry.
- Same key and same canonical payload returns the original outcome; same key with changed payload is rejected.
- For async provider events, persist verified event identity first, then apply the source/payment transition and financial activity atomically.
- External provider calls never occur inside database transactions.
- Use deterministic lock ordering for stock, sale, return, shift and payment aggregates.
- Financial activity corrections are linked and append-only after posting.
- All queries and foreign keys must enforce business isolation.
- Reconciliation detects missing, duplicate, out-of-balance-to-source, pending-too-long and mismatched activity; it never silently repairs records.

## 8. Security, roles and audit

- Existing owner/manager/cashier permissions govern operational actions; choosing Option A does not automatically expand manager authority.
- No manual journal or chart-of-accounts permissions exist in Phase 1.
- Financial exports and business-wide reports remain permission-checked and audited.
- Record who initiated, approved, confirmed, reversed or reconciled each financial activity.
- Do not store payment secrets, full credentials or unnecessary personal data in activity/audit payloads.
- Sensitive changes to payment configuration, approval thresholds and financial reporting access require owner-controlled permissions and explicit audit events.

## 9. Phase 1 acceptance criteria

1. Every completed sale, confirmed payment, accepted receipt, expense, refund and financial cash movement has the required source link and immutable identity.
2. Duplicate source event delivery creates no duplicate financial activity.
3. Reusing an idempotency key with a changed payload is rejected.
4. Corrections preserve the original record and create a linked reversal/adjustment.
5. Pending M-Pesa is never counted as confirmed collection.
6. Sale revenue, cash received, supplier purchases, COGS, expenses and refunds are reported separately.
7. Inventory value and COGS reconcile to immutable inventory movements and sale cost snapshots.
8. Financial reports expose their date basis, state filters, reversal treatment and calculation version.
9. Every summary can drill down to source documents and source lines.
10. Cross-business access tests prove tenant isolation for all financial activity and reports.
11. Reconciliation identifies missing, duplicate and mismatched source-linked activity.
12. Exports preserve stable identifiers, source references, decimal precision, timestamps, states and reversal links.
13. The data model contains no Phase 1 dependency on double-entry tables or account codes.
14. No report is represented as a formal trial balance, balance sheet or statutory account.

## 10. Phase 2 readiness gates

Before implementing or activating Option B:
- owner explicitly authorizes Phase 2;
- qualified Kenyan accountant approves chart of accounts, posting matrix, accounting basis, tax treatment and period controls;
- source event contracts and migration mapping are reviewed;
- opening balances and cutover date are approved;
- historical and forward reconciliation test cases pass;
- idempotent posting, reversal, period-lock and tenant-isolation tests pass;
- parallel run demonstrates source-to-journal reconciliation;
- operational rollback, exception handling and audit procedures are approved.

## 11. Explicit boundary

The owner approved the staged architecture direction only. This document does not authorize implementation, production schema migrations, opening-balance import, accounting cutover, live provider/tax integration or deployment. A separate explicit owner authorization is required after the relevant design review. Production accounting use additionally requires qualified professional review and applicable external validation.
