# ADR-0003: JWT authentication with a custom User and PasswordHasher

- **Status:** Accepted
- **Date:** 2026-12-03

## Context

Basira is an API with no frontend of its own. It can be called by any client
(SPA, mobile, Postman). It is multi-tenant: every request must be tied to one
organization, and a user must never reach another organization's data.
The Identity module already has its own `User` entity and its own schema
(see ADR-0001).

## Decision

1. **JWT bearer tokens** for authentication. The client sends
   `Authorization: Bearer <token>` on every request.
2. **Keep our own `User` entity** and use only `PasswordHasher<T>` from
   ASP.NET Core Identity for hashing passwords. We do not write our own
   hashing algorithm.
3. **The organization comes from the token.** The token carries an `org_id`
   claim, and the API reads the organization from it, never from the request
   body or URL, because the client cannot change a signed token.

## Alternatives considered

- **Cookie authentication:** fits best when a frontend lives on the same
  domain. Basira is a standalone API, so bearer tokens fit better.
- **Full ASP.NET Core Identity:** brings its own tables and user model, which
  would conflict with our domain `User` and the module's schema. It is worth
  learning separately, but not a fit here.
- **External provider (Auth0, Keycloak):** production-grade, but adds an
  external dependency and hides the concepts this project is meant to teach.

## Consequences

**Positive**
- Stateless: the server does not store sessions.
- Works with any client.
- Tenant isolation comes from a signed value that the client cannot change.

**Negative**
- A token stays valid until it expires. If a user is deactivated, their
  existing token keeps working until expiry. To be addressed (short token
  lifetime, refresh tokens, or checking `IsActive`) when auth is implemented.
- Implementing token issuing and validation correctly is our responsibility.