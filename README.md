# Ticketing System

A ticket tracking web application built with ASP.NET Core MVC (.NET 9), Entity Framework Core and SQL Server. Team members create tickets, assign them, move them through a workflow and discuss them in comments.

## Features

- **Login** with session-based authentication; pages are protected by middleware that redirects to the login page
- **Tickets**: create, view, edit and delete, with AJAX list loading and AJAX delete
- **Workflow**: `Open → InProgress → Resolved → Closed`
- **Priorities**: Low, Medium, High, Critical
- **Assignment**: each ticket has a creator and an assigned user
- **Comments** on every ticket
- **User management**: create, edit and delete users
- **Roles**: Admin, Developer, QA, Business Analyst

## Architecture

Layered architecture with a separate project per layer:

```
TicketingSystem (Presentation)   Controllers, Razor views, partial views, JS/jQuery/AJAX
        │
Application                      Services and interfaces (business rules)
        │
DAL                              EF Core DbContext, entities, migrations
        │
SQL Server

Shared                           Enums and view models used by every layer
API                              Web API project (JSON endpoints)
```

Services are registered with dependency injection (`ITicketService`, `ICommentService`, `IUserService`), and controllers stay thin.

## Run

Requirements: [.NET 9 SDK](https://dotnet.microsoft.com/download) and SQL Server (LocalDB or Express works).

1. Check the connection string in `TicketingSystem/appsettings.json` (default: `Server=.;Database=TicketingSystem;Trusted_Connection=True`).
2. Create the database:

   ```bash
   dotnet tool install --global dotnet-ef   # once
   dotnet ef database update --project DAL --startup-project TicketingSystem
   ```

3. Run the app:

   ```bash
   dotnet run --project TicketingSystem
   ```

## Structure

```
API/             Web API
Application/     Services (Ticket, Comment, Users)
DAL/             ApplicationDbContext, Entities (User, Ticket, Comment), Migrations
Shared/          Enums (TicketStatus, TicketPriority, UserRole) and ViewModels
TicketingSystem/ MVC app: Controllers, Views, wwwroot, Program.cs
```
