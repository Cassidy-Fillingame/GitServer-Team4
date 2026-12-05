# ADR-001: Layered architecture

**Status:** Accepted

## Context
The project must show separation of concerns across Presentation, Application, Domain, and Infrastructure.

## Decision
Four projects with inward-pointing dependencies: Api -> Infrastructure -> Application -> Domain. The Application layer defines repository interfaces; Infrastructure implements them.

## Consequences
+ Business rules are testable without a database or HTTP.
+ Persistence can be swapped without touching rules.
- More projects and mapping code than a single-project app.
