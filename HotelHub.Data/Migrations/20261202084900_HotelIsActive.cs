using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class HotelIsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "hotel",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "hotel",
                table: "Hotels");
        }
    }
}
