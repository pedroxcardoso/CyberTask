# ADR-003: Optimistic Updates for Card Drag & Drop

## Status
Accepted

## Context
Card drag & drop on the Kanban board needs to feel instantaneous. Waiting for an HTTP round-trip
before updating the UI introduces visible lag that breaks the interactive feel of the board,
especially in a real-time collaborative context where multiple users may be acting simultaneously.

## Decision
Apply card position changes immediately in the Vuex store as soon as the user drops a card,
then confirm or roll back the change based on the API response.

## Consequences
**Positive:**
- Instant visual feedback makes drag & drop feel native and responsive
- Aligns naturally with the real-time collaborative UI model where state changes are expected to
  propagate and occasionally conflict
- Reduces perceived latency regardless of network conditions

**Negative:**
- Temporary UI inconsistency is possible if the server rejects the move (e.g., permission error,
  concurrent conflicting move)
- Rollback logic must be maintained in the Vuex store, adding complexity

**Accepted trade-off:** Rollback is implemented in the store. The undo token returned by the API
is treated as the authoritative final state; if the server rejects the move, the previous card
order is restored and an error toast is shown to the user.
