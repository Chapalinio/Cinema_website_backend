using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLL.Migrations;

/// <inheritdoc />
public partial class _20261204141258_addFilmSuggestions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FilmSuggestions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: false),
                Genre = table.Column<string>(type: "TEXT", nullable: false),
                Country = table.Column<string>(type: "TEXT", nullable: false),
                PosterUrl = table.Column<string>(type: "TEXT", nullable: false),
                FilmUrl = table.Column<string>(type: "TEXT", nullable: false),
                ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false),
                LengthInMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                UserId = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FilmSuggestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_FilmSuggestions_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FilmSuggestions_UserId",
            table: "FilmSuggestions",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FilmSuggestions");
    }
}
