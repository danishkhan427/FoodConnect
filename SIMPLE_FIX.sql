-- SIMPLE FIX - Copy and paste this entire script into SQL Server Management Studio
-- Then press F5 to execute

-- Step 1: Make sure we're using the right database
USE FoodConnectDB;
GO

-- Step 2: Add the columns (this will work even if they already exist)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'FullName')
BEGIN
    ALTER TABLE Orders ADD FullName NVARCHAR(200) NULL;
    PRINT 'Added FullName column';
END
ELSE
    PRINT 'FullName column already exists';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'Address')
BEGIN
    ALTER TABLE Orders ADD Address NVARCHAR(500) NULL;
    PRINT 'Added Address column';
END
ELSE
    PRINT 'Address column already exists';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'Phone')
BEGIN
    ALTER TABLE Orders ADD Phone NVARCHAR(20) NULL;
    PRINT 'Added Phone column';
END
ELSE
    PRINT 'Phone column already exists';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'SpecialInstructions')
BEGIN
    ALTER TABLE Orders ADD SpecialInstructions NVARCHAR(1000) NULL;
    PRINT 'Added SpecialInstructions column';
END
ELSE
    PRINT 'SpecialInstructions column already exists';
GO

-- Step 3: Fill in any NULL values for existing records
UPDATE Orders 
SET FullName = ISNULL(FullName, 'Customer'),
    Address = ISNULL(Address, 'Not provided'),
    Phone = ISNULL(Phone, 'Not provided')
WHERE FullName IS NULL OR Address IS NULL OR Phone IS NULL;
GO

-- Step 4: Make columns required (NOT NULL)
BEGIN TRY
    ALTER TABLE Orders ALTER COLUMN FullName NVARCHAR(200) NOT NULL;
    PRINT 'FullName set to required';
END TRY
BEGIN CATCH
    PRINT 'FullName already required or error: ' + ERROR_MESSAGE();
END CATCH
GO

BEGIN TRY
    ALTER TABLE Orders ALTER COLUMN Address NVARCHAR(500) NOT NULL;
    PRINT 'Address set to required';
END TRY
BEGIN CATCH
    PRINT 'Address already required or error: ' + ERROR_MESSAGE();
END CATCH
GO

BEGIN TRY
    ALTER TABLE Orders ALTER COLUMN Phone NVARCHAR(20) NOT NULL;
    PRINT 'Phone set to required';
END TRY
BEGIN CATCH
    PRINT 'Phone already required or error: ' + ERROR_MESSAGE();
END CATCH
GO

-- Step 5: Verify - You should see 4 rows
SELECT 'VERIFICATION:' AS Status;
SELECT 
    COLUMN_NAME AS 'Column Name',
    DATA_TYPE AS 'Type',
    CHARACTER_MAXIMUM_LENGTH AS 'Max Length',
    IS_NULLABLE AS 'Nullable'
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Orders'
    AND COLUMN_NAME IN ('FullName', 'Address', 'Phone', 'SpecialInstructions')
ORDER BY COLUMN_NAME;
GO

PRINT '';
PRINT '========================================';
PRINT 'SUCCESS! Migration applied.';
PRINT 'Please restart your API Gateway now.';
PRINT '========================================';
GO

