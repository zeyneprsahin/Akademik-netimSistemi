using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YönetimSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAnnouncementFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Announcements",
                newName: "CreatedDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Announcements",
                newName: "CreatedAt");
        }
    }
}
