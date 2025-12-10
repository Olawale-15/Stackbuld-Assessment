# Production-Grade Catalog & Order Processing API (CQRS, Clean Architecture, .NET 8)

A clean, scalable, and enterprise-ready C# Web API that implements a product catalog and a safe order-processing system, designed to prevent overselling under high concurrency. The project follows Clean Architecture principles and implements CQRS (Command Query Responsibility Segregation) for separation of read and write operations.

## Key Features

- Product Management: CRUD operations for products.

- Order Management: Place orders with multiple products.

- Stock Validation: Ensures stock cannot be oversold under concurrent requests.

- Transactional Integrity: All stock and order operations occur inside a single EF Core transaction.

- CQRS with MediatR: Separation of commands (writes) and queries (reads) for scalability.

- Clean Architecture: Separation of concerns across layers: API, Application, Domain, and Infrastructure.

- Validation: Using FluentValidation for DTOs.

- Documentation: Swagger/OpenAPI integrated for easy API exploration.

## Why CQRS?

CQRS (Command Query Responsibility Segregation) is a pattern that separates:

- Commands ? Operations that change state (create, update, delete).

- Queries ? Operations that read state without modifying it.

## Benefits in this project:

- Ensures high scalability and clear separation of responsibilities.

- Easier to implement complex business logic for orders while keeping reads efficient.

- Simplifies concurrency handling, critical for stock management during simultaneous orders.

## Packages used for CQRS

- MediatR ? Mediator pattern for sending commands and queries.

- MediatR.Extensions.Microsoft.DependencyInjection ? For DI support in ASP.NET Core.

## Architecture

    src/

??? CatalogOrders.Api/ # API layer: Controllers & Swagger
??? CatalogOrders.Application/ # Application layer: Commands, Queries, DTOs, Validators
??? CatalogOrders.Domain/ # Domain layer: Entities, Value Objects, Domain Events
??? CatalogOrders.Infrastructure/ # Infrastructure: EF Core, Repositories, DB Context

## Layer Responsibilities:

- API: Exposes endpoints, receives requests, returns responses.

- Application: Handles business rules, CQRS commands & queries, validations.

- Domain: Core business entities, aggregates, and logic.

- Infrastructure: Persistence, database interactions, external service integrations.

## Domain Models

### Product

- Id\
- Name\
- Description\
- Price\
- StockQuantity

### Order

- Id\
- CreatedAt\
- TotalAmount\
- Items

## Overselling Prevention

- Serializable-like locking using UPDLOCK + HOLDLOCK
- All operations inside a single EF Core transaction
- Check-and-update done inside transaction

## Setup Instructions

1.  Update `appsettings.json` connection string
2.  Run migrations:\
    `dotnet ef database update`
3.  Start API:\
    `dotnet run`

## Endpoints

### Products

- POST /api/products\
- GET /api/products\
- GET /api/products/{id}\
- PUT /api/products/{id}\
- DELETE /api/products/{id}

### Orders

- POST /api/orders
- DELETE /api/orders/id
- GET /api/orders/id

## Packages Installed

- Core Packages
- Microsoft.EntityFrameworkCore ? ORM for database operations

- Microsoft.EntityFrameworkCore.SqlServer ? SQL Server provider

- Microsoft.EntityFrameworkCore.Design ? EF migrations

- Utilities
- Mapster ? DTO <-> Entity mapping

## Assumptions

- Anonymous ordering allowed\
- No order modification\
- Stock cannot be negative


    