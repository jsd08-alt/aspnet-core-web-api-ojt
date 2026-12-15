# ASP.NET Core Web API - OJT Backend Development

A backend development training project focused on building RESTful APIs using ASP.NET Core, Entity Framework Core, and SQL Server.

This repository documents my progress in learning backend development, implementing API endpoints, managing database relationships, and applying structured application architecture.

## About the Project

**FinShark API** is a RESTful Web API project developed as part of my On-the-Job Training (OJT) in Backend Development.

The project provides API endpoints for managing stocks and their related comments. It follows a Repository Pattern to separate database operations from controller logic.

## Technologies Used

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- Microsoft SQL Server Management Studio (SSMS)
- Swagger / OpenAPI
- Visual Studio Code
- Git and GitHub

## Features Implemented

### Stock Management
- Retrieve all stocks
- Retrieve a stock by ID
- Create a stock
- Update a stock
- Delete a stock

### Comment Management
- Retrieve all comments
- Retrieve a comment by ID
- Create a comment associated with an existing stock
- Update a comment
- Delete a comment

### Database Relationships
- One-to-Many relationship between Stock and Comment
- Foreign Key implementation using `StockId`
- Entity Framework Core database migrations

### API Architecture
- Controllers
- Models
- Data Transfer Objects (DTOs)
- Mappers
- Repository Pattern
- Repository Interfaces

## Project Structure

```text
api/
├── Controllers/
│   ├── StockController.cs
│   └── CommentController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Dtos/
│   ├── Stock/
│   └── Comment/
│
├── Interface/
│   ├── IStockRepository.cs
│   └── ICommentRepository.cs
│
├── Mappers/
│   ├── StockMappers.cs
│   └── CommentMappers.cs
│
├── Migrations/
│
├── Model/
│   ├── Stock.cs
│   ├── Comment.cs
│   └── Commit.cs
│
├── Repository/
│   ├── StockRepository.cs
│   └── CommentRepository.cs
│
├── appsettings.json
└── Program.cs
```

## API Endpoints

### Stocks

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/stock` | Retrieve all stocks |
| GET | `/api/stock/{id}` | Retrieve a stock by ID |
| POST | `/api/stock` | Create a stock |
| PUT | `/api/stock/{id}` | Update a stock |
| DELETE | `/api/stock/{id}` | Delete a stock |

### Comments

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/comments` | Retrieve all comments |
| GET | `/api/comments/{id}` | Retrieve a comment by ID |
| POST | `/api/comments/{stockId}` | Create a comment for a stock |
| PUT | `/api/comments/{id}` | Update a comment |
| DELETE | `/api/comments/{id}` | Delete a comment |

## Database Configuration

This project uses Microsoft SQL Server as its database.

**Database Name:** `FinSharkDb`

Before running the application, configure your SQL Server connection string in `appsettings.json`.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=FinSharkDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your own SQL Server instance.

## Getting Started

### Prerequisites

- .NET SDK compatible with the project's target framework
- SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio Code or Visual Studio

### Installation

1. Clone the repository:

```bash
git clone https://github.com/jsd08-alt/aspnet-core-web-api-ojt.git
```

2. Navigate to the project directory:

```bash
cd aspnet-core-web-api-ojt/api
```

3. Restore dependencies:

```bash
dotnet restore
```

4. Configure the database connection string in `appsettings.json`.

5. Apply database migrations:

```bash
dotnet ef database update
```

6. Run the application:

```bash
dotnet run
```

7. Open the Swagger UI using the local URL provided by the application.

## Learning Objectives

Through this project, I aim to develop practical skills in:

- Building RESTful APIs
- Understanding HTTP methods and status codes
- Implementing CRUD operations
- Working with Entity Framework Core
- Managing relational databases
- Applying the Repository Pattern
- Using DTOs and Mappers
- Implementing One-to-Many relationships
- Testing APIs using Swagger

## Development Progress

This repository is continuously updated as I learn and implement new backend development concepts throughout my OJT training.

More features, improvements, and documentation will be added as the project progresses.

---

**Project:** ASP.NET Core Web API - OJT Backend Development  
**Developer:** JSD08-ALT  
**Repository:** [aspnet-core-web-api-ojt](https://github.com/jsd08-alt/aspnet-core-web-api-ojt)
