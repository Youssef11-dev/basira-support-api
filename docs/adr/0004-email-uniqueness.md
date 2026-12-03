# ADR-0004: User email is unique across the whole system

- **Status:** Accepted
- **Date:** 2026-12-03

## Context

Users sign in with email and password, and the organization comes from the
token (ADR-0003). At login time the API must find exactly one user from the
email alone.

## Decision

`users.email` has a unique index across all organizations. One email belongs
to one user in one organization.

## Alternatives considered

- **Unique per organization `(OrganizationId, Email)`:** lets one person have
  separate accounts in several organizations, but login becomes ambiguous and
  needs the organization as extra input (e.g. a subdomain or org slug).
- **Global user with memberships:** one user, many organizations, a role per
  membership. Most flexible, but adds a new entity, an org-switch step at
  login, and token reissuing. Deferred; can be revisited later.

## Consequences

**Positive**
- Simple login: email + password.
- The token's `org_id` comes straight from the user.

**Negative**
- A customer of two organizations needs two different emails.