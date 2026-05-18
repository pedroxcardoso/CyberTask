# ADR-004: Soft Delete for Boards, Cards, and Comments

## Status
Accepted

## Context
Boards, cards, and comments can be deleted by their owners. Maintaining an audit trail and
enabling potential recovery of accidentally deleted items were identified as desirable
properties for the data model.

## Decision
Add a `DeletedAt` nullable timestamp column to the Board, Card, and Comment entities.
Use EF Core global query filters on each entity to automatically exclude soft-deleted records
from all queries without requiring callers to add explicit filters.

## Consequences
**Positive:**
- Recovery of deleted items is possible without a separate backup mechanism
- Audit history is preserved in the BoardActivity log, which references entities by ID
- The global query filter makes the soft-delete behavior transparent to all application queries
  by default, reducing the risk of accidentally exposing deleted data

**Negative:**
- Table rows accumulate over time, increasing storage and index size
- Admin or recovery flows must explicitly call `IgnoreQueryFilters()` to access deleted records,
  which requires awareness of the pattern among contributors

**Accepted trade-off:** Table bloat is acceptable at portfolio scale. A background cleanup job
that permanently removes records deleted more than N days ago is listed in the roadmap.
