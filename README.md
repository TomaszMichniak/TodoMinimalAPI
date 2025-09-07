# TodoMinimalAPI

A minimal REST API for managing tasks

---

## Technologies

- .NET 9 Minimal API
- Entity Framework Core 9
- PostgreSQL
- xUnit 
- Swagger
- AutoMapper 15

---

## Getting Started

### Prerequisites
- .NET 9 SDK
- Visual Studio 2022 or later

### Setup / Running
1. Configure **appsettings.json**:
```json
"DefaultConnection": "Host=localhost;Port=5432;Database=TodoDb;Username=postgres;Password=password"
```
2. Run Entity Framework Core migrations

3. Build and run the project

---

## API Endpoints

- `GET /todos` – get all tasks
- `GET /todos/{id}` – get a task by ID
- `GET /todos/incoming?period=0|1|2` – get tasks for a specific period (0 = Today, 1 = Next Day, 2 = Current Week)
- `POST /todos` – create a new task
- `PUT /todos` – update a task
- `PATCH /todos/{id}/percent` – set completion percentage
- `PATCH /todos/{id}/markAsDone` – mark a task as done
- `DELETE /todos/{id}` – delete a task

---

## Testing
The tests are located in the ToDoMinimalApi.Tests directory. You can run them using the test runner in Visual Studio.