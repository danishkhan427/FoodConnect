# FoodConnect - Quick Start Guide

## Prerequisites
- .NET 8 SDK installed
- SQL Server running on `DESKTOP-SJA6685\SQLEXPRESS`
- Visual Studio 2022 or VS Code (optional)

## Step 1: Restore NuGet Packages
```bash
dotnet restore
```

## Step 2: Create Database and Run Migrations

### Option A: Using Entity Framework CLI (Recommended)
```bash
cd src/FoodConnect.API.Gateway
dotnet ef migrations add InitialCreate --project ../FoodConnect.Infrastructure --startup-project .
dotnet ef database update --project ../FoodConnect.Infrastructure --startup-project .
```

### Option B: Manual Database Creation
1. Open SQL Server Management Studio
2. Connect to `DESKTOP-SJA6685\SQLEXPRESS`
3. Create database:
   ```sql
   CREATE DATABASE FoodConnectDB;
   ```
4. Then run migrations as in Option A

## Step 3: Run the API Gateway
```bash
cd src/FoodConnect.API.Gateway
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7000`
- HTTP: `http://localhost:5000`
- Swagger UI: `https://localhost:7000/swagger`

## Step 4: Run the Blazor UI
Open a new terminal:
```bash
cd src/FoodConnect.UI
dotnet run
```

The UI will be available at:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5001`

## Step 5: Test the Application

### Default Test Accounts (created by DbSeeder)
1. **Admin**
   - Email: `admin@foodconnect.com`
   - Password: `Admin123!`

2. **Restaurant Owner**
   - Email: `restaurant@foodconnect.com`
   - Password: `Restaurant123!`

3. **Customer**
   - Email: `customer@foodconnect.com`
   - Password: `Customer123!`

## Features to Test

### As Admin:
1. Login with admin credentials
2. Navigate to "Restaurant Approvals" to approve/reject restaurants
3. View reports and total coins

### As Restaurant Owner:
1. Login with restaurant credentials
2. Navigate to "Manage Dishes" to add/edit/delete dishes
3. View orders and earnings

### As Customer:
1. Login with customer credentials
2. Browse restaurants and dishes
3. Place orders
4. Leave reviews

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server is running
- Check connection string in `appsettings.json`
- Verify SQL Server instance name: `DESKTOP-SJA6685\SQLEXPRESS`

### Migration Issues
- Ensure Entity Framework tools are installed: `dotnet tool install --global dotnet-ef`
- Check that the database exists before running migrations
- If migrations fail, you may need to manually create the database first

### CORS Issues
- Ensure API Gateway is running on port 7000/5000
- Ensure Blazor UI is running on port 7001/5001
- Check CORS configuration in `Program.cs`

### Build Errors
- Run `dotnet clean` then `dotnet build`
- Ensure all projects reference each other correctly
- Check that all NuGet packages are restored

## Project Structure Overview

```
FoodConnect/
├── src/
│   ├── FoodConnect.API.Gateway/      # REST API (Port 7000/5000)
│   ├── FoodConnect.UI/                # Blazor UI (Port 7001/5001)
│   ├── FoodConnect.Domain/            # Entities
│   ├── FoodConnect.Application/       # Business Logic
│   ├── FoodConnect.Infrastructure/    # Data Access
│   └── FoodConnect.Shared/            # Shared DTOs
```

## Next Steps
- Customize the UI with MudBlazor themes
- Add more features as per requirements
- Configure production settings
- Set up CI/CD pipeline (optional)

## Support
For detailed information, see:
- `README.md` - Full project documentation
- `MIGRATION_INSTRUCTIONS.md` - Database migration details

