using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodConnect.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDiscountToDish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DiscountPercentage",
                table: "Dishes",
                type: "decimal(5,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountPercentage",
                table: "Dishes");
        }
    }
}
