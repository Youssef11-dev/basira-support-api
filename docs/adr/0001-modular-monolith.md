# ADR-0001: Modular Monolith with Clean Architecture per module

- **Status:** Accepted
- **Date:** 2026-11-29

## Context

Basira is a multi-tenant support platform with a knowledge base and
AI-assisted replies. It is built by a single developer. The system has several
distinct business areas (identity, tickets, knowledge base, AI assistant,
notifications) that should stay separate as the codebase grows, without paying
the operational cost of running many services.

## Decision

Build one deployable application (the Host) composed of modules.

- Each module has its own layers: Domain, Application, Infrastructure,
  Contracts and Api.
- Each module has its own DbContext and its own database schema.
- Modules talk to each other only through Contracts (public interfaces and
  events), never through another module's internals or tables.
- Architecture tests fail the build when these rules are broken.

## Alternatives considered

- **Single set of layers (plain Clean Architecture):** simpler, but boundaries
  between business areas are not enforced and tend to erode.
- **Microservices:** independent deployment and scaling, but adds networking,
  distributed data and deployment complexity that a single developer does not
  need yet.

## Consequences

**Positive**
- Clear boundaries, enforced by the compiler and by architecture tests.
- A module can be extracted into a separate service later.
- Good practice for Clean Architecture and dependency rules.

**Negative**
- More projects and boilerplate per module.
- No foreign keys across modules; consistency between modules goes through
  Contracts or events.
- The rules are only as strong as the tests that check them.