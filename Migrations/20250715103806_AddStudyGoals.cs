using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBrew.Migrations
{
    /// <inheritdoc />
    public partial class AddStudyGoals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "StudyGoals");

            migrationBuilder.DropColumn(
                name: "TargetMinutes",
                table: "StudyGoals");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "StudyGoals",
                newName: "GoalTitle");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "StudyGoals",
                newName: "DueDate");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "StudyGoals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "StudyGoals");

            migrationBuilder.RenameColumn(
                name: "GoalTitle",
                table: "StudyGoals",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "StudyGoals",
                newName: "StartDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "StudyGoals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TargetMinutes",
                table: "StudyGoals",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
