# 20 — Future Double-Entry Financial Ledger Target Architecture

**Status:** Future Phase 2 target design — not part of the initial release. On 11 December 2026, the owner selected a staged approach: Phase 1 uses source-linked operational financial records (Option A); this document describes the possible future Option B extension. Any Phase 2 implementation and activation requires separate explicit owner authorization and qualified Kenyan accountant review. This is a technical design specification, not accounting or tax advice.

## 1. Decision record

- **Future target:** Add a double-entry journal and chart of accounts as a Phase 2 accounting capability.
- **Owner's current decision:** Option A operational financial records for Phase 1; Option B is deferred and requires a later authorization.
- **Future scope:** If activated, the journal will be an accounting projection of operational source events. Sales, payments, receipts, refunds, expenses, supplier invoices and inventory movements remain the originating source documents.
- **Not decided by this selection:** Exact chart-of-accounts codes/names, statutory reporting basis, tax account treatment, opening balances, fiscal-year/period-close policy, and accountant-specific posting rules.
- **External review:** A qualified Kenyan accountant must review and approve the chart of accounts, posting matrix, tax treatment, opening balances and period-close process before production financial use.

## 2. Design principles

1. Every posted journal entry balances: total debits equal total credits in the ledger currency.
2. A journal entry has one currency at launch (KES); any future multi-currency support requires a separate design.
3. Posted entries are immutable. Corrections use linked reversal and replacement entries; never edit or delete a posted entry.
4. Every journal entry identifies its source document and source event, and supports idempotent posting.
5. Operational state and ledger posting are committed atomically when they are part of the same business transaction.
6. External provider calls are never made while holding database locks. Payment initiation and confirmation use durable states and reconciliation.
7. Reports distinguish revenue, payment collections, inventory purchases, cost of goods sold, operating expenses, liabilities and cash/bank balances.
8. The ledger must not claim statutory compliance until the business-specific accounting and tax configuration has been reviewed.

## 3. Core ledger records

### 3.1 Chart of accounts

`accounts` represents the business's account catalogue.

Required conceptual fields:
- `id` UUID primary key.
- `business_id` UUID, required.
- `account_code` stable code unique within the business.
- `name` display name.
- `account_type` controlled type: asset, liability, equity, income or expense.
- `normal_balance` debit or credit, consistent with the approved account type.
- `parent_account_id` nullable self-reference for hierarchy.
- `is_system` indicates protected system account.
- `is_active` prevents new postings to retired accounts without deleting history.
- `created_at`, `updated_at` UTC timestamps.

Constraints:
- Unique (`business_id`, `account_code`).
- Parent must belong to the same business; cycles are prohibited.
- Account type and normal balance must be validated by the domain layer and database constraints where practical.
- Accounts referenced by posted journal lines cannot be hard-deleted.
- Deactivation does not change historical reports.

The initial account catalogue is a template to be reviewed, customized and approved by the accountant. Do not hard-code a purported statutory chart of accounts into the application.

### 3.2 Journal entries

`journal_entries` is the posting header.

Conceptual fields:
- `id` UUID primary key.
- `business_id` UUID, required.
- `entry_number` server-issued unique human-readable number within the business.
- `entry_date` business accounting date.
- `recorded_at` UTC timestamp.
- `status` draft, posted or reversed; posted records are immutable.
- `description` concise explanation.
- `source_type` and `source_id` identify the operational source.
- `source_event_key` stable event identity for idempotency.
- `idempotency_key` scoped to business and posting operation.
- `reversal_of_entry_id` nullable reference to the original entry.
- `posted_by_user_id` nullable system/user actor reference.
- `posted_at` UTC timestamp.
- `period_id` accounting period reference, once period controls are approved.

### 3.3 Journal lines

`journal_lines` contains the debit/credit details.

Conceptual fields:
- `id` UUID primary key.
- `business_id` UUID, required for tenant isolation.
- `journal_entry_id` required parent.
- `line_number` deterministic sequence within the entry.
- `account_id` required account.
- `debit_amount` and `credit_amount` NUMERIC(19,4), nonnegative.
- `description` optional line explanation.
- `source_line_type` and `source_line_id` optional source-line traceability.
- `shop_location_id` optional reporting dimension.
- `created_at` UTC timestamp.

