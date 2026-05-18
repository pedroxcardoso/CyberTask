# ADR-007: In-Memory Presence Service

## Status
Accepted

## Context
Boards need to display which users are currently online and show an "is typing" indicator on
cards. This requires per-connection tracking that maps SignalR connection IDs to user identities
and the boards they are viewing. Options evaluated included Redis-backed presence and an
in-process singleton.

## Decision
Implement a singleton `PresenceService` backed by `ConcurrentDictionary<string, ...>` living
in the ASP.NET Core process — no external store.

## Consequences
**Positive:**
- Zero latency for presence lookups — data lives in the same process as the SignalR hub
- No external infrastructure dependency (no Redis, no database table for presence)
- Thread safety is handled with `ConcurrentDictionary` and fine-grained locking per board's
  connected-user set, keeping contention minimal

**Negative:**
- Presence state is lost entirely on server restart; reconnecting clients re-register, but
  there is a brief window where the board appears empty
- Does not work correctly across multiple server instances — each instance maintains its own
  isolated presence map, leading to inconsistent online indicators in a multi-node deployment

**Accepted trade-off:** Loss on restart and single-server limitation are acceptable for a
portfolio project deployed on a single instance. A Redis pub/sub backplane (already listed in
the roadmap for the SignalR hub) is the documented upgrade path that would also solve presence
consistency in a multi-server scenario.
