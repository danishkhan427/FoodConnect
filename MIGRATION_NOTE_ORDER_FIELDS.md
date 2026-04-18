# Migration Required: Order Customer Information Fields

## Overview
New fields have been added to the `Order` entity to store customer delivery information:
- `FullName` (string, required, max 200 chars)
- `Address` (string, required, max 500 chars)
- `Phone` (string, required, max 20 chars)
- `SpecialInstructions` (string, optional, max 1000 chars)

## Steps to Apply Migration

1. Navigate to the API Gateway project:
   ```bash
   cd src/FoodConnect.API.Gateway
   ```

2. Create a new migration:
   ```bash
   dotnet ef migrations add AddOrderCustomerInfo --project ../FoodConnect.Infrastructure --startup-project .
   ```

3. Review the generated migration file to ensure it's correct:
   - Location: `src/FoodConnect.Infrastructure/Migrations/`
   - The migration should add the four new columns to the `Orders` table

4. Apply the migration to the database:
   ```bash
   dotnet ef database update --project ../FoodConnect.Infrastructure --startup-project .
   ```

## Verification

After applying the migration, verify in SQL Server Management Studio:
- The `Orders` table should have the new columns: `FullName`, `Address`, `Phone`, `SpecialInstructions`
- All columns should allow NULL initially (for existing records)
- New orders will require these fields

## Notes

- Existing orders will have NULL values for these new fields
- The application will require these fields for new orders
- Make sure to backup your database before running migrations in production

