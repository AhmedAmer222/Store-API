# Store API

A RESTful E-Commerce API built with **C#**, **ASP.NET Core Web API**, **Entity Framework Core**, and **SQL Server**. The API provides backend functionality for managing products, categories, shopping carts, favourites, and orders.

## Technologies Used

- C#
- ASP.NET Core Web API
- Entity Framework Core (Database First)
- SQL Server
- LINQ
- RESTful API Architecture
- JWT Authentication

## Architecture

The project follows a layered architecture to separate responsibilities and improve maintainability:

- **StoreAPI** – Handles HTTP requests, controllers, and API configuration.
- **StoreBusiness** – Contains business logic and application rules.
- **StoreDataAccess** – Handles database operations and data access.

## Features

### Product Management
- Retrieve products and product details.
- Manage product information.
- Retrieve slider products.

### Category Management
- Retrieve categories.
- Manage category information.

### Shopping Features
- Shopping cart management.
- Favourites management.
- Order processing.

### Administration
- Manage products and categories.
- Manage orders and users.

### Security
- JWT Authentication.
- Refresh Tokens.
- Role-Based Authorization.
- Resource Ownership Policies.
- Rate Limiting.
- CORS Configuration.

## Database

The project uses **SQL Server** with **Entity Framework Core (Database First)** for database access and entity management.

## Getting Started

### Prerequisites

- Visual Studio
- .NET SDK compatible with the project
- SQL Server

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/AhmedAmer222/Store-API.git
   ```

2. Open the solution in Visual Studio.

3. Configure your SQL Server connection string in `appsettings.json`.

4. Restore NuGet packages.

5. Build and run the project.

> Make sure to configure your own database connection string and authentication settings before running the API.

## Author

**Ahmed Amer**

- GitHub: [AhmedAmer222](https://github.com/AhmedAmer222)
- 
