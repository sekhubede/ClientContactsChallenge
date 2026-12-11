# ADR 0001: Use Dapper with hand-written SQL, not Entity Framework Core

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

The app needs data access for three tables (`Clients`, `Contacts`, `ClientContacts`) and about a dozen queries: two lists with link counts, linked and not-linked lookups for each side, inserts, updates, and link/unlink.

The challenge is judged on **SQL knowledge**: table structure, constraints and indexing. The schema and queries should be visible and easy to defend, and the queries must actually use the indexes the schema defines.

The schema already exists as a hand-written script (`database/schema.sql`) with named constraints, a composite primary key and covering indexes.

## Decision

Use **Dapper** on top of `Microsoft.Data.SqlClient`. Every query is written in SQL inside a repository method (`Data/*Repository.cs`), and Dapper maps the results to C# records. The database is created from `schema.sql`, not from code-first migrations.

## Options considered

| | Dapper + hand-written SQL | EF Core (code-first) |
|---|---|---|
| SQL visibility | Every statement is in the code and can be reviewed | SQL is generated; you read it from logs |
| Schema ownership | `schema.sql` is the single source of truth | The C# model plus migrations are the source; `schema.sql` would duplicate it |
| Control over queries | Full: `LEFT JOIN` + `COUNT`, `NOT EXISTS`, `OUTPUT INSERTED` | LINQ translation; usually good, sometimes surprising |
| Boilerplate | A connection and a query per method | Very little: DbContext, LINQ |
| Change tracking, migrations | None, done by hand | Built in |
| Fit for a three-table app | Good | Good, but more setup than the problem needs |

## Consequences

**Good**

- An assessor can read each query next to the index it relies on.
- Constraint violations (`UQ_Clients_ClientCode`, `UQ_Contacts_Email`) come back as `SqlException` with the constraint name, which the services handle directly.
- One less abstraction to explain.

**Bad, accepted**

- Schema changes are manual: edit `schema.sql`, then update the queries. There is no migration history. If the schema starts changing often, add a migration tool (e.g. DbUp) or revisit EF Core.
- Column-to-property mapping is by name. A renamed column breaks at run time, not at compile time. Today only manual testing of the UI flows would catch this; database integration tests would be the next step.
- Every query must be parameterised by hand (`@clientId`). Dapper makes that the easy path, but nothing forces it.

## When to revisit

Revisit this decision if the domain grows to many entities with rich relationships, if many developers change the schema, or if change tracking (load, modify, save a graph) becomes common. EF Core would then pay for its setup.
