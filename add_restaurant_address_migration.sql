-- Migration: Add Address column to Restaurants table
-- Run this script in SQL Server Management Studio

USE FoodConnectDB;
GO

-- Check if column already exists
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Restaurants') AND name = 'Address')
BEGIN
    -- Add the Address column
    ALTER TABLE Restaurants
    ADD Address NVARCHAR(500) NOT NULL DEFAULT 'Not provided';
    
    PRINT 'Address column added successfully';
END
ELSE
BEGIN
    PRINT 'Address column already exists';
END
GO

-- Update existing records with a default value if they're empty
UPDATE Restaurants 
SET Address = 'Not provided'
WHERE Address IS NULL OR Address = '';
GO

-- Verify the column exists
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Restaurants'
    AND COLUMN_NAME = 'Address';
GO

PRINT 'Migration completed successfully!';
GO

