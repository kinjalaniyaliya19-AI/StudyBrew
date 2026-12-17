using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBrew.Migrations
{
    /// <inheritdoc />
    public partial class AddUserNameToChatMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Username",
                table: "ChatMessages",
                newName: "UserName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "ChatMessages",
                newName: "Username");
        }
    }
}
