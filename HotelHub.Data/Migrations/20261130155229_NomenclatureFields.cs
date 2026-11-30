using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class NomenclatureFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "nom",
                table: "RoomTypes",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "nom",
                table: "RoomTypes",
                type: "bit",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "nom",
                table: "MealPlans",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "nom",
                table: "MealPlans",
                type: "bit",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "UQ_RoomTypes_Code",
                schema: "nom",
                table: "RoomTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_MealPlans_Code",
                schema: "nom",
                table: "MealPlans",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UQ_RoomTypes_Code",
                schema: "nom",
                table: "RoomTypes");

            migrationBuilder.DropIndex(
                name: "UQ_MealPlans_Code",
                schema: "nom",
                table: "MealPlans");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "nom",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "nom",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "nom",
                table: "MealPlans");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "nom",
                table: "MealPlans");
        }
    }
}
