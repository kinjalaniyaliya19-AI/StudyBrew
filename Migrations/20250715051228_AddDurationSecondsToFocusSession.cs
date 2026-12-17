using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBrew.Migrations
{
    /// <inheritdoc />
    public partial class AddDurationSecondsToFocusSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DurationMinutes",
                table: "FocusSessions",
                newName: "DurationSeconds");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DurationSeconds",
                table: "FocusSessions",
                newName: "DurationMinutes");
        }
    }
}
