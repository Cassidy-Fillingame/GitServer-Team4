# API

## Get submissions for an assignment

`GET /api/submissions?assignmentId={guid}`

Requires a valid bearer token with the `Instructor` role. The API reads the standard `role` claim; issuer and audience are configured through `Authentication:Authority` and `Authentication:Audience`.

Returns `200 OK` with a JSON array containing `submissionId`, `studentName`, `submittedAtUtc`, `status`, and `content`. All records associated with the assignment are included, including drafts; drafts have a `null` submission date.

Returns `401 Unauthorized` when unauthenticated, `403 Forbidden` when the caller lacks the Instructor role, and `404 Not Found` when the assignment does not exist. An existing assignment with no submissions returns `200 OK` with an empty array.

See `AssignmentSubmissions.Api/Submissions.http` for a REST Client request.

## Get assignments for the instructor selector

`GET /api/assignments`

Requires a valid bearer token with the `Instructor` role. Returns `200 OK` with assignment `assignmentId` and `title` values ordered by title.

The Blazor UI consumes both endpoints; see the configuration and run instructions in `README.md`.

## Mark a submission as reviewed

`POST /api/submissions/{submissionId}/review`

Requires a valid bearer token with the `Instructor` role. Returns `204 No Content` after persisting the `Reviewed` status. Repeating the request for an already reviewed submission also returns `204 No Content`. Returns `404 Not Found` when the submission does not exist and `401 Unauthorized`/`403 Forbidden` when the caller is not an authenticated instructor.

The UI displays a confirmation and reloads the selected assignment's submissions after a successful review. See `AssignmentSubmissions.Api/Submissions.http` for a REST Client request.

## Get submission history

`GET /api/submissions/{submissionId}/history`

Requires a valid bearer token with the `Instructor` role. Returns `200 OK` with history event objects containing `submissionHistoryEventId`, `eventType`, `timestampUtc`, and `description`, ordered chronologically by UTC timestamp. A submission with no recorded events returns an empty list; an unknown submission returns `404 Not Found`.

The UI opens the History action for a submission in a chronological timeline. Submission creation with a recorded submitted date and later review or content modification generate lifecycle events.
