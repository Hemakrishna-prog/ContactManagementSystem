using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContactManagementSystem.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditEventTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Contact",
                keyColumn: "Email",
                keyValue: "naresh@gmail.com");

            migrationBuilder.DeleteData(
                table: "Contact",
                keyColumn: "Email",
                keyValue: "ram@gmail.com");

            migrationBuilder.DeleteData(
                table: "Contact",
                keyColumn: "Email",
                keyValue: "sita@gmail.com");

            migrationBuilder.DeleteData(
                table: "Contact",
                keyColumn: "Email",
                keyValue: "suresh@gmail.com");

            migrationBuilder.CreateTable(
                name: "AuditEvents",
                columns: table => new
                {
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AppName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LoggedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEvents", x => x.Email);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditEvents");

            migrationBuilder.InsertData(
                table: "Contact",
                columns: new[] { "Email", "Address", "Name", "Phone" },
                values: new object[,]
                {
                    { "naresh@gmail.com", "Hyderabad", "Naresh", "9876543210" },
                    { "ram@gmail.com", "Mumbai", "Ram", "1112223333" },
                    { "sita@gmail.com", "Bangalore", "Sita", "9998887777" },
                    { "suresh@gmail.com", "Chennai", "Suresh", "1234567890" }
                });
        }
    }
}
