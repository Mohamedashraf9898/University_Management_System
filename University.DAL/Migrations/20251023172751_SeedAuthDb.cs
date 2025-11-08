using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace University.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedAuthDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "10fcadf9-dc47-41b6-b0e8-330acfd79c87", null, "Admin", "ADMIN" },
                    { "30e22f40-3a27-4c3a-b9b4-fa7b9aa592b0", null, "Student", "STUDENT" },
                    { "9740ff30-bf23-43c5-a0ab-569502e70e5b", null, "Instructor", "INSTRUCTOR" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "Fname", "Lname", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "97f44d01-931c-41cf-94b6-bcb6de03dedb", 0, "d4aa9cda-76bf-4b60-ad0d-5dd59e934a91", "admin@university.gov", false, "Tia", "Mohamed", false, null, "ADMIN@UNIVERSITY.GOV", "ADMIN@UNIVERSITY.GOV", "AQAAAAIAAYagAAAAEJr4a75FJNwWSW11JLFJZELO5bMxe5SMNVKfE3AkReMCc3LU37zx3vneTZYNx0vfEw==", null, false, "51701c16-5f26-4d6f-9fd0-8012fdf776b4", false, "admin@university.gov" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "10fcadf9-dc47-41b6-b0e8-330acfd79c87", "97f44d01-931c-41cf-94b6-bcb6de03dedb" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "30e22f40-3a27-4c3a-b9b4-fa7b9aa592b0");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9740ff30-bf23-43c5-a0ab-569502e70e5b");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "10fcadf9-dc47-41b6-b0e8-330acfd79c87", "97f44d01-931c-41cf-94b6-bcb6de03dedb" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "10fcadf9-dc47-41b6-b0e8-330acfd79c87");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "97f44d01-931c-41cf-94b6-bcb6de03dedb");
        }
    }
}