Constraints:
- Exactly one of debit or credit is positive on each posted line; the other is zero.
- A posted entry must contain at least two lines.
- Sum of debit amounts must equal sum of credit amounts for each posted entry.
- Every account, source and shop dimension must belong to the same business.
- Amounts must be greater than or equal to zero; no floating-point arithmetic.
- Unique (`journal_entry_id`, `line_number`).
- Posted lines cannot be updated or deleted.

The database should enforce row-level constraints and tenant-safe foreign keys. A posting service must validate the complete entry and balance before transitioning it to posted. Because aggregate balance cannot be enforced by a simple row CHECK constraint, use a single controlled posting transaction and, if needed, a deferred constraint trigger or equivalent database-level safeguard.

### 3.4 Accounting periods

Use `accounting_periods` to define business periods:
- period start/end dates, status (open, closing, closed), close actor and timestamps.
- No new postings into a closed period.
- Corrections to closed periods follow an accountant-approved adjustment-period policy.
- Do not implement irreversible period locking until period reopening and correction authority are explicitly defined.

### 3.5 Posting and audit records

Maintain a posting record or immutable event for each source-to-ledger posting:
- source event key, posting rule/version, journal entry ID, outcome, timestamps and correlation ID.
- Unique idempotency scope prevents duplicate journal entries on retry.
- Store only necessary metadata; do not copy full payment credentials or unnecessary personal data into ledger/audit payloads.

## 4. Operational source-to-ledger integration

The following are conceptual posting families, not a finalized accounting policy. The accountant must approve the exact accounts, timing, tax treatment and edge cases.

| Operational event | Ledger design requirement |
|---|---|
| Cash sale completed | Post sale value, applicable tax liability and cost-of-goods-sold/inventory effects according to approved policy; separately identify tender settlement |
| M-Pesa payment confirmed | Record confirmed provider collection/clearing and settlement/fee effects using verified provider event and approved timing |
| M-Pesa payment pending | Do not recognize a confirmed collection merely because initiation succeeded; keep pending operational state outside confirmed-cash reporting |
| Goods receipt accepted | Update inventory valuation and the appropriate receipt-clearing/payable treatment under approved supplier-document policy |
| Supplier invoice recorded | Recognize supplier liability and allocate eligible inventory/expense amounts as approved; avoid double-counting a receipt already accrued |
| Supplier payment | Reduce the appropriate cash/bank balance and supplier liability; retain provider/bank reference |
| Operating expense | Post expense and corresponding cash/bank/payable account based on actual settlement state |
| Customer return accepted | Reverse the relevant sale/tax effects and restore inventory only for accepted resaleable goods at the original cost snapshot; damaged goods require approved treatment |
| Customer refund paid | Reduce cash/provider clearing and refund liability/settlement balance according to the approved refund workflow; link to original sale and payment |
| Discount | Reduce the appropriate sales value/tax base using the immutable discount allocation snapshot and approved tax treatment |
| Stock adjustment | Record inventory value change and the approved gain/loss or variance account with reason and approver |
| Cash shift variance | Record only after counted cash is reviewed and approved; preserve the original shift calculation and variance explanation |

Do not assume that the table determines whether a sale is recognized at order, fulfillment, payment or another event. That timing must be specified and approved by the accountant for the business's actual operating and tax model.

## 5. Atomicity, idempotency and concurrency

- For an event that changes operational state and creates a journal entry, commit both in one PostgreSQL transaction whenever both are local database writes.
- Use deterministic lock ordering and row-level locks for mutable source records and account/period controls.
- Enforce unique (`business_id`, `source_type`, `source_id`, `source_event_key`) or an equivalent source-posting key to prevent duplicate posting.
- Same idempotency key plus same canonical payload returns the original posting result. Same key with a different payload is rejected as a conflict.
- Do not perform M-Pesa, tax-provider or other network calls inside the ledger transaction.
- Use a transactional outbox for post-commit external work. Consumers must be idempotent.
- If commit outcome is uncertain, resolve by reading the durable idempotency/source-posting record before retrying.
- Use NUMERIC/decimal calculations and the approved rounding specification; never binary floating point for money.
- Enforce business isolation in every query, unique key and foreign-key relationship.

## 6. Reporting model

Reports should derive from posted journal lines and link back to source records for drill-down. Operational dashboards may show provisional/pending values but must label them clearly and must not mix them into posted-ledger totals.

Minimum reporting concepts:
- account balances and trial balance for a selected period;
- income and expense summary;
- balance sheet view, subject to approved account mapping;
- cash and provider-clearing reconciliation;
- sales, tax, refunds and discounts reconciled to source transactions;
- inventory valuation and COGS reconciled to inventory movements;
- supplier balances and payment reconciliation;
- journal listing with source-document drill-through;
- unposted, failed and reversed posting exceptions.

The system must not label a report as a statutory financial statement until its account mappings, accounting policies and tax treatment have been reviewed and approved.

## 7. Permissions and controls

- Cashiers may create permitted operational transactions but cannot edit or delete posted journal entries.
- Managers' approved operational permissions do not automatically grant chart-of-accounts administration, period closing or manual journal authority.
- Owner controls account-template activation, accounting configuration and privileged ledger permissions, subject to the final role matrix.
- Manual journals, if enabled, require a documented permission, reason, balanced lines and audit record; consider maker-checker approval.
- Period close, reopen, backdating and post-close adjustment authority require explicit owner policy and accountant review.
- Every posting, reversal, failed posting, account change and privileged action must be auditable.
- Exports must be permission-checked and audited.

## 8. Failure handling and reconciliation

- A failed posting must not leave a completed sale, accepted receipt or paid refund in a misleading half-posted state.
- Where atomic posting is not possible because an external confirmation arrives asynchronously, preserve the provider event and operational state, then post through an idempotent local transaction.
- Provide an exception queue for unposted source events, unbalanced draft entries, missing account mappings and reconciliation differences.
- Never silently discard a failed posting or auto-create an arbitrary suspense account without an approved policy.
- Reconciliation must compare operational source totals, ledger totals and provider/bank settlement evidence.
- Corrections use linked reversal and replacement entries, preserving the original entry and full audit history.

## 9. Acceptance criteria

1. A posted entry cannot be saved unless it has at least two valid lines and debits equal credits.
2. A posted line cannot be edited or deleted through API or direct application workflows.
3. Duplicate delivery of the same source event produces exactly one posted journal entry.
4. Reuse of an idempotency key with a different payload is rejected.
5. Operational transaction and local journal posting either both commit or both roll back where the design requires atomicity.
6. Closed-period posting is rejected unless an approved adjustment policy explicitly permits it.
7. Every journal entry can be traced to its source transaction and actor/system event.
8. Refund, return, discount, tax and inventory-cost reversals preserve the original snapshots and reconcile to the approved posting rules.
9. Tenant-isolation tests prove one business cannot read or post against another business's accounts or journal lines.
10. Reconciliation reports expose missing, duplicate, failed and mismatched postings.
11. Financial reports distinguish posted values from pending/unconfirmed operational values.
12. Accountant-reviewed examples become executable acceptance tests before production use.

## 10. Open accounting decisions and release gates

The following remain open despite selection of the double-entry model:
- accountant-approved chart of accounts and account hierarchy;
- opening balances and migration/cutover approach;
- accounting basis and revenue-recognition timing;
- tax accounts, tax-inclusive/exclusive posting and eTIMS reconciliation;
- inventory receipt accrual, supplier invoice matching and landed-cost treatment;
- M-Pesa clearing, settlement timing, fees, reversals and refund treatment;
- returns, partial refunds, discounts and rounding residuals;
- stock variance, damaged goods, shrinkage and write-off treatment;
- fiscal year, accounting period close, reopen and adjustment policy;
- manual journal authority and maker-checker controls;
- statutory reporting and retention obligations.

**Production gate:** Do not represent the ledger as accountant-approved, tax-compliant or production-ready until these matters are reviewed and signed off by the appropriate qualified professionals and tested against the actual business workflow.

## 11. Phase 2 boundary

This document is retained as a future target architecture only. It must not be interpreted as a requirement to build journal tables or debit/credit posting in the initial release. Phase 2 requires completion of the source-linked operational model, a migration/cutover design, accountant approval, reconciliation evidence and separate explicit owner authorization. It does not authorize application code, database migrations, opening-balance import, live payment/tax integration or deployment.
