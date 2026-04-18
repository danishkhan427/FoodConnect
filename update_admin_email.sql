-- Update Admin Email to danishdeveloper22@gmail.com
-- This script will:
-- 1. Change the existing customer's email to a backup email
-- 2. Update the admin email to danishdeveloper22@gmail.com

USE FoodConnectDB;
GO

DECLARE @TargetEmail NVARCHAR(255) = 'danishdeveloper22@gmail.com';
DECLARE @AdminId INT;
DECLARE @ExistingUserId INT;

-- Get the admin user ID
SELECT @AdminId = Id FROM Users WHERE Role = 1;

-- Check if another user has the target email
SELECT @ExistingUserId = Id FROM Users WHERE Email = @TargetEmail AND Id != @AdminId;

IF @ExistingUserId IS NOT NULL
BEGIN
    -- Change the existing user's email to a backup email
    UPDATE Users 
    SET Email = 'danishdeveloper22_backup_' + CAST(@ExistingUserId AS NVARCHAR(10)) + '@foodconnect.com'
    WHERE Id = @ExistingUserId;
    
    PRINT 'Changed existing user (ID: ' + CAST(@ExistingUserId AS NVARCHAR(10)) + ') email to backup email.';
END

-- Update the admin user email
UPDATE Users 
SET Email = @TargetEmail 
WHERE Role = 1 AND Id = @AdminId;

PRINT 'Admin email updated successfully to: ' + @TargetEmail;

-- Verify the update
SELECT Id, Name, Email, Role 
FROM Users 
WHERE Role = 1;

GO
