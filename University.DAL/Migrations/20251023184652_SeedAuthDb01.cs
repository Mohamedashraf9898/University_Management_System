using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace University.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedAuthDb01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Students",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ConfirmPassword",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "387e9745-000c-48a4-a41f-42a781a53b8e", null, "Admin", "ADMIN" },
                    { "996d840c-d84b-4748-a44f-358ff87bd8a6", null, "Student", "STUDENT" },
                    { "cd14774a-d761-4a6b-9a0c-022b04b42f89", null, "Instructor", "INSTRUCTOR" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "Fname", "Lname", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "423aa897-9ce3-4f98-a037-1a49ec3552e5", 0, "456cc237-8bb1-4dc5-be23-34195d865d0e", "admin@university.gov", false, "Tia", "Mohamed", false, null, "ADMIN@UNIVERSITY.GOV", "ADMIN@UNIVERSITY.GOV", "AQAAAAIAAYagAAAAELJM81nR6mx0CaAFN30bBJGyl/2EPWn/K9iP8CzhkCI6yTh/lKQx+PAXl9IDLvBGJA==", null, false, "a2ba7084-a6e0-4777-ab7f-9879c863d4f6", false, "admin@university.gov" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "387e9745-000c-48a4-a41f-42a781a53b8e", "423aa897-9ce3-4f98-a037-1a49ec3552e5" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "996d840c-d84b-4748-a44f-358ff87bd8a6");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cd14774a-d761-4a6b-9a0c-022b04b42f89");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "387e9745-000c-48a4-a41f-42a781a53b8e", "423aa897-9ce3-4f98-a037-1a49ec3552e5" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "387e9745-000c-48a4-a41f-42a781a53b8e");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "423aa897-9ce3-4f98-a037-1a49ec3552e5");

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Students",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ConfirmPassword",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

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
    }
}
