using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Migrations
{
    /// <inheritdoc />
    public partial class new22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "isAdmin", "userBirthDate", "userEmail", "userGender", "userName", "userPass" },
                values: new object[] { 2, true, new DateTime(2003, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "mohammad@gmail.com", false, "Admin", "1234" });
        }
    }
}
