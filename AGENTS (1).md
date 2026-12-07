# AGENTS.md — Ticketing System

## Purpose
Instructions for Codex and other AI coding agents working on this ASP.NET Core Ticketing System.

Before changing code:
1. Read this file.
2. Inspect the existing implementation and reuse existing patterns.
3. For significant changes, explain the plan first.
4. Keep changes focused on the requested feature.
5. Do not introduce a new architecture or pattern unless explicitly requested.

## Project Stack
- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- Razor Views
- JavaScript
- jQuery
- AJAX
- Dependency Injection

Main entities: `User`, `Ticket`, `Comment`.

Main roles:
- Admin
- QA
- Developer
- Business Analyst (BA)

## Architecture
The project follows **Layered Architecture** and **Separation of Concerns**.

```text
Presentation Layer
Controllers / Views / Partial Views / ViewModels / JavaScript
        |
        v
Business / Service Layer
Interfaces + Services
        |
        v
Data Access Layer
Entity Framework Core / ApplicationDbContext
        |
        v
Database
SQL Server
```

Do not mix responsibilities between layers.

## Presentation Layer
Controllers must remain **thin**.

Controllers should:
- Receive HTTP requests.
- Validate request/model state.
- Read request/current-user information when appropriate.
- Call Services.
- Return View, PartialView, Redirect, JSON, or an HTTP result.

Controllers must NOT contain large business rules.

Avoid direct EF Core queries in Controllers when the operation belongs to a Service.

Views and Partial Views are responsible for presentation only.
Do not put business logic or database access in Razor Views.

## Service Layer
Business/application operations belong in Services.

Expected examples:
- `ITicketService` / `TicketService`
- `ICommentService` / `CommentService`
- `IUserService` / `UserService`

Register Services with Dependency Injection, for example:

```csharp
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<ICommentService, CommentService>();
```

Controllers should depend on interfaces when the existing project uses an interface.

Do not instantiate Services manually with `new`.

## Business Logic
Business logic belongs primarily in the Service Layer.

Examples:
- Creating a Ticket.
- Assigning a Ticket.
- Changing Ticket status.
- Validating whether a user can be assigned.
- Adding a Comment.
- Enforcing Ticket workflow rules.
- Checking whether an operation is allowed.

Ask before placing logic:

> Is this an HTTP/UI concern or a business rule?

If it is a business rule, it normally belongs in a Service.

Client-side JavaScript validation improves UX but does not replace server-side validation.

**Never trust client input.**

## Ticket Business Rules

### Statuses
```text
Open
InProgress
Resolved
Closed
```

### Priorities
```text
Low
Medium
High
Critical
```

### Roles
```text
Admin
Developer
QA
BusinessAnalyst
```

### Ticket Creation
- The creator is the currently logged-in user.
- Do not trust `CreatedByUserId` sent by the browser when the server knows the current user.
- New Tickets normally start with `Open`.
- Validate required fields.
- `AssignedToUserId` may be nullable until assignment.

### Ticket Assignment
- The assigned user must exist.
- The assigned user should be active.
- Validate any submitted assignee ID on the server.

### Ticket Status
- Status changes must follow project business rules.
- Do not place workflow rules only in Razor or JavaScript.
- The server is the source of truth.

### Comments
When adding a Comment:
- The Ticket must exist.
- Content must not be empty.
- The author is the currently logged-in user.
- Do not trust a `UserId` submitted by the browser when the server knows the current user.
- Set creation information on the server.

## User Rules
Typical User data:
- Id
- FullName
- Email
- Role
- IsActive
- CreatedDate

Preserve historical Ticket/Comment relationships.

Prefer deactivation instead of deleting a user with history:

```csharp
user.IsActive = false;
```

## Entity Framework Core
Use EF Core for persistence through the existing `ApplicationDbContext`.

Existing relationship concepts include:
- User -> Created Tickets
- User -> Assigned Tickets
- Ticket -> Comments
- User -> Comments

Keep explicit Fluent API configuration where multiple relationships between the same entities require it.

Do not change the database schema unless the feature requires it.

If schema changes are necessary:
1. Explain why.
2. Update the model/configuration.
3. Create an EF Core Migration.
4. Review the generated migration.
5. Apply it only when appropriate.

Never create unnecessary migrations.

## LINQ and Queries
Use clear LINQ and let SQL perform filtering when possible.

Use operators such as:
- `Where`
- `Select`
- `FirstOrDefault`
- `Any`
- `Count`
- `OrderBy`
- `Include`
- `ThenInclude`

Avoid unnecessary database calls.
Avoid `ToList()` before filters that can run in SQL.
Load navigation properties only when required.

## ViewModels
Use ViewModels for UI-specific data.

Examples:
- `CreateTicketViewModel`
- `TicketEditViewModel`
- `TicketDetailsViewModel`

Do not add UI-only properties to EF Entities merely to satisfy a View.

## Partial Views
Use Partial Views for reusable UI fragments.

Examples:
- `_TicketCard.cshtml`
- `_CommentCard.cshtml`
- `_TicketsList.cshtml`

They are especially useful for AJAX responses.

Return a Partial View rather than a complete page when only a fragment must be updated.

## JavaScript, jQuery, and AJAX
JavaScript/jQuery handle browser-side interaction.

AJAX may be used for:
- Adding Comments without full reload.
- Filtering Tickets.
- Loading UI fragments dynamically.

Expected flow:

