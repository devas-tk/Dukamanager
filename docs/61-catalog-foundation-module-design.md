# 61 — Catalog Foundation Module Design

**Status:** Engineering design for the first business-domain module.  
**Scope:** Business/location reference records, categories, units of measure and product master records.  
**Excluded:** Authentication/authorization endpoints, product pricing APIs, promotions, stock balances, batches, purchasing, sales, offline acceptance and production migrations.

## Purpose and sequencing

The catalog is the first business-domain foundation because purchasing, inventory, pricing and POS transactions all refer to stable product identities. This milestone establishes validated domain objects and EF Core mappings without exposing unauthenticated product-management endpoints.

DEC-004 identity/security decisions remain gated. No catalog HTTP commands or queries are exposed in this milestone.

## Scope and invariants

- A business is the tenant root; each shop location belongs to one business.
- Products and categories are business-scoped, not location-scoped. Inventory balances, batches and normal price versions are location-scoped.
- Cross-entity relationships carrying business scope use composite foreign keys.
- Categories have a required business, a name up to 120 characters and optional same-business parent. Root names are unique per business; child names are unique per parent/business. Self-parenting and cycles are prohibited. Reparenting later requires transaction-safe cycle validation under a business-scoped lock.
- Category archival never deletes products.
- Units of measure are controlled global reference data, not freely created by shop users. Codes are unique and are not repurposed; referenced units are deactivated, not deleted.
- Each product has one base unit. Alternate units/conversions are a separate versioned design. Conversion means entered quantity multiplied by factor-to-base; units must have compatible dimensions.
- Product SKU is required, trimmed, 1–80 characters and unique within a business. Barcode is optional, trimmed, 1–128 characters, unique within a business when present, and preserves leading zeroes.
- Product name is required, trimmed and at most 200 characters. Description is optional.
- Reorder level is a non-negative decimal expressed in base units.
- Expiry tracking requires batch tracking. Products are archived, not hard-deleted after reference.
- Normal selling price is not a mutable product field; it belongs to the effective-dated product_price_versions model in documents 13 and 22.
- Product creation does not create stock or valuation. Stock appears only through accepted inventory workflows.

## Persistence direction

Implement businesses, shop_locations, categories, units_of_measure and products as described in document 13. Enforce composite tenant foreign keys, root/child category uniqueness with separate partial indexes, unique business/SKU, partial unique business/barcode, product/base-unit FK, and the check constraint NOT track_expiry OR track_batch. Use restrictive deletion behavior.

No migration is generated until the entity mappings and tests are reviewed together.

## Security and API boundary

No catalog endpoint is introduced. DEC-004 and the role/permission matrix must be implemented before product/category APIs are exposed. Future endpoints derive business scope from the authenticated server-side principal; clients cannot choose arbitrary business IDs.

## Acceptance criteria

1. Domain validation covers required fields, maximum lengths, normalized currency/unit codes and non-negative reorder level.
2. Expiry tracking without batch tracking is rejected.
3. PostgreSQL integration tests prove cross-business references are rejected.
4. Root and sibling category uniqueness works with nullable parent IDs.
5. Category cycle prevention is concurrency-safe when reparenting is implemented.
6. Product creation creates neither inventory nor a selling price.
7. Unit definitions cannot be hard-deleted once referenced.
8. No API is exposed before authentication/authorization gates close.

This design does not approve pricing, promotions, inventory movements, batches, sales, offline sale acceptance, permission expansion, production migrations or deployment.
