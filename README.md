# Todo List RESTful API

A robust, production-ready Todo List Web API built with **ASP.NET Core 8**, following Clean Architecture principles, and supporting PostgreSQL, JWT authentication, and role-based access (Owner/Guest).

---

## Features
- **User System**: Register, login, JWT authentication
- **Role-based Access**: Owner (full access), Guest (read-only)
- **Task Management**: CRUD, mark as complete/incomplete
- **Filtering, Searching, Pagination**
- **Priority & Category**: Tasks can be categorized and prioritized
- **Global Error Handling & Logging**
- **AutoMapper & FluentValidation**
- **Repository Pattern & Dependency Injection**
- **Unit & Integration Tests** (structure ready)
- **Database Seeding** (roles, users, tasks)
- **Swagger UI** for API documentation
- **Docker & docker-compose** support

---

## Tech Stack
| Layer         | Technology                        |
|---------------|------------------------------------|
| Language      | C#                                |
| Framework     | ASP.NET Core 8                    |
| Database      | PostgreSQL                        |
| ORM           | Entity Framework Core             |
| Auth          | JWT + ASP.NET Core Identity       |
| API Docs      | Swagger (OpenAPI)                 |
| Validation    | FluentValidation                  |
| Mapping       | AutoMapper                        |
| Architecture  | Clean Architecture                |
| Testing       | xUnit (structure ready)           |
| Containers    | Docker, docker-compose            |

---

## Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/MohamadGhMohamad37/TodoApp.git
cd Todo
```

### 2. Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Docker](https://www.docker.com/get-started)

### 3. Run with Docker Compose (Recommended)
```bash
docker-compose up --build
```
- The API will be available at: `http://localhost:5000/swagger`
- PostgreSQL will run on port 5432 (default user/password: postgres/postgres)

### 4. Run Manually (Development)
- Start PostgreSQL (locally or via Docker):
  ```bash
  docker run --name postgres-todo -e POSTGRES_DB=todo_db -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:15
  ```
- Apply migrations:
  ```bash
  dotnet ef database update --project src/Todo.Infrastructure --startup-project src/Todo.API
  ```
- Run the API:
  ```bash
  dotnet run --project src/Todo.API
  ```
- Visit Swagger UI: [http://localhost:5176/swagger](http://localhost:5176/swagger)

---

## API Usage

### 1. Seed Roles (First time only)
`POST /api/auth/seed-roles`

### 2. Register a User
`POST /api/auth/register`
```json
{
  "email": "user@example.com",
  "password": "YourPassword123!"
}
```

### 3. Login
`POST /api/auth/login`
```json
{
  "email": "user@example.com",
  "password": "YourPassword123!"
}
```
- Copy the returned JWT token and use it in the Authorize button in Swagger.

### 4. Task Management
- **GET /api/todo**: List all tasks (Guest/Owner)
- **POST /api/todo**: Create task (Owner only)
- **PUT /api/todo/{id}**: Update task (Owner only)
- **DELETE /api/todo/{id}**: Delete task (Owner only)
- **PATCH /api/todo/{id}/toggle**: Toggle completion (Owner only)

---

## Environment Variables
- All configuration is in `src/Todo.API/appsettings.json` (DB connection, JWT secret, etc.)

---

## Testing
- Unit and integration test projects are scaffolded under `/tests` (add your tests as needed).

---

## License
MIT

---

## Author
- [Your Name](mailto:your.email@example.com) 