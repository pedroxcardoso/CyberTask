# ADR-006: Local File Storage for Card Attachments

## Status
Accepted

## Context
Cards support file attachments as part of the feature set. A storage backend was needed for
the MVP. Options evaluated included Azure Blob Storage, AWS S3, and local filesystem storage.

## Decision
Store uploaded files in the `wwwroot/uploads/` directory on the local filesystem and serve
them as static files via ASP.NET Core's static file middleware.

## Consequences
**Positive:**
- Zero infrastructure cost and no cloud account or credentials required
- Works fully offline and in local development without any additional configuration
- Simple implementation: write to disk, return a relative URL, serve statically

**Negative:**
- Does not scale horizontally — files are tied to a single server instance's disk
- No CDN distribution or geographic replication
- Files are permanently lost if the server disk is wiped without a backup

**Accepted trade-off:** These limitations are acceptable for a portfolio and demo deployment
running on a single server. The file storage logic is abstracted behind an `IFileStorageService`
interface, making a swap to Azure Blob Storage or S3 straightforward without changes to
calling code.
