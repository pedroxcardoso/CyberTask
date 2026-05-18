# ADR-001: Use SignalR for Real-Time Communication

## Status
Accepted

## Context
The application requires real-time updates for card moves, user presence (online avatars, "is typing"),
activity feed, and notifications across all connected clients in a board.

## Decision
Use ASP.NET Core SignalR over raw WebSockets, Server-Sent Events (SSE), or polling.

## Consequences
**Positive:**
- Automatic transport negotiation (WebSocket → SSE → Long Polling fallback)
- Hub abstraction simplifies group-based broadcasting (`board-{id}` groups)
- Seamless integration with ASP.NET Core DI and JWT auth middleware

**Negative:**
- Requires sticky sessions or Redis backplane when scaled horizontally
- Adds `@microsoft/signalr` dependency to the frontend (~50 KB)

**Accepted trade-off:** Horizontal scaling is not in scope for this portfolio project.
