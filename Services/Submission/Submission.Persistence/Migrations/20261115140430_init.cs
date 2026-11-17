using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Submission.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261115140430_init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Journals",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Abreviation = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Journals", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Articles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Scope = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Stage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                JournalId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Articles", x => x.Id);
                table.ForeignKey(
                    name: "FK_Articles_Journals_JournalId",
                    column: x => x.JournalId,
                    principalTable: "Journals",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Articles_JournalId",
            table: "Articles",
            column: "JournalId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Articles");

        migrationBuilder.DropTable(
            name: "Journals");
    }
}
