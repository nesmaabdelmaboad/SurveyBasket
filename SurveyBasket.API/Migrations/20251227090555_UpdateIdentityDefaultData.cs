using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SurveyBasket.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIdentityDefaultData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14,
                column: "RoleId",
                value: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "019b5f05-109b-71ac-bbd0-1543b80178a9", "019b5f05-109b-78a1-9393-f1990a5a7d58", true, false, "Member", "MEMBER" },
                    { "019b5f05-109b-7d57-b81a-90ca7bf87de6", "019b5f05-109b-7bd7-9d47-3b7ff87a444f", false, false, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "IsDisabled", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "019b5f05-109b-7035-bba7-4943ce87e6cc", 0, "019b5f05-109b-727b-a816-362dab26f634", "admin@survey-basket.com", true, "Survey Basket", false, "Admin", false, null, "ADMIN@SURVEY-BASKET.COM", "ADMIN@SURVEY-BASKET.COM", "$AF$002$eW5uV1JYdU5rU1Z0M3pXcTcwUXp0a3pNVVJrMG5TMlYyWk1sU1ZtRkJkR1Z5YzJWeWRtbGpaV3hzTFdOaGRHbHZiaUJ2Y21VdVkyOXRjR3hsTG5OdmJURWlPdz09", null, false, "4705F8B0-5F96-4C26-82AE-C9F63A4E0F90", false, "admin@survey-basket.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "019b5f05-109b-7d57-b81a-90ca7bf87de6", "019b5f05-109b-7035-bba7-4943ce87e6cc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019b5f05-109b-71ac-bbd0-1543b80178a9");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "019b5f05-109b-7d57-b81a-90ca7bf87de6", "019b5f05-109b-7035-bba7-4943ce87e6cc" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019b5f05-109b-7d57-b81a-90ca7bf87de6");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "019b5f05-109b-7035-bba7-4943ce87e6cc");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14,
                column: "RoleId",
                value: "3e21cfea-40de-4294-8a4a-f1d413f2984c");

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
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "IsDisabled", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "0d873781-c7bf-4fd5-a52a-126d2a0bd450", 0, "ec08d6ec-b887-461a-8ddf-18dd17d94378", "admin@survey-basket.com", true, "Survey Basket", false, "Admin", false, null, "ADMIN@SURVEY-BASKET.COM", "ADMIN@SURVEY-BASKET.COM", "$AF$002$eW5uV1JYdU5rU1Z0M3pXcTcwUXp0a3pNVVJrMG5TMlYyWk1sU1ZtRkJkR1Z5YzJWeWRtbGpaV3hzTFdOaGRHbHZiaUJ2Y21VdVkyOXRjR3hsTG5OdmJURWlPdz09", null, false, "4705F8B0-5F96-4C26-82AE-C9F63A4E0F90", false, "admin@survey-basket.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "3e21cfea-40de-4294-8a4a-f1d413f2984c", "0d873781-c7bf-4fd5-a52a-126d2a0bd450" });
        }
    }
}
