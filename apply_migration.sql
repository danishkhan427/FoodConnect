-- Apply Migration: AddOrderCustomerInfo
-- Run this script in SQL Server Management Studio or Azure Data Studio
-- This adds the customer information columns to the Orders table

USE FoodConnectDB;
GO

-- Check if columns already exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'FullName')
BEGIN
    -- Add the new columns as nullable first
    ALTER TABLE Orders
    ADD FullName NVARCHAR(200) NULL,
        Address NVARCHAR(500) NULL,
        Phone NVARCHAR(20) NULL,
        SpecialInstructions NVARCHAR(1000) NULL;
    
    PRINT 'Columns added successfully';
END
ELSE
BEGIN
    PRINT 'Columns already exist';
END
GO

-- Update existing records with default values (if any exist)
UPDATE Orders 
SET FullName = COALESCE(FullName, 'Customer'), 
    Address = COALESCE(Address, 'Not provided'), 
    Phone = COALESCE(Phone, 'Not provided')
WHERE FullName IS NULL OR Address IS NULL OR Phone IS NULL;
GO

-- Make FullName, Address, and Phone required (non-nullable)
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'FullName' AND is_nullable = 1)
BEGIN
    ALTER TABLE Orders
    ALTER COLUMN FullName NVARCHAR(200) NOT NULL;
    
    ALTER TABLE Orders
    ALTER COLUMN Address NVARCHAR(500) NOT NULL;
    
    ALTER TABLE Orders
    ALTER COLUMN Phone NVARCHAR(20) NOT NULL;
    
    PRINT 'Columns set to NOT NULL';
END
GO

-- Update the migration history table (if it exists)
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = '__EFMigrationsHistory')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId = '20250101000000_AddOrderCustomerInfo')
    BEGIN
        INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
        VALUES ('20250101000000_AddOrderCustomerInfo', '8.0.0');
        PRINT 'Migration history updated';
    END
    ELSE
    BEGIN
        PRINT 'Migration already in history';
    END
END
ELSE
BEGIN
    PRINT 'Migration history table does not exist (this is OK if using EF Core)';
END
GO

-- Verify the columns exist
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Orders'
    AND COLUMN_NAME IN ('FullName', 'Address', 'Phone', 'SpecialInstructions')
ORDER BY COLUMN_NAME;
GO

PRINT 'Migration completed successfully!';
PRINT 'You can now restart your API Gateway and test order placement.';

