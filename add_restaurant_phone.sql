-- Adds business contact phone for restaurants (matches EF migration AddRestaurantPhone).
-- Run against your FoodConnect database if you apply schema changes manually.

IF COL_LENGTH('dbo.Restaurants', 'Phone') IS NULL
BEGIN
    ALTER TABLE [dbo].[Restaurants] ADD [Phone] NVARCHAR(20) NOT NULL CONSTRAINT [DF_Restaurants_Phone] DEFAULT ('');
END
GO
