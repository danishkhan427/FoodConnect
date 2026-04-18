-- Add Password Reset Token columns to Users table
-- Run this script in SQL Server Management Studio or Azure Data Studio

USE FoodConnectDB; -- Replace with your database name if different
GO

-- Check if PasswordResetToken column already exists
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'PasswordResetToken')
BEGIN
    -- Add PasswordResetToken column as nullable
    ALTER TABLE Users
    ADD PasswordResetToken NVARCHAR(500) NULL;
    
    PRINT 'PasswordResetToken column added successfully';
END
ELSE
BEGIN
    PRINT 'PasswordResetToken column already exists';
END
GO

-- Check if PasswordResetTokenExpiry column already exists
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'PasswordResetTokenExpiry')
BEGIN
    -- Add PasswordResetTokenExpiry column as nullable
    ALTER TABLE Users
    ADD PasswordResetTokenExpiry DATETIME2 NULL;
    
    PRINT 'PasswordResetTokenExpiry column added successfully';
END
ELSE
BEGIN
    PRINT 'PasswordResetTokenExpiry column already exists';
END
GO

-- Verify the columns exist
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Users'
    AND COLUMN_NAME IN ('PasswordResetToken', 'PasswordResetTokenExpiry')
ORDER BY COLUMN_NAME;
GO

PRINT 'Migration completed successfully!';
PRINT 'You can now restart your API Gateway and test the password reset functionality.';
GO

