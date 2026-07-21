using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineX_API.Data.Migrations;

[DbContext(typeof(CineXDbContext))]
[Migration("20260721150000_AddValidationConstraints")]
public partial class AddValidationConstraints : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "UPDATE \"Scenes\" SET \"SceneNumber\" = UPPER(BTRIM(\"SceneNumber\")) WHERE \"SceneNumber\" IS NOT NULL;");
        migrationBuilder.AddCheckConstraint(
            name: "CK_Scenes_SceneNumber_Format",
            table: "Scenes",
            sql: "\"SceneNumber\" ~ '^[0-9]{1,4}[A-Z]?$'");
        migrationBuilder.Sql("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Projects_Title_CI\" ON \"Projects\" (LOWER(\"Title\"));");
        migrationBuilder.Sql("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Acts_ProjectId_Title_CI\" ON \"Acts\" (\"ProjectId\", LOWER(\"Title\"));");
        migrationBuilder.Sql("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Characters_ProjectId_Name_CI\" ON \"Characters\" (\"ProjectId\", LOWER(\"Name\"));");
        migrationBuilder.Sql("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Locations_ProjectId_Name_CI\" ON \"Locations\" (\"ProjectId\", LOWER(\"Name\"), \"Setting\", \"Time\");");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_Title",
            table: "Projects",
            column: "Title",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Acts_ProjectId_SequenceOrder",
            table: "Acts",
            columns: new[] { "ProjectId", "SequenceOrder" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Scenes_ActId_SceneNumber",
            table: "Scenes",
            columns: new[] { "ActId", "SceneNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Characters_ProjectId_Name",
            table: "Characters",
            columns: new[] { "ProjectId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Locations_ProjectId_Name_Setting_Time",
            table: "Locations",
            columns: new[] { "ProjectId", "Name", "Setting", "Time" },
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Projects_Title", table: "Projects");
        migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Projects_Title_CI\";");
        migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Acts_ProjectId_Title_CI\";");
        migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Characters_ProjectId_Name_CI\";");
        migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Locations_ProjectId_Name_CI\";");
        migrationBuilder.DropIndex(name: "IX_Acts_ProjectId_SequenceOrder", table: "Acts");
        migrationBuilder.DropIndex(name: "IX_Scenes_ActId_SceneNumber", table: "Scenes");
        migrationBuilder.DropIndex(name: "IX_Characters_ProjectId_Name", table: "Characters");
        migrationBuilder.DropIndex(name: "IX_Locations_ProjectId_Name_Setting_Time", table: "Locations");
        migrationBuilder.DropCheckConstraint(name: "CK_Scenes_SceneNumber_Format", table: "Scenes");
    }
}
