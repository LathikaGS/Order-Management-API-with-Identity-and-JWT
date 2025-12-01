# Order Management API

A secure ASP.NET Core Web API for managing orders with JWT Authentication, Identity, EF Core, and SQL Server.

## Features

User Registration & Login

JWT Authentication

Create, Read, Update, Delete Orders

Each user can access only their own orders

Built with ASP.NET Core 8 + Entity Framework Core + SQL Server

```
Project Structure
OrderManagementApi/
│── Controllers/
│   ├── AuthController.cs
│   └── OrdersController.cs
│── Models/
│── Data/
│── DTOs/
│── Services/
│── Program.cs
│── appsettings.json
```

## Testing With Postman

1️⃣ Register User

POST /api/auth/register
Body (JSON):

{
  "email": "test@gmail.com",
  "password": "Test@123"
}

2️⃣ Login & Fetch JWT Token

POST /api/auth/login
Body:

{
  "email": "test@gmail.com",
  "password": "Test@123"
}


Response:

{
  "token": "YOUR_JWT_TOKEN"
}

3️⃣ Unauthorized Test

Make a request (example: GET /api/orders) without token.
Expected → 401 Unauthorized.

4️⃣ Authorized CRUD Operations

Use the token in Postman:
Authorization → Bearer Token → paste your token

✔ Create Order

POST /api/orders

{
  "productName": "Laptop",
  "quantity": 2,
  "unitPrice": 45000
}

✔ Get Orders

GET /api/orders

✔ Update Order

PUT /api/orders/{id}

✔ Delete Order

DELETE /api/orders/{id}

## Tech Stack

ASP.NET Core Web API

Entity Framework Core

Identity

JWT Authentication

SQL Server

Postman for testing
