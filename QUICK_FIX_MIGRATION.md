# Quick Fix: Apply Migration to Solve Order Placement Error

## The Problem
You're getting: "Database migration required. The Order table is missing required columns"

## The Solution
The migration files are ready, but you need to apply them to your database.

## EASIEST METHOD: Run SQL Script (Recommended)

### Step 1: Open SQL Server Management Studio
- Connect to: `DESKTOP-SJA6685\SQLEXPRESS`
- Database: `FoodConnectDB`

### Step 2: Run the Script
1. Open the file `apply_migration.sql` from your project root
2. Copy and paste it into a new query window
3. Click Execute (F5)

### Step 3: Verify
You should see output like:
```
Columns added successfully
Columns set to NOT NULL
Migration history updated
Migration completed successfully!
```

### Step 4: Test
Restart your API Gateway and try placing an order again.

---

## Alternative Method: EF Core Command

If you prefer using EF Core:

1. **Stop your API Gateway** (important!)
2. Open PowerShell
3. Run:
   ```powershell
   cd D:\Projects\FYP\FoodConnect\src\FoodConnect.API.Gateway
   dotnet ef database update --project ..\FoodConnect.Infrastructure --startup-project .
   ```
4. Restart your API Gateway

---

## What the Migration Does

Adds these columns to the `Orders` table:
- `FullName` (NVARCHAR(200), NOT NULL) - Customer's full name
- `Address` (NVARCHAR(500), NOT NULL) - Delivery address
- `Phone` (NVARCHAR(20), NOT NULL) - Phone number
- `SpecialInstructions` (NVARCHAR(1000), NULL) - Optional special instructions

---

## After Migration

Once applied, your order placement should work perfectly:
✅ Customer can fill delivery information
✅ Order is saved with all details
✅ Coins are distributed (30% admin, 70% restaurant)
✅ Restaurant receives notification

---

## Still Getting Errors?

If you still see errors after applying the migration:

1. **Check if columns exist**:
   ```sql
   SELECT COLUMN_NAME 
   FROM INFORMATION_SCHEMA.COLUMNS 
   WHERE TABLE_NAME = 'Orders' 
   AND COLUMN_NAME IN ('FullName', 'Address', 'Phone', 'SpecialInstructions');
   ```

2. **If columns don't exist**: Run the SQL script again

3. **If columns exist but still error**: Restart your API Gateway

4. **Check API logs**: Look for detailed error messages

