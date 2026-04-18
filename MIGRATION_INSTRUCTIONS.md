# Database Migration Instructions

## Prerequisites
1. SQL Server must be running on `DESKTOP-SJA6685\SQLEXPRESS`
2. Ensure you have .NET 8 SDK installed
3. Ensure Entity Framework Core tools are installed:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

## Steps to Create and Apply Migrations

### 1. Navigate to the API Gateway project
```bash
cd src/FoodConnect.API.Gateway
```

### 2. Create Initial Migration
```bash
dotnet ef migrations add InitialCreate --project ../FoodConnect.Infrastructure --startup-project .
```

This will create a migration file in `src/FoodConnect.Infrastructure/Migrations/`

### 3. Review the Migration
Check the generated migration file to ensure it's correct:
- Location: `src/FoodConnect.Infrastructure/Migrations/`

### 4. Apply Migration to Database
```bash
dotnet ef database update --project ../FoodConnect.Infrastructure --startup-project .
```

This will:
- Create the `FoodConnectDB` database if it doesn't exist
- Create all tables (Users, Restaurants, Dishes, Orders, OrderItems, Reviews, Coins, Notifications)
- Set up all relationships and constraints

### 5. Verify Database Creation
You can verify in SQL Server Management Studio:
- Database: `FoodConnectDB`
- Tables should include: Users, Restaurants, Dishes, Orders, OrderItems, Reviews, Coins, Notifications

## Creating Additional Migrations

If you make changes to entities later:

```bash
# Create a new migration
dotnet ef migrations add MigrationName --project ../FoodConnect.Infrastructure --startup-project .

# Apply it
dotnet ef database update --project ../FoodConnect.Infrastructure --startup-project .
```

## Seeding Initial Data (Optional)

After migrations, you may want to seed an admin user. You can do this manually via SQL or create a seed method in the DbContext.

Example SQL to create an admin user:
```sql
USE FoodConnectDB;
GO

-- Insert Admin User (password: Admin123!)
INSERT INTO Users (Name, Email, PasswordHash, Role, CreatedAt)
VALUES ('Admin', 'admin@foodconnect.com', '$2a$11$...', 1, GETUTCDATE());

-- Create Coin account for admin
DECLARE @AdminUserId INT = SCOPE_IDENTITY();
INSERT INTO Coins (UserId, Balance, UpdatedAt)
VALUES (@AdminUserId, 0, GETUTCDATE());
```

Note: The password hash above is a placeholder. In production, use BCrypt to hash passwords.