```text
Browser
  |
jQuery / AJAX
  |
Controller
  |
Service
  |
EF Core
  |
SQL Server
```

Use appropriate HTTP methods.
- GET: read/filter data.
- POST: create/change data where appropriate.

Do not use GET to modify database state.

Handle loading, success, and error states.

## Session
The current educational version may use Session:

```csharp
HttpContext.Session.GetInt32("UserId");
HttpContext.Session.GetString("FullName");
HttpContext.Session.GetString("UserRole");
```

For user-owned records, obtain the current User ID on the server.

Do not trust a hidden input containing the current user's ID.

Session-based login checks are not a replacement for proper ASP.NET Core Authentication/Authorization.

## Authentication and Authorization
When proper security is implemented, prefer ASP.NET Core built-in Authentication and Authorization.

Examples:

```csharp
[Authorize]
```

```csharp
[Authorize(Roles = "Admin")]
```

Do not use a custom Action Filter as a replacement for ASP.NET Core Authorization when the built-in mechanism fits.

Do not rely only on hiding buttons in the View.
Authorization must be enforced on the server.

## Web API
When adding API endpoints:
- Follow REST principles where practical.
- Use appropriate HTTP methods.
- Return meaningful HTTP status codes.
- Prefer DTOs over exposing EF Entities directly.
- Reuse the Service Layer.
- Do not duplicate business logic between MVC Controllers and API Controllers.

Expected reuse:

```text
MVC Controller ----\
                    -> Service -> EF Core -> SQL Server
API Controller ----/
```

## DTO Rules
Use DTOs for API contracts.

Examples:
- `CreateTicketRequest`
- `UpdateTicketRequest`
- `TicketResponse`
- `CommentResponse`

Expose only fields required by the contract.

## Error Handling
Handle expected conditions clearly:
- Ticket not found.
- User not found.
- Invalid assignment.
- Empty Comment.
- Invalid ModelState.

Do not silently ignore exceptions.
Do not expose sensitive exception details to users.

For APIs, use appropriate responses such as:
- 200 OK
- 201 Created
- 400 Bad Request
- 401 Unauthorized
- 403 Forbidden
- 404 Not Found
- 500 Internal Server Error

## Naming and Code Quality
Follow existing naming conventions.
Use meaningful names.
Keep methods focused.
Avoid duplicate code.
Reuse existing Services, DTOs, ViewModels, helpers, and patterns.
Do not create abstractions without a real need.

## Codex Workflow

### 1. Understand
Inspect relevant files before editing:
- Controller
- Service interface
- Service implementation
- Entity
- ViewModel / DTO
- DbContext
- View / JavaScript
- Existing related feature

Do not assume project structure.

### 2. Plan
For a significant change, first identify:
- Files to change.
- Reason for each change.
- Business rules affected.
- Database changes, if any.

### 3. Implement
Follow the existing dependency flow:

```text
Controller
    |
    v
Service
    |
    v
Data Access / EF Core
```

Do not bypass Services just because direct DbContext access is faster to write.

### 4. Review
After implementation check:
- Did business logic accidentally move into a Controller?
- Is logic duplicated?
- Is user input validated?
- Are null/not-found cases handled?
- Are database queries reasonable?
- Are security-sensitive values trusted from the client?
- Did the change violate architecture?
- Is a migration actually necessary?

### 5. Verify
When possible:
- Build the project.
- Fix compilation errors introduced by the change.
- Run relevant tests if they exist.
- Explain anything that could not be verified.

## Restrictions for AI Agents
Do NOT:
- Rewrite the architecture without being asked.
- Add Repository Pattern automatically.
- Add Unit of Work automatically.
- Introduce CQRS automatically.
- Introduce Clean Architecture automatically.
- Replace MVC with another frontend framework.
- Move the project to Minimal APIs automatically.
- Modify database schema unnecessarily.
- Put business logic in Controllers.
- Put database access in Razor Views.
- Duplicate Service logic in API Controllers.
- Trust UserId or Role values from the browser for security decisions.
- Remove validation without a reason.
- Delete existing functionality just to simplify a change.
- Add packages unless required.

Prefer the simplest solution consistent with the existing architecture.

## Example Feature
Request:

> Add an API endpoint that returns Tickets assigned to a user.

Expected design:

```text
API Controller
      |
      v
ITicketService
      |
      v
TicketService
      |
      v
EF Core
      |
      v
SQL Server
```

The API Controller should not duplicate the EF query if it belongs to Ticket application logic.

Map API results to DTOs before returning them.

## Example Codex Prompt
```text
Analyze the existing Ticketing System before changing code.

Add an API endpoint that returns tickets assigned to a user.

Requirements:
- Follow the existing Layered Architecture.
- Keep the API Controller thin.
- Reuse ITicketService/TicketService.
- Use a response DTO.
- Do not change the database schema.
- Handle validation and not-found cases.

Before editing:
1. Identify the files that need to change.
2. Explain your plan.

After editing:
1. Build the project.
2. Review the changes for architecture violations.
3. Summarize what changed.
```

## Final Principle
Use this decision rule:

```text
UI / HTTP concern
        -> Presentation Layer

Business rule / application operation
        -> Service Layer

Database query / persistence
        -> Data Access / EF Core

Data storage
        -> SQL Server
```

**Keep Controllers thin.**
**Keep business rules centralized.**
**Reuse Services.**
**Respect the existing architecture.**
**Do not make architectural decisions silently.**
