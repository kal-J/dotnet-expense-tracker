# Expense Tracker API

A RESTful API for personal expense tracking built with .NET 10 and Entity Framework Core. Features JWT authentication, transaction management, and financial summaries.

## Tech Stack

- **.NET 10** - Web framework
- **Entity Framework Core 10** - ORM
- **SQL Server** - Database
- **JWT Bearer** - Authentication
- **BCrypt.Net** - Password hashing
- **Swagger/OpenAPI** - API documentation

## Features

- **User Authentication** - Register and login with JWT tokens
- **Transaction Management** - Full CRUD for income and expenses
- **Financial Summaries** - Balance overview and category breakdowns
- **Categories** - Organize transactions by custom categories
- **User Isolation** - Each user only sees their own data

## Architecture

The API follows a layered architecture:

```
Controllers → Services → Repositories → Database
```

- **Controllers** - Handle HTTP requests/responses only
- **Services** - Contain all business logic
- **Repositories** - Data access layer

## Project Structure

```
api/
├── Controllers/
│   ├── AuthController.cs          # Registration & login endpoints
│   └── TransactionController.cs   # Transaction CRUD & summaries
├── Data/
│   └── ApplicationDbContext.cs    # EF Core database context
├── DTOs/
│   ├── Auth.cs                    # Auth request/response DTOs
│   ├── Summary.cs                 # Balance & category summary DTOs
│   └── Transaction.cs             # Transaction request/response DTOs
├── Migrations/                    # EF Core migrations
├── Models/
│   ├── Transaction.cs             # Transaction entity
│   └── User.cs                    # User entity
├── Repositories/
│   ├── TransactionRepository.cs   # Transaction data access
│   └── UserRepository.cs          # User data access
├── Services/
│   ├── AuthService.cs             # Auth logic, password hashing & JWT
│   └── TransactionService.cs      # Transaction business logic
├── Program.cs                     # Application entry point
├── appsettings.json               # Configuration template
└── api.csproj                     # Project dependencies
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (or SQL Server in Docker)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd api
```

### 2. Configure the Application

Copy the example config and update with your settings:

```bash
cp appsettings.Development.json.example appsettings.Development.json
```

Update `appsettings.Development.json` with your database credentials and JWT secret:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=ExpenseTracker;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "your-super-secret-key-that-should-be-at-least-32-characters-long",
    "Issuer": "ExpenseTrackerAPI",
    "Audience": "ExpenseTrackerClient"
  }
}
```

**Using Docker for SQL Server:**

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123!" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

> **Important:** Use a strong, unique JWT key in production and store it securely (e.g., environment variables, Azure Key Vault).

### 3. Apply Database Migrations

```bash
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5173`
- HTTPS: `https://localhost:7086`

### 5. Access API Documentation

Navigate to `https://localhost:7086/swagger` for interactive API documentation.

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and get JWT token |

### Transactions (Requires Authentication)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/transaction` | Get all transactions |
| GET | `/api/transaction/{id}` | Get transaction by ID |
| POST | `/api/transaction` | Create a transaction |
| POST | `/api/transaction/income` | Add income (type preset) |
| POST | `/api/transaction/expense` | Add expense (type preset) |
| PUT | `/api/transaction/{id}` | Update a transaction |
| DELETE | `/api/transaction/{id}` | Delete a transaction |

### Summaries (Requires Authentication)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/transaction/balance` | Get total income, expenses, and balance |
| GET | `/api/transaction/categories` | Get list of used categories |
| GET | `/api/transaction/summary/expenses` | Get expenses grouped by category |
| GET | `/api/transaction/summary/income` | Get income grouped by category |

## API Examples

### Register a New User

```bash
curl -X POST http://localhost:5173/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john",
    "email": "john@example.com",
    "password": "password123"
  }'
```

**Response:**

```json
{
  "userId": 1,
  "username": "john",
  "email": "john@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### Login

```bash
curl -X POST http://localhost:5173/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@example.com",
    "password": "password123"
  }'
```

### Create a Transaction

```bash
curl -X POST http://localhost:5173/api/transaction \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "amount": 50.00,
    "description": "Grocery shopping",
    "date": "2026-01-04T10:00:00Z",
    "category": "Food",
    "type": "Expense",
    "paymentMethod": "Credit Card",
    "notes": "Weekly groceries"
  }'
```

### Get Balance

```bash
curl -X GET http://localhost:5173/api/transaction/balance \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

**Response:**

```json
{
  "totalIncome": 5000.00,
  "totalExpenses": 1500.00,
  "balance": 3500.00
}
```

## Data Models

### Transaction

| Field | Type | Description |
|-------|------|-------------|
| `id` | int | Unique identifier |
| `amount` | decimal | Transaction amount |
| `description` | string | Transaction description (max 200 chars) |
| `date` | DateTime | Transaction date |
| `category` | string | Category name (max 50 chars) |
| `type` | string | "Income" or "Expense" |
| `paymentMethod` | string? | Payment method (optional, max 100 chars) |
| `notes` | string? | Additional notes (optional) |
| `createdAt` | DateTime | Record creation timestamp |

### User

| Field | Type | Description |
|-------|------|-------------|
| `id` | int | Unique identifier |
| `username` | string | Display name (max 100 chars) |
| `email` | string | Email address (unique, max 100 chars) |
| `createdAt` | DateTime | Account creation timestamp |

## Authentication

The API uses JWT Bearer tokens for authentication. After login or registration, include the token in the `Authorization` header:

```
Authorization: Bearer <your-jwt-token>
```

Tokens expire after **7 days**.

## License

MIT
