using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteToActsAndScenes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Scenes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Acts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 101,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 102,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 103,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 104,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 105,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 106,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 107,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 108,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 109,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 110,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 111,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 112,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 113,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Acts",
                keyColumn: "Id",
                keyValue: 114,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 101,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 102,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 103,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 104,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 105,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 106,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 107,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 108,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 109,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 110,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 111,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 112,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 113,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 114,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 115,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 116,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 117,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 118,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 119,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 120,
                column: "IsDeleted",
                value: false);

            migrationBuilder.UpdateData(
                table: "Scenes",
                keyColumn: "Id",
                keyValue: 121,
                column: "IsDeleted",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Scenes");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Acts");
        }
    }
}
