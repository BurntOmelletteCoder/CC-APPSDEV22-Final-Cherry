# Smart Inventory System with AI Reorder Suggestions

## Project Description

A full-stack inventory management system designed to track products, sales, stock levels and purchase orders. The system integrates AI to analyze inventory and recommend reorder quantities.

## Technologies Used

- C# and .NET 10
- ASP.NET Core Web API
- Blazor WebAssembly
- Entity Framework Core
- SQLite
- AutoMapper
- JWT Authentication
- Groq AI API
- Bootstrap and CSS

## System Features

- User registration and login
- Manager and Staff role-based authorization
- Product CRUD operations
- Automatic inventory deduction through sales transactions
- Low-stock monitoring
- AI reorder recommendations
- AI-generated purchase orders
- Manager approval and order receiving
- Real-time inventory data on the dashboard

## Running the Application

Configure the database connection, JWT settings and Groq API key locally before running the application. Private configuration files are excluded from this repository.

Backend:

```bash
cd SmartInventoryApi
dotnet run
```

Frontend:

```bash
cd SmartInventoryWeb
dotnet run
```

## Current Limitations

Docker deployment is not yet verified. Duplicate pending purchase orders require additional validation.

## Developer

Josh Cherry  
BS Information Technology  
University of Cebu  
CC-APPSDEV22 Final Project