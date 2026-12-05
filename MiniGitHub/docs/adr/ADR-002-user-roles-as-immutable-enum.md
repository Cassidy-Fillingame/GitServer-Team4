# ADR-002: User roles as an immutable enum

**Status:** Accepted (covers USER-01, USER-02)

## Context
There are exactly two roles, and USER-02 says the role is set at account creation.

## Decision
`Role` is an enum on the `User` entity with a private setter, set only in `User.Create`. It is stored as a string. No API endpoint changes a role.

## Alternatives considered
A Roles table with permissions: unnecessary for two fixed roles. It would be justified if roles needed configurable permissions (cf. IAM-06 in the full ECU requirements).

## Consequences
+ Prevents privilege escalation; the rule lives in one place.
+ Adding TA or Administrator later means adding enum values.
- Changing a role would require a deliberate new requirement and code change.
