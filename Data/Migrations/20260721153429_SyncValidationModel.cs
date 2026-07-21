using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class SyncValidationModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scenes_ActId",
                table: "Scenes");

            migrationBuilder.DropIndex(
                name: "IX_Locations_ProjectId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Characters_ProjectId",
                table: "Characters");

            migrationBuilder.DropIndex(
                name: "IX_Acts_ProjectId",
                table: "Acts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Scenes_ActId",
                table: "Scenes",
                column: "ActId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ProjectId",
                table: "Locations",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Characters_ProjectId",
                table: "Characters",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Acts_ProjectId",
                table: "Acts",
                column: "ProjectId");
        }
    }
}
