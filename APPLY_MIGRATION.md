# How to Apply the Database Migration

## IMPORTANT: Stop the API Gateway First!

The API Gateway must be stopped before applying the migration because it locks the DLL files.

## Steps:

### 1. Stop the API Gateway
- If running in Visual Studio: Stop debugging (Shift+F5) or click Stop
- If running from command line: Press Ctrl+C in the terminal where it's running
- If running as a service: Stop the service

### 2. Apply the Migration

Open PowerShell or Command Prompt and run:

```powershell
cd D:\Projects\FYP\FoodConnect\src\FoodConnect.API.Gateway
dotnet ef database update --project ..\FoodConnect.Infrastructure --startup-project .
```

### 3. Verify the Migration

After the migration completes, you should see:
```
Applying migration '20250101000000_AddOrderCustomerInfo'.
Done.
```

### 4. Restart the API Gateway

Start your API Gateway again and test the order placement.

## Alternative: Apply Migration Directly via SQL

If you prefer to apply the migration directly using SQL Server Management Studio or Azure Data Studio:

```sql
-- Add the new columns
ALTER TABLE Orders
ADD FullName NVARCHAR(200) NULL,
    Address NVARCHAR(500) NULL,
    Phone NVARCHAR(20) NULL,
    SpecialInstructions NVARCHAR(1000) NULL;

-- Update existing records (if any)
UPDATE Orders 
SET FullName = COALESCE(FullName, 'Customer'), 
    Address = COALESCE(Address, 'Not provided'), 
    Phone = COALESCE(Phone, 'Not provided')
WHERE FullName IS NULL OR Address IS NULL OR Phone IS NULL;

-- Make columns required
ALTER TABLE Orders
ALTER COLUMN FullName NVARCHAR(200) NOT NULL;

ALTER TABLE Orders
ALTER COLUMN Address NVARCHAR(500) NOT NULL;

ALTER TABLE Orders
ALTER COLUMN Phone NVARCHAR(20) NOT NULL;

-- Update the migration history
INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
VALUES ('20250101000000_AddOrderCustomerInfo', '8.0.0');
```

## Troubleshooting

If you get errors:
1. **"File is locked"**: Make sure API Gateway is completely stopped
2. **"Migration already applied"**: Check if columns already exist in database
3. **"Connection failed"**: Verify your connection string in appsettings.json

