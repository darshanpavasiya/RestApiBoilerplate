# RestApiBoilerplate

A production-ready REST API built with ASP.NET Core 9, Entity Framework Core, and SQLite.
Includes JWT authentication, full CRUD, Swagger UI, global error handling, and a clean layered architecture.

## Tech Stack

- **C# / .NET 9** — ASP.NET Core Web API
- **Entity Framework Core 9** — ORM with SQLite
- **JWT Bearer** — stateless authentication
- **BCrypt** — secure password hashing
- **Swagger / OpenAPI** — auto-generated API docs
- **Repository + Service pattern** — clean separation of concerns

## Architecture
```
Controllers  →  Services  →  Repositories  →  EF Core  →  SQLite
     ↑
JWT Middleware
     ↑
HTTP Client
```

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)

### Run locally
```bash
git clone https://github.com/darshanpavasiya/RestApiBoilerplate.git
cd RestApiBoilerplate
dotnet restore
dotnet ef database update
dotnet run
```

Open **http://localhost:5203/swagger** to explore the API.

## API Endpoints

### Auth
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/auth/register | No | Register a new user, returns JWT |
| POST | /api/auth/login | No | Login, returns JWT |

### Products
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/products | No | Get all products |
| GET | /api/products/{id} | No | Get product by ID |
| POST | /api/products | JWT | Create a product |
| PUT | /api/products/{id} | JWT | Update a product |
| DELETE | /api/products/{id} | JWT | Delete a product |

## Using JWT in Swagger

1. Call `POST /api/auth/register` to get a token
2. Click **Authorize** at the top of Swagger UI
3. Enter `Bearer <your_token>`
4. All protected endpoints are now unlocked

## Project Structure
```
RestApiBoilerplate/
├── Controllers/       # HTTP layer — routing, request/response
├── Services/          # Business logic
├── Repositories/      # Data access via EF Core
├── Models/            # Entity classes (User, Product)
├── DTOs/              # Request/response shapes
├── Data/              # AppDbContext + Migrations
├── Middleware/        # Global exception handler
└── Program.cs         # DI, auth, Swagger setup
```
