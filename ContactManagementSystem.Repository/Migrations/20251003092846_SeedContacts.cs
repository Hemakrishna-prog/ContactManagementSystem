using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContactManagementSystem.Repository.Migrations
{
    /// <inheritdoc />
    public partial class SeedContacts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
