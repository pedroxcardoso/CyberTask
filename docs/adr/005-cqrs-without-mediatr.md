# ADR-005: CQRS Without MediatR

## Status
Accepted

## Context
Business logic needs to be decoupled from controllers to keep them thin and to make complex
operations testable in isolation. Several operations — MoveCard, CreateSprint, GetBurndown —
are complex enough to justify a dedicated class per use case. The team evaluated using the
MediatR library as a CQRS dispatcher versus implementing a lightweight manual approach.

## Decision
Use plain C# Command and Query handler classes registered and injected via ASP.NET Core's
built-in DI container, without introducing the MediatR library.

## Consequences
**Positive:**
- No additional third-party dependency; the project remains easier to understand and debug
- Request and response types are plain C# records — no IRequest<T> marker interfaces required
- Handler classes are directly instantiable in unit tests without MediatR infrastructure
- The pattern is explicit and traceable: controller → handler → repository

**Negative:**
- No built-in pipeline behavior support (logging, validation middleware, performance tracking)
  that MediatR's IPipelineBehavior<,> provides out of the box
- Each command handler must wire up cross-cutting concerns (validation, logging) manually
  or through explicit decorator registration

**Accepted trade-off:** Pipeline behaviors can be added incrementally using the Decorator pattern
over the handler interfaces. The overhead of MediatR's abstractions is not justified at this
scale, and keeping dependencies minimal is a deliberate choice for a portfolio project.
