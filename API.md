# API

The API uses ASP.NET Core Minimal APIs and exposes OpenAPI at `/openapi/v1.json` in Development.

## List active assignments

`GET /api/assignments`

Returns all assignments whose due date is at or after the current UTC time, ordered by due date ascending and then assignment ID. An assignment due exactly at the time of the query is still active. The endpoint returns `200 OK` with an empty JSON array when no assignments are active. It does not paginate and follows the current API scaffold's unauthenticated convention.

Each item includes its assignment ID, name, description, and due date.

## Get an assignment

`GET /api/assignments/{assignmentId:guid}`

Returns the assignment for the specified identifier.

- `200 OK` returns the assignment.
- `404 Not Found` is returned if the identifier is not a valid route GUID or no assignment exists.

## Create an assignment

`POST /api/assignments`

Creates and persists an assignment.

### Request

```json
{
  "name": "Sprint Retrospective",
  "description": "Review the team's progress and document improvement actions.",
  "dueDate": "2026-12-18T17:00:00-05:00"
}
```

`name` and `description` are required, must not be blank or whitespace-only, and are limited to 200 and 4,000 characters, respectively. Assignment names must be unique after trimming surrounding whitespace and ignoring case; the submitted name is retained for display. `dueDate` must be a valid ISO 8601 timestamp with an explicit UTC offset (`Z` or `+/-HH:mm`). PostgreSQL stores the represented instant in UTC, so responses use a zero offset.

### Responses

- `201 Created` returns the created assignment and a `Location` header that resolves through `GET /api/assignments/{assignmentId:guid}`.
- `400 Bad Request` returns validation problem details for missing, blank, oversized, or invalid request fields.
- `409 Conflict` returns Problem Details when another assignment already uses the same name after trimming and case normalization.
- Unexpected server errors use the framework's Problem Details response.

Example `201` response:

```json
{
  "assignmentId": "c70fb2d3-68ad-45d0-96d2-8feb69ad5747",
  "name": "Sprint Retrospective",
  "description": "Review the team's progress and document improvement actions.",
  "dueDate": "2026-12-18T22:00:00+00:00"
}
```

The current API scaffold has no authentication or role-based authorization configured; this endpoint follows that existing convention.
