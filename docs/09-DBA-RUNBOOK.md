# DBA Runbook | SQL Server
DBA is a responsibility, not an additional named group member. Surya proposed liaison; team appoints a DBA with authorized SQL access. Developers propose schema; DBA reviews/executes. SQL Server 2019+ proposal, database `DiTakel_Training`, separate `DiTakel_Test_<runId>` disposable DB. API only receives connection string via user-secrets/env. Web has no SQL credential. Use Encrypt=True and trusted cert, no blanket TrustServerCertificate in baseline. Windows Integrated Security preferred where available; otherwise dedicated restricted login. Never commit credentials.

| Script | Owner | Content / gate |
|---|---|---|
| 001_schema.sql | DBA + foundation | create schema/tables after database selection guard |
| 002_constraints_indexes.sql | DBA + foundation | FKs, check, unique, rowversion, covering indexes as needed |
| 003_seed_demo.sql | DBA + Agung | six fictional users, dealers, products; idempotent no live data |
| 004_verify.sql | DBA | read-only object/constraint/seed checks |
| 005_permissions.sql | DBA | runtime role/grant by table, audit append only; separate maintenance principal |
| 006+_<ticket>.sql | relevant developer + DBA | additive reviewed changes, assigned sequence; never edit applied version |

All scripts generated at F0, not included as executable SQL in this documentation kit. Use `docs/02-DATABASE.md` as logical schema. SQL scripts are deployment truth; EF mapping must match. DBA creates empty named training DB manually using approved procedure; scripts guard `DB_NAME()` and environment, `SET XACT_ABORT ON`, TRY/CATCH, transactions per version and dbo.SchemaVersions (version/hash/applied UTC); skip already applied matching version; mismatch abort. Never DROP or reseed automatically. No EF Database.Migrate/EnsureCreated at app startup. SQL permissions grant select/insert/update only where necessary, no db_owner, ALTER, DROP, history/audit UPDATE/DELETE. Test denies direct DDL. Backup before migration, restore rehearsal only separate training DB, verify backup access controls.

## Tables ownership
Auth/Identity: auth.Dealers, Users, OtpChallenges, RateLimitEvents, Sessions (foundation Dicky + Agung). Catalog: catalog.Products (Andry). Order: sales.Orders, OrderItems, OrderHistory (shared Andry/Dicky/Farrel, changes by maintainer). Logistics: logistics.Shipments (Farrel). Audit: audit.Events (foundation). Runtime permissions support one API service; logical schemas are not per-role authorization. Shared status transitions in domain/API, not in individual controllers.

## Handoff checklist
Confirm server/version/collation, training DB name, runtime identity, TLS, port/firewall, permissions, schema versions, six accounts, index/constraint validation and concurrency tests. Record sanitized command/output, no server names/passwords in shared evidence. Send API connection setup out of band. Restore/test only with explicit user permission; agent generates scripts but does not execute against user's server. Record DBA approval in PROGRESS. Unknown DBA identity and SQL instance are blockers for actual execution.
