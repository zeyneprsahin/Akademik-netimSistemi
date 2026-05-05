using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YönetimSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseScheduleFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DayOfWeek",
                table: "CourseSchedules",
                newName: "Day");

            migrationBuilder.AlterColumn<string>(
                name: "StartTime",
                table: "CourseSchedules",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AlterColumn<string>(
                name: "EndTime",
                table: "CourseSchedules",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Day",
                table: "CourseSchedules",
                newName: "DayOfWeek");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "StartTime",
                table: "CourseSchedules",
                type: "time",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "EndTime",
                table: "CourseSchedules",
                type: "time",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
