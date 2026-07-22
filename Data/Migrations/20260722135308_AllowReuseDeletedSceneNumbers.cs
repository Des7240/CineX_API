using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineX_API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AllowReuseDeletedSceneNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scenes_ActId_SceneNumber",
                table: "Scenes");

            migrationBuilder.CreateIndex(
                name: "IX_Scenes_ActId_SceneNumber",
                table: "Scenes",
                columns: new[] { "ActId", "SceneNumber" },
                unique: true,
                filter: "\"IsDeleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scenes_ActId_SceneNumber",
                table: "Scenes");

            migrationBuilder.CreateIndex(
                name: "IX_Scenes_ActId_SceneNumber",
                table: "Scenes",
                columns: new[] { "ActId", "SceneNumber" },
                unique: true);
        }
    }
}
