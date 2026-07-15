using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectIdToCharacter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "Characters",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProjectId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProjectId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProjectId",
                value: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Characters_ProjectId",
                table: "Characters",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Projects_ProjectId",
                table: "Characters",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Projects_ProjectId",
                table: "Characters");

            migrationBuilder.DropIndex(
                name: "IX_Characters_ProjectId",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "Characters");
        }
    }
}
