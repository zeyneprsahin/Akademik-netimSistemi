using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YönetimSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClassroomCrudFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RoomNumber",
                table: "Classrooms",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Classrooms",
                newName: "RoomNumber");
        }
    }
}
