# JiraClone

A simple project and task management application inspired by Jira, built with ASP.NET Core MVC. Users can create projects, add issues to those projects, and track them through a Kanban board.

This project was built as a hands-on learning exercise in full-stack web development using ASP.NET Core MVC, Entity Framework Core, and ASP.NET Core Identity.

## Features

- 🔐 User registration and login (ASP.NET Core Identity)
- 📁 Create, list, edit, and delete projects
- ✅ Create, edit, and delete issues
- 📌 Issue statuses: Todo / In Progress / Done
- 📋 Kanban board view to track and update issue statuses
- 🔒 Only authenticated users can create projects/issues

## Tech Stack

- **Backend:** ASP.NET Core MVC (.NET 8)
- **ORM:** Entity Framework Core
- **Database:** SQLite
- **Authentication:** ASP.NET Core Identity
- **Frontend:** Razor Views, Bootstrap

## Project Structure

```
JiraClone/
├── JiraClone.Web/
│   ├── Controllers/
│   │   ├── ProjectsController.cs
│   │   └── IssuesController.cs
│   ├── Models/
│   │   ├── Project.cs
│   │   ├── Issue.cs
│   │   └── IssueStatus.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Views/
│   │   ├── Projects/
│   │   └── Issues/
│   └── Migrations/
└── JiraClone.sln
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or later)

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/YOUR_USERNAME/JiraClone.git
   cd JiraClone/JiraClone.Web
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Apply migrations to create the database:
   ```bash
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

5. Open in your browser:
   ```
   http://localhost:5211
   ```

## Usage

1. **Register** for an account
2. Create a new project under **Projects**
3. Add issues to your project under **Issues**
4. Track and update issue statuses on the **Board** page

## Screenshots



## Roadmap

- [x] User authentication
- [x] Project CRUD
- [x] Issue CRUD
- [x] Basic Kanban board
- [ ] Drag & drop status updates
- [ ] Assignee selection via user dropdown
- [ ] Deployment (Azure / Railway)

## License

This project was built for personal learning and portfolio purposes.
