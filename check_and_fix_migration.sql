-- Quick Check and Fix Script for Order Migration
-- Run this in SQL Server Management Studio

USE FoodConnectDB;
GO

-- Step 1: Check if columns exist
PRINT '=== Checking current state ===';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Orders'
    AND COLUMN_NAME IN ('FullName', 'Address', 'Phone', 'SpecialInstructions')
ORDER BY COLUMN_NAME;

-- Step 2: Add columns if they don't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'FullName')
BEGIN
    PRINT '';
    PRINT '=== Adding missing columns ===';
    
    ALTER TABLE Orders
    ADD FullName NVARCHAR(200) NULL,
        Address NVARCHAR(500) NULL,
        Phone NVARCHAR(20) NULL,
        SpecialInstructions NVARCHAR(1000) NULL;
    
    PRINT 'Columns added successfully';
END
ELSE
BEGIN
    PRINT '';
    PRINT '=== Columns already exist ===';
END
GO

-- Step 3: Update existing records (if any)
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'FullName' AND is_nullable = 1)
BEGIN
    PRINT '';
    PRINT '=== Updating existing records ===';
    
    UPDATE Orders 
    SET FullName = COALESCE(FullName, 'Customer'), 
        Address = COALESCE(Address, 'Not provided'), 
        Phone = COALESCE(Phone, 'Not provided')
    WHERE FullName IS NULL OR Address IS NULL OR Phone IS NULL;
    
    PRINT 'Existing records updated';
END
GO

-- Step 4: Make columns required
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'FullName' AND is_nullable = 1)
BEGIN
    PRINT '';
    PRINT '=== Making columns required ===';
    
    ALTER TABLE Orders
    ALTER COLUMN FullName NVARCHAR(200) NOT NULL;
    
    ALTER TABLE Orders
    ALTER COLUMN Address NVARCHAR(500) NOT NULL;
    
    ALTER TABLE Orders
    ALTER COLUMN Phone NVARCHAR(20) NOT NULL;
    
    PRINT 'Columns set to NOT NULL';
END
GO

-- Step 5: Update migration history
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20250101000000_AddOrderCustomerInfo')
    BEGIN
        PRINT '';
        PRINT '=== Updating migration history ===';
        INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
        VALUES ('20250101000000_AddOrderCustomerInfo', '8.0.0');
        PRINT 'Migration history updated';
    END
END
GO

-- Step 6: Final verification
PRINT '';
PRINT '=== Final Verification ===';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE,
    CASE 
        WHEN IS_NULLABLE = 'NO' THEN 'Required ✓'
        ELSE 'Optional'
    END AS Status
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Orders'
    AND COLUMN_NAME IN ('FullName', 'Address', 'Phone', 'SpecialInstructions')
ORDER BY COLUMN_NAME;

PRINT '';
PRINT '=== MIGRATION COMPLETE ===';
PRINT 'Please restart your API Gateway and test order placement.';
GO

