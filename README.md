# Basira

AI-assisted, multi-tenant support platform API built with ASP.NET Core (.NET 10).

![CI](https://github.com/Youssef11-dev/basira-support-api/actions/workflows/ci.yml/badge.svg)

> **Status:** in development. Phase 0 (foundation) is done: solution structure,
> architecture tests, CI. Features below are **planned**, not implemented yet.

## Planned features

- Multi-tenant organizations with role-based access
- Support tickets with a defined lifecycle
- Knowledge base: document upload and background processing
- AI-suggested replies grounded in company documents, with sources
- Notifications

## Architecture

A modular monolith: one deployable app, split into modules with enforced
boundaries. See [ADR-0001](docs/adr/0001-modular-monolith.md).

```mermaid
flowchart TD
    Host --> Identity
    Host -.-> Tickets
    Host -.-> KnowledgeBase
    Host -.-> AiAssistant
    Host -.-> Notifications
```

Solid arrows are implemented, dashed arrows are planned.

## Tech stack

- ASP.NET Core Web API, C#, .NET 10
- Entity Framework Core with PostgreSQL
- xUnit and NetArchTest for tests
- GitHub Actions for CI

## Getting started

Prerequisites: .NET 10 SDK, PostgreSQL.

```bash
git clone https://github.com/Youssef11-dev/basira-support-api.git
cd basira-support-api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=basira_dev;Username=postgres;Password=<your-password>" --project src/Host
dotnet run --project src/Host
```

Then open `/health` on the URL printed in the console. It should return `Healthy`.

## Running tests

```bash
dotnet test
```

## Project structure

```
src/
  Host/            composition root (Program.cs)
  BuildingBlocks/  shared abstractions
  Modules/
    Identity/      Domain, Application, Infrastructure, Contracts, Api
tests/
  Architecture.Tests/
docs/
  adr/             architecture decision records
```

## Roadmap

- [x] Phase 0: foundation (structure, architecture tests, CI)
- [ ] Phase 1: Identity and Tickets
- [ ] Phase 2: production concerns (background jobs, caching, observability)
- [ ] Phase 3: knowledge base and AI assistant
- [ ] Phase 4: polish and deployment