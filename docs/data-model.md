# Data model

The schema is defined by the Entity Framework Core model: entities in `src/FatturaFacile.Domain`, mapping in
`src/FatturaFacile.Infrastructure/Persistence` (`ApplicationDbContext`, `Configurations`, `Migrations`). It runs on
SQLite (development and tests) and PostgreSQL.

## Multi-tenancy

One shared database with a `tenant_id` column. Entities opt in through marker interfaces
(`FatturaFacile.Domain.Primitives`):

| Interface | Rows visible to a query |
| --- | --- |
| `ITenantEntity` | Active tenant only; none without an active tenant. |
| `IGlobalRecordEntity` | Active tenant plus global rows (`tenant_id` null); only global rows without an active tenant. Global rows are written only by platform administrators or a system scope. |
| `ITenantlessRecordEntity` | Like `ITenantEntity`, but may be created without a tenant (such rows are hidden from all tenants). |

- The named query filters `Tenant`, `Company` (`ICompanyEntity`) and `SoftDelete` enforce this and can be bypassed one
  by one with `IgnoreQueryFilters`.
- `TenantStampingInterceptor` fills `tenant_id` on insert and rejects cross-tenant inserts and tenant changes.
- The request tenant comes from the `X-Tenant-Id` header (see [Tenant context](../README.md#tenant-context)). When the
  header is not required and is missing, the user's preferred or oldest active membership is used.
- Unique business keys of tenant data include the tenant in the index.

## Keys

Entities deriving from `BaseEnterpriseEntity` use a `Guid` UUIDv7 identifier (`Guid.CreateVersion7()`), which cannot
change once saved.

## Naming

Table and column names are `snake_case`: tables are named in the entity configurations, columns by
`NamingConventions.ApplySnakeCaseColumns`.

## Deletion

- Removing an `ISoftDeletable` entity (every `BaseEnterpriseEntity`) through the context only sets `deleted_at` and
  `deleted_by`; the `SoftDelete` filter then hides the row.
- Foreign key delete behaviour is set per relationship in the configurations. It applies to hard deletes only, and many
  relationships cascade, so do not rely on the database to protect referenced records from a hard delete.
