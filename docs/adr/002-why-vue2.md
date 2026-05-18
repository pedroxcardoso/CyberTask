# ADR-002: Use Vue 2 as the Frontend Framework

## Status
Accepted

## Context
The portfolio project required a reactive SPA framework capable of supporting a Kanban board with
drag & drop, real-time updates via SignalR, and dynamic theme switching. Options evaluated were
Vue 3, React, Angular, and Vue 2.

## Decision
Use Vue 2 with Vuex 3 and Vue Router 3, rather than Vue 3, React, or Angular.

## Consequences
**Positive:**
- The Composition API is not necessary for this level of complexity; the Options API is more readable
  and approachable for a portfolio codebase
- Vuex 3 is a mature, stable state management solution with well-understood patterns
- The SortableJS / vue-draggable ecosystem is better tested and more widely documented for Vue 2
- Faster initial setup without the migration overhead of Vue 3's breaking changes

**Negative:**
- Vue 2 reached End of Life in December 2023 and no longer receives security updates
- Migration to Vue 3 is non-trivial due to breaking changes in reactivity, the removal of filters,
  and the Composition API shift

**Accepted trade-off:** EOL status is acceptable for a portfolio/demo project. A migration path to
Vue 3 is documented in the roadmap and the component boundaries are kept clean to facilitate
a future incremental migration.
