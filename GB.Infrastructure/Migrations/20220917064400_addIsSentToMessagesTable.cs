using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GB.Infrastructure.Migrations
{
    public partial class addIsSentToMessagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5fe7ede3-58c5-4a9c-aae8-ebb09bb16710");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "bc096740-fbcc-4cb7-a3da-418ad2d8e4e3", "356b9143-9e25-40ec-9fff-57c4088667bf" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bc096740-fbcc-4cb7-a3da-418ad2d8e4e3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "356b9143-9e25-40ec-9fff-57c4088667bf");

            migrationBuilder.AddColumn<bool>(
                name: "IsSent",
                table: "Messages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateAdded",
                value: new DateTime(2022, 9, 17, 8, 43, 59, 444, DateTimeKind.Local).AddTicks(1673));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "02ea0dd5-7ab2-4117-8d6a-3767f2fdf8ed", "ecd10d3c-4af6-4c86-a160-b0be8fb7ea4f", "SuperAdmin", "SUPERADMIN" },
                    { "8e4162ec-1610-478e-896a-6d52d7568555", "532f9fa6-aa94-46b6-8204-07c8020a769b", "GuestBookUser", "GUESTBOOKUSER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ApplicationUserId", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "b9cea7cd-d72e-4ed3-b7b3-7faadd05f30b", 0, 1, "4169ba58-5033-470e-902f-092b60255eb0", "superadmin@guestbook.com", false, false, null, null, "SUPERADMIN", "AQAAAAEAACcQAAAAEEVjffH2i74Uy1EMnpWxP+5LKTLHCwyuXj1CFFRFJRf6MHpVLI9bXTmjLJd8oLsikg==", null, false, "8bbd7638-9a7d-41e7-a253-9dea262c7284", false, "SuperAdmin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "02ea0dd5-7ab2-4117-8d6a-3767f2fdf8ed", "b9cea7cd-d72e-4ed3-b7b3-7faadd05f30b" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8e4162ec-1610-478e-896a-6d52d7568555");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "02ea0dd5-7ab2-4117-8d6a-3767f2fdf8ed", "b9cea7cd-d72e-4ed3-b7b3-7faadd05f30b" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "02ea0dd5-7ab2-4117-8d6a-3767f2fdf8ed");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b9cea7cd-d72e-4ed3-b7b3-7faadd05f30b");

            migrationBuilder.DropColumn(
                name: "IsSent",
                table: "Messages");

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateAdded",
                value: new DateTime(2022, 9, 17, 8, 17, 39, 516, DateTimeKind.Local).AddTicks(3024));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5fe7ede3-58c5-4a9c-aae8-ebb09bb16710", "6c54cfb5-faf2-4d82-a30b-bff86dd7c93e", "GuestBookUser", "GUESTBOOKUSER" },
                    { "bc096740-fbcc-4cb7-a3da-418ad2d8e4e3", "c59d5a8d-bfd5-416f-9ac3-093f466bf9a4", "SuperAdmin", "SUPERADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ApplicationUserId", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "356b9143-9e25-40ec-9fff-57c4088667bf", 0, 1, "7b5e0701-3c33-47a1-a792-b41e8889b59e", "superadmin@guestbook.com", false, false, null, null, "SUPERADMIN", "AQAAAAEAACcQAAAAEPk8Fs+bR52uNx0iz4SAOk7gz9KxPw5q6ziGo/mGLym9cr07pHBm7qBb3BvyeY/jqg==", null, false, "85420956-f71e-4921-9560-f14db7e8e670", false, "SuperAdmin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "bc096740-fbcc-4cb7-a3da-418ad2d8e4e3", "356b9143-9e25-40ec-9fff-57c4088667bf" });
        }
    }
}
