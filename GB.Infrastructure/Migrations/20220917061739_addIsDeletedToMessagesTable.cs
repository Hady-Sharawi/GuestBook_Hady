using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GB.Infrastructure.Migrations
{
    public partial class addIsDeletedToMessagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "50bab5ae-5900-4fd6-a0e4-a37e5d708041");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "e07a05f3-9d27-4752-9fad-26619127e2e5", "11bdd88d-4165-480b-8149-c615a1d02e1d" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e07a05f3-9d27-4752-9fad-26619127e2e5");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11bdd88d-4165-480b-8149-c615a1d02e1d");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Messages",
                type: "bit",
                nullable: false,
                defaultValue: false);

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

        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Messages");

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateAdded",
                value: new DateTime(2022, 9, 16, 18, 17, 3, 428, DateTimeKind.Local).AddTicks(9513));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "50bab5ae-5900-4fd6-a0e4-a37e5d708041", "4782ff9f-0664-4d63-bd0c-531c8d7fa0da", "GuestBookUser", "GUESTBOOKUSER" },
                    { "e07a05f3-9d27-4752-9fad-26619127e2e5", "e85f5c99-e770-4daf-be00-c05fe8aba802", "SuperAdmin", "SUPERADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ApplicationUserId", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "11bdd88d-4165-480b-8149-c615a1d02e1d", 0, 1, "9096a4fd-9dbb-4db2-bef3-11e4a475a93a", "superadmin@guestbook.com", false, false, null, null, "SUPERADMIN", "AQAAAAEAACcQAAAAEGJMKEjALkUtuTNC/Jkv+hLds2Tam5i5O56fsZ4iqnIN9qYrhKZHRSw6f3Sw/H5aZw==", null, false, "e9b26b77-fd3a-4bb3-9b58-75835d4a643c", false, "SuperAdmin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "e07a05f3-9d27-4752-9fad-26619127e2e5", "11bdd88d-4165-480b-8149-c615a1d02e1d" });
        }
    }
}
