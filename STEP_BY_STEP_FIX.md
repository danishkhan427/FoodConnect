# 🔧 STEP-BY-STEP FIX FOR MIGRATION ERROR

## You're seeing this error because:
The database columns (`FullName`, `Address`, `Phone`, `SpecialInstructions`) don't exist in your `Orders` table yet.

---

## ✅ SOLUTION 1: Automatic Fix (Easiest)

I've updated your code to automatically apply migrations on startup.

### Steps:
1. **Stop your API Gateway** (if it's running)
2. **Restart your API Gateway**
3. **Check the console/logs** - you should see: "Database migrations applied successfully"
4. **Test order placement** - it should work now!

---

## ✅ SOLUTION 2: Manual SQL Script (If Solution 1 doesn't work)

### Step 1: Open SQL Server Management Studio
- If you don't have it, download: https://aka.ms/ssmsfullsetup
- Or use Azure Data Studio: https://aka.ms/azuredatastudio

### Step 2: Connect to Database
- Server: `DESKTOP-SJA6685\SQLEXPRESS`
- Authentication: Windows Authentication
- Click Connect

### Step 3: Select Database
- In Object Explorer, expand "Databases"
- Right-click on `FoodConnectDB`
- Click "New Query"

### Step 4: Run the Script
1. Open the file `SIMPLE_FIX.sql` from your project root
2. Copy ALL the content
3. Paste it into the query window
4. Press **F5** or click "Execute"

### Step 5: Verify Success
You should see output like:
```
Added FullName column
Added Address column
Added Phone column
Added SpecialInstructions column
FullName set to required
Address set to required
Phone set to required
========================================
SUCCESS! Migration applied.
========================================
```

### Step 6: Restart API Gateway
- Stop your API Gateway
- Start it again
- Test order placement

---

## ✅ SOLUTION 3: EF Core Command (If you prefer command line)

1. **Stop your API Gateway** (important!)

2. **Open PowerShell** (as Administrator if needed)

3. **Run these commands:**
   ```powershell
   cd D:\Projects\FYP\FoodConnect\src\FoodConnect.API.Gateway
   dotnet ef database update --project ..\FoodConnect.Infrastructure --startup-project .
   ```

4. **You should see:**
   ```
   Applying migration '20250101000000_AddOrderCustomerInfo'.
   Done.
   ```

5. **Restart your API Gateway**

---

## 🧪 How to Verify It Worked

After applying the migration, run this query in SQL Server:

```sql
USE FoodConnectDB;
SELECT COLUMN_NAME, IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Orders' 
AND COLUMN_NAME IN ('FullName', 'Address', 'Phone', 'SpecialInstructions');
```

**You should see 4 rows:**
- FullName (NO - meaning NOT NULL)
- Address (NO - meaning NOT NULL)
- Phone (NO - meaning NOT NULL)
- SpecialInstructions (YES - meaning NULL allowed)

---

## ⚠️ Still Getting Errors?

1. **Make sure you restarted the API Gateway** after applying the migration
2. **Check API Gateway logs** for any error messages
3. **Verify columns exist** using the verification query above
4. **Clear browser cache** and try again

---

## 📝 What Was Fixed

✅ Added automatic migration on startup (in development mode)
✅ Created simple SQL script (`SIMPLE_FIX.sql`)
✅ Updated error messages to be more helpful

**The migration will now apply automatically when you restart the API Gateway!**

