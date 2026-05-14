using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SurveyBasket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "16e4850d-d075-4c48-aa04-05be9321afe5", "9af557ee-974f-4ca2-bfe6-41ab0bb5f442", true, false, "Member", "MEMBER" },
                    { "3e21cfea-40de-4294-8a4a-f1d413f2984c", "f1c6e750-6803-45b6-856a-9c414bb88fd9", false, false, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "0d873781-c7bf-4fd5-a52a-126d2a0bd450", 0, "ec08d6ec-b887-461a-8ddf-18dd17d94378", "admin@survey-basket.com", true, "Survey Basket", "Admin", false, null, "ADMIN@SURVEY-BASKET.COM", "ADMIN@SURVEY-BASKET.COM", "$AF$002$eW5uV1JYdU5rU1Z0M3pXcTcwUXp0a3pNVVJrMG5TMlYyWk1sU1ZtRkJkR1Z5YzJWeWRtbGpaV3hzTFdOaGRHbHZiaUJ2Y21VdVkyOXRjR3hsTG5OdmJURWlPdz09", null, false, "4705F8B0-5F96-4C26-82AE-C9F63A4E0F90", false, "admin@survey-basket.com" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "permissions", "polls:read", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 2, "permissions", "polls:add", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 3, "permissions", "polls:update", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 4, "permissions", "polls:delete", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 5, "permissions", "questions:read", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 6, "permissions", "questions:add", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 7, "permissions", "questions:update", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 8, "permissions", "users:read", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 9, "permissions", "users:add", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 10, "permissions", "users:update", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 11, "permissions", "roles:read", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 12, "permissions", "roles:add", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 13, "permissions", "roles:update", "3e21cfea-40de-4294-8a4a-f1d413f2984c" },
                    { 14, "permissions", "results:read", "3e21cfea-40de-4294-8a4a-f1d413f2984c" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "3e21cfea-40de-4294-8a4a-f1d413f2984c", "0d873781-c7bf-4fd5-a52a-126d2a0bd450" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "16e4850d-d075-4c48-aa04-05be9321afe5");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "3e21cfea-40de-4294-8a4a-f1d413f2984c", "0d873781-c7bf-4fd5-a52a-126d2a0bd450" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "0d873781-c7bf-4fd5-a52a-126d2a0bd450");
        }
    }
}
