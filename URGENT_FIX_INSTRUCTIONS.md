# ⚠️ URGENT: Fix Migration Error - Step by Step

## You're Still Getting the Error Because:
The database columns haven't been added yet. The migration files exist, but they need to be applied to your SQL Server database.

## 🔧 IMMEDIATE FIX (Takes 2 minutes):

### Method 1: SQL Script (FASTEST - Recommended)

1. **Open SQL Server Management Studio** (or Azure Data Studio)
   
2. **Connect to your database:**
   - Server: `DESKTOP-SJA6685\SQLEXPRESS`
   - Database: `FoodConnectDB`

3. **Open the file `check_and_fix_migration.sql`** from your project root

4. **Click Execute (F5)** or press F5

5. **You should see:**
   ```
   === Checking current state ===
   === Adding missing columns ===
   Columns added successfully
   === Making columns required ===
   Columns set to NOT NULL
   === MIGRATION COMPLETE ===
   ```

6. **Restart your API Gateway**

7. **Test order placement** - it should work now!

---

### Method 2: If You Don't Have SQL Server Management Studio

**Stop your API Gateway first**, then run this in PowerShell:

```powershell
cd D:\Projects\FYP\FoodConnect\src\FoodConnect.API.Gateway
dotnet ef database update --project ..\FoodConnect.Infrastructure --startup-project .
```

Then restart your API Gateway.

---

## ✅ What This Does:

Adds these 4 columns to your `Orders` table:
- `FullName` - Customer's name (required)
- `Address` - Delivery address (required)  
- `Phone` - Phone number (required)
- `SpecialInstructions` - Optional notes

---

## 🧪 After Running the Script:

1. **Verify it worked:**
   - The error should be gone
   - Order placement should work
   - You can fill in customer details

2. **If you still get errors:**
   - Make sure you restarted the API Gateway
   - Check the API Gateway logs for details
   - Verify the columns exist by running the verification query in the script

---

## 📝 Quick Verification Query:

Run this in SQL Server to check if columns exist:

```sql
SELECT COLUMN_NAME, IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Orders' 
AND COLUMN_NAME IN ('FullName', 'Address', 'Phone', 'SpecialInstructions');
```

You should see 4 rows returned.

---

**The migration files are ready - you just need to apply them to the database!**

