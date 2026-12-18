# ASP.NET Core Web API - OJT Backend Development

A backend development training project focused on building RESTful APIs using ASP.NET Core, Entity Framework Core, and SQL Server.

This repository documents my progress in learning backend development, implementing API endpoints, managing database relationships, implementing authentication, and applying structured application architecture.

## About the Project

**FinShark API** is a RESTful Web API project developed as part of my On-the-Job Training (OJT) in Backend Development.

The project provides API endpoints for managing stocks, comments, portfolios, and user-related functionality. It follows the Repository Pattern to separate database operations from controller logic and uses Entity Framework Core for database management.

## Technologies Used

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- Microsoft SQL Server Management Studio (SSMS)
- ASP.NET Core Identity
- JWT (JSON Web Token) Authentication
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
- Filter stock records
- Sort stock records
- Paginate stock results

### Comment Management

- Retrieve all comments
- Retrieve a comment by ID
- Create a comment associated with an existing stock
- Update a comment
- Delete a comment
- Retrieve related data using Entity Framework Core `Include()`
- Implement user-related comment functionality

### Authentication and Authorization

- ASP.NET Core Identity integration
- User registration
- User login
- JWT token generation
- JWT-based authentication
- User claims handling

### Portfolio Management

- Create portfolio entries
- Retrieve portfolio information
- Delete portfolio entries
- Implement Many-to-Many relationships

### Database Relationships

- One-to-Many relationship
- One-to-One relationship
- Many-to-Many relationship
- Foreign Key implementation
- Entity Framework Core database migrations

### API Architecture

- Controllers
- Models
- Data Transfer Objects (DTOs)
- Mappers
- Repository Pattern
- Repository Interfaces
- Dependency Injection
- Asynchronous Programming (`async` / `await`)
- Data Validation

## Project Structure

```text
api/
├── Controllers/
│   ├── StockController.cs
│   ├── CommentController.cs
│   └── AccountController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Dtos/
│   ├── Stock/
│   ├── Comment/
│   └── Account/
│
├── Interface/
│   ├── IStockRepository.cs
│   └── ICommentRepository.cs
│
├── Mappers/
│
├── Migrations/
│
├── Model/
│
├── Repository/
│
├── Extension/
│
├── Service/
│
├── appsettings.json
└── Program.cs
```

*Note: This is a simplified overview of the project structure.*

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

*Additional authentication and portfolio endpoints are also implemented. Refer to the controllers and Swagger documentation for their exact routes.*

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

Make sure to configure the required authentication and JWT settings before running the application.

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

4. Configure the database connection string and required application settings in `appsettings.json`.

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

Through this project, I developed practical skills in:

- Building RESTful APIs using ASP.NET Core
- Understanding HTTP methods and status codes
- Implementing CRUD operations
- Working with Entity Framework Core
- Managing relational databases
- Applying the Repository Pattern
- Using DTOs and Mappers
- Implementing Dependency Injection
- Understanding asynchronous programming
- Implementing filtering, sorting, and pagination
- Applying data validation
- Implementing ASP.NET Core Identity
- Working with JWT Authentication
- Managing One-to-Many relationships
- Managing One-to-One relationships
- Managing Many-to-Many relationships
- Developing authenticated API functionality
- Testing APIs using Swagger
- Managing source code using Git and GitHub

## OJT Training Lessons

The following 30 lessons were completed as part of my Backend Development OJT training.

### ASP.NET Core Web API - Fundamentals and CRUD Operations

1. **Create Project + Install** – Setting up the ASP.NET Core Web API project and installing the required packages.
2. **Models** – Creating models and defining their properties.
3. **Entity Framework** – Integrating Entity Framework Core.
4. **Controllers** – Creating controllers and handling API requests.
5. **DTOs** – Implementing Data Transfer Objects.
6. **POST (Create)** – Implementing create operations.
7. **PUT (Update)** – Implementing update operations.
8. **DELETE** – Implementing delete operations.
9. **Async/Await** – Applying asynchronous programming.
10. **Repository Pattern + DI** – Understanding the Repository Pattern and Dependency Injection.
11. **Refactor To Repository** – Refactoring database operations into repository classes.

### Comment System and API Improvements

12. **Comment System** – Implementing comment functionality.
13. **Comment GET + Include()** – Retrieving comments and related data using Entity Framework Core.
14. **1-To-Many CREATE (Post)** – Implementing a One-to-Many relationship when creating comments.
15. **Comment UPDATE (Put)** – Implementing comment update functionality.
16. **Comment DELETE** – Implementing comment deletion.
17. **Data Validation** – Applying validation to API requests.
18. **Filtering** – Implementing filtering functionality.
19. **Sorting** – Implementing sorting functionality.
20. **Pagination** – Implementing pagination for API results.

### ASP.NET Core Identity and JWT Authentication

21. **Install Identity** – Installing and configuring ASP.NET Core Identity.
22. **Register** – Implementing user registration.
23. **Token Service** – Creating a JWT token service.
24. **Login** – Implementing user login and JWT authentication.

### Portfolio and Advanced Relationships

25. **Many-To-Many** – Implementing a Many-to-Many relationship.
26. **Portfolio GET** – Implementing portfolio retrieval functionality.
27. **Portfolio CREATE** – Implementing portfolio creation.
28. **Portfolio DELETE** – Implementing portfolio deletion.
29. **One-To-One** – Implementing a One-to-One relationship.
30. **User Generated Content** – Implementing user-generated content functionality.

## Development Progress

**Training Status: Completed**

**Total Lessons Completed: 30 / 30**

All 30 backend development lessons were completed and implemented as part of my OJT training.

Each completed lesson was reflected in the project repository through Git commits and GitHub pushes to document the development process and track changes.

This project represents my hands-on experience in developing RESTful APIs, managing database relationships, implementing authentication, and applying backend development architecture using ASP.NET Core.

---

**Project:** ASP.NET Core Web API - OJT Backend Development  
**Developer:** JSD08-ALT  
**Repository:** [aspnet-core-web-api-ojt](https://github.com/jsd08-alt/aspnet-core-web-api-ojt)
