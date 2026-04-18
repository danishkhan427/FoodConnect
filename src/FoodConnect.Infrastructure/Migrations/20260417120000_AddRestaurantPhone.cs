using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodConnect.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRestaurantPhone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Idempotent: safe if the column was added manually or a previous migration attempt partially failed
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Restaurants', 'Phone') IS NULL
BEGIN
    ALTER TABLE [dbo].[Restaurants] ADD [Phone] NVARCHAR(20) NOT NULL CONSTRAINT [DF_Restaurants_Phone] DEFAULT ('');
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Restaurants', 'Phone') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE parent_object_id = OBJECT_ID(N'dbo.Restaurants') AND name = N'DF_Restaurants_Phone')
        ALTER TABLE [dbo].[Restaurants] DROP CONSTRAINT [DF_Restaurants_Phone];
    ALTER TABLE [dbo].[Restaurants] DROP COLUMN [Phone];
END
");
        }
    }
}
