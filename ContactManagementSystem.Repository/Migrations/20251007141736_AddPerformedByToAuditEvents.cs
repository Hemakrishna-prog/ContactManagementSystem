using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContactManagementSystem.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformedByToAuditEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PerformedBy",
                table: "AuditEvents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PerformedBy",
                table: "AuditEvents");
        }
    }
}
