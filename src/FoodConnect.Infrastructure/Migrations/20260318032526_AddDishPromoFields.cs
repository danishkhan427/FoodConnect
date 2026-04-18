using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodConnect.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDishPromoFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoImagePath",
                table: "Restaurants");

            migrationBuilder.AddColumn<string>(
                name: "PromoCode",
                table: "Dishes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PromoDiscountPercentage",
                table: "Dishes",
                type: "decimal(5,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PromoCode",
                table: "Dishes");

            migrationBuilder.DropColumn(
                name: "PromoDiscountPercentage",
                table: "Dishes");

            migrationBuilder.AddColumn<string>(
                name: "LogoImagePath",
                table: "Restaurants",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
