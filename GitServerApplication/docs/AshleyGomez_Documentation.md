# Ashley Gomez – Assignment Acceptance and Submission Tracking

## 1. Overview

My responsibility in this project is Assignment Acceptance and Submission Tracking. These features allow students to accept assignments, create an associated repository record, and submit their work using a repository URL.

The system also records submission timestamps, maintains submission history, and identifies whether a submission was completed before or after the assignment due date.

The implementation uses C# and ASP.NET Core and follows the layered architecture established by the project.

## 2. Assigned Functional Requirements

### Assignment Acceptance

**ACC-01: Accept Assignments**

Students shall be able to accept available assignments.

**ACC-02: Create Repository Record**

When a student accepts an assignment, the system shall create a repository record associated with that student and assignment.

**ACC-03: Prevent Duplicate Acceptance**

The system shall prevent a student from accepting the same assignment more than once.

### Submission Tracking

**SUB-01: Submit Repository URL**

Students shall be able to submit a repository URL for an accepted assignment.

**SUB-02: Record Submission Timestamp**

The system shall record the date and time when a submission is received.

**SUB-03: Allow Multiple Submissions**

Students shall be allowed to submit work multiple times. Previous submissions shall be retained in the submission history, and the most recent submission timestamp shall be identifiable.

**SUB-04: Identify Early and Late Submissions**

The system shall compare the submission timestamp with the assignment due date and identify whether the submission occurred before or after the deadline.

## 3. Proposed Class Design

The following classes are proposed to support these requirements:

| Class | Responsibility |
|---|---|
| Repository | Represents the repository associated with a student and assignment. |
| Submission | Represents an individual submission, including its URL and timestamp. |
| AssignmentAcceptanceService | Coordinates assignment acceptance and prevents duplicate acceptance. |
| SubmissionService | Coordinates submission creation and submission history. |

## 4. Layered Architecture Responsibilities

The implementation follows the project's layered architecture.

### Domain Layer

The Domain layer contains the core business entities and rules.

Proposed classes:
- Repository
- Submission

### Application Layer

The Application layer coordinates the assignment acceptance and submission workflows.

Proposed services:
- AssignmentAcceptanceService
- SubmissionService

### Infrastructure Layer

The Infrastructure layer handles database persistence and asynchronous processing.

Responsibilities include:
- Saving repository records.
- Saving submission records.
- Processing assignment acceptance events through a background worker.

### Presentation Layer

The Presentation layer provides API endpoints for student interactions.

Responsibilities include:
- Accepting assignments.
- Submitting repository URLs.
- Returning submission information.

## 5. Asynchronous Assignment Acceptance

Assignment acceptance will use asynchronous processing to separate the acceptance request from repository creation.

The proposed workflow is:

1. A student accepts an assignment.
2. The application generates an Assignment Accepted event.
3. The event is placed into a queue.
4. A background worker processes the event.
5. A repository record is created and saved.
6. The student and assignment are associated with the new repository record.

This approach separates responsibilities and allows background processing without requiring every operation to happen during the original API request.

## 6. Submission History and Deadline Tracking

Each submission will have its own record containing:

- Submission ID
- Assignment ID
- Student ID
- Repository URL
- Submission timestamp
- Submission status

Multiple submissions will be retained so that instructors can review submission history.

The system will compare each submission timestamp with the assignment due date to determine whether the submission was early, on time, or late.

The most recent submission timestamp will be available for identifying the student's latest submission.

## 7. Testing Plan

The following test cases will be used to verify the assigned requirements.

| Test | Expected Result |
|---|---|
| Student accepts an available assignment. | Assignment acceptance is recorded. |
| Student accepts an assignment a second time. | Duplicate acceptance is prevented. |
| Student accepts an assignment. | Repository record is created. |
| Student submits a valid repository URL. | Submission is recorded. |
| Student submits work multiple times. | All submissions are retained. |
| Submission is received. | Correct timestamp is recorded. |
| Student submits before the deadline. | Submission is identified as early or on time. |
| Student submits after the deadline. | Submission is identified as late. |

## 8. Summary

My portion of the project focuses on assignment acceptance and submission tracking.

These features allow students to accept assignments, associate repositories with their work, and submit multiple versions while maintaining accurate timestamps and submission history.

The implementation supports the project's layered architecture and asynchronous processing requirement while keeping business logic separate from API endpoints and database operations.