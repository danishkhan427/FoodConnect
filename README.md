# FoodConnect - Multi-Role Food Delivery Platform

A comprehensive food delivery and restaurant management system built with .NET 8, MudBlazor, and SQL Server.

## Project Structure

```
FoodConnect/
├── src/
│   ├── FoodConnect.API.Gateway/      # RESTful API Gateway
│   ├── FoodConnect.UI/                # MudBlazor Frontend
│   ├── FoodConnect.Domain/            # Domain Entities
│   ├── FoodConnect.Application/       # Business Logic & Services
│   ├── FoodConnect.Infrastructure/   # Data Access & Repositories
│   └── FoodConnect.Shared/            # Shared DTOs & Models
└── FoodConnect.sln
```

## Technology Stack

- **Backend**: .NET 8, ASP.NET Core Web API
- **Frontend**: Blazor WebAssembly with MudBlazor
- **Database**: SQL Server (FoodConnectDB)
- **Authentication**: JWT Bearer Tokens
- **Background Jobs**: Hangfire
- **Architecture**: Clean Architecture with Repository Pattern

## Features

### Admin Role
- Approve/Reject restaurant enrollments
- View all restaurant sales
- Track total coins (30% commission)
- View reports and analytics

### Restaurant Owner Role
- Manage dishes (CRUD operations)
- Update prices and availability
- View sales and earnings
- Track coins (70% of sales)

### Customer Role
- Browse restaurants and dishes
- Place orders
- Leave public reviews
- View order history

## Database Setup

1. Ensure SQL Server is running on `DESKTOP-SJA6685\SQLEXPRESS`
2. Create the database:
   ```sql
   CREATE DATABASE FoodConnectDB;
   ```
3. Run migrations:
   ```bash
   cd src/FoodConnect.API.Gateway
   dotnet ef migrations add InitialCreate --project ../FoodConnect.Infrastructure
   dotnet ef database update --project ../FoodConnect.Infrastructure
   ```

## Running the Application

### 1. API Gateway
```bash
cd src/FoodConnect.API.Gateway
dotnet restore
dotnet run
```
API will be available at: `https://localhost:7000` or `http://localhost:5000`
Swagger UI: `https://localhost:7000/swagger`

### 2. Blazor UI
```bash
cd src/FoodConnect.UI
dotnet restore
dotnet run
```
UI will be available at: `https://localhost:7001` or `http://localhost:5001`

## API Endpoints

### Authentication
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Register

### Restaurants
- `GET /api/restaurants` - Get all restaurants
- `GET /api/restaurants/pending` - Get pending restaurants (Admin)
- `GET /api/restaurants/my-restaurant` - Get my restaurant (Restaurant)
- `POST /api/restaurants/{id}/approve` - Approve restaurant (Admin)
- `POST /api/restaurants/{id}/reject` - Reject restaurant (Admin)

### Dishes
- `GET /api/dishes` - Get all available dishes
- `GET /api/dishes?restaurantId={id}` - Get dishes by restaurant
- `GET /api/dishes/{id}` - Get dish by ID
- `POST /api/dishes` - Create dish (Restaurant)
- `PUT /api/dishes/{id}` - Update dish (Restaurant)
- `DELETE /api/dishes/{id}` - Delete dish (Restaurant)

### Orders
- `POST /api/orders` - Create order (Customer)
- `GET /api/orders/my-orders` - Get my orders (Customer)
- `GET /api/orders/restaurant-orders` - Get restaurant orders (Restaurant)
- `GET /api/orders/{id}` - Get order by ID
- `PUT /api/orders/{id}/status` - Update order status

### Reviews
- `GET /api/reviews/dish/{dishId}` - Get reviews by dish
- `GET /api/reviews/my-reviews` - Get my reviews (Customer)
- `POST /api/reviews` - Create review (Customer)

### Coins
- `GET /api/coins/my-coins` - Get my coins
- `GET /api/coins/admin-total` - Get total admin coins (Admin)

### Notifications
- `GET /api/notifications` - Get my notifications
- `GET /api/notifications/unread-count` - Get unread count
- `POST /api/notifications/{id}/mark-read` - Mark as read

## Architecture Flow

```
Program.cs
  ↓
Build Services (DI Container)
  ↓
Middleware Pipeline (Auth, CORS, etc.)
  ↓
Routing
  ↓
Controller
  ↓
Service (Business Logic)
  ↓
Repository (Data Access)
  ↓
DbContext
  ↓
Database (SQL Server)
  ↓
Response (JSON)
```

## Default Configuration

- **JWT Key**: Configured in `appsettings.json`
- **Database Connection**: `DESKTOP-SJA6685\SQLEXPRESS`
- **CORS**: Configured for Blazor app on ports 5001/7001

## Development Notes

- All services use dependency injection
- Repository pattern for data access
- JWT authentication for API security
- Hangfire for background job processing
- MudBlazor for modern, responsive UI
- Clean architecture separation of concerns

## License

This project is part of a Final Year Project (FYP).

