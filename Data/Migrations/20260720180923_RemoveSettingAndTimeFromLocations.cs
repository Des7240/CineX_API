using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSettingAndTimeFromLocations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Setting",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "Locations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Setting",
                table: "Locations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Time",
                table: "Locations",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "NIGHT" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "EXT", "DAY" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "NIGHT" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "EXT", "DAY" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "DAY" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "EXT", "NIGHT" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "NIGHT" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "NIGHT" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "DAY" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "DAY" });

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "Setting", "Time" },
                values: new object[] { "INT", "NIGHT" });
        }
    }
}
