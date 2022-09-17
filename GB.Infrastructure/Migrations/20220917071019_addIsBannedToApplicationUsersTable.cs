using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GB.Infrastructure.Migrations
{
    public partial class addIsBannedToApplicationUsersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<bool>(
                name: "IsBanned",
                table: "ApplicationUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "DateAdded",
                value: new DateTime(2022, 9, 17, 9, 10, 18, 660, DateTimeKind.Local).AddTicks(7990));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0d45fe11-1e9a-409b-8021-4974a8b1689d", "8460746a-4707-4290-833e-ad5e12d72c52", "SuperAdmin", "SUPERADMIN" },
                    { "77da3a4d-8f94-4a8c-ab28-2e60a75bdd8c", "6290c0d7-bab8-4bae-9b84-8ae48c08d2bb", "GuestBookUser", "GUESTBOOKUSER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ApplicationUserId", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "2816141a-d075-486b-b82d-7002d275a03b", 0, 1, "9bc71cf1-946c-45ac-99bb-d6bca995ef3f", "superadmin@guestbook.com", false, false, null, null, "SUPERADMIN", "AQAAAAEAACcQAAAAEBKRf251yde1euwNFn/lA7IJwR8g/F+/ixqZphOBIsJ3odeyjqmK5dR6mPAZe5xDVA==", null, false, "00c09821-811d-4404-a2e0-669eb357f502", false, "SuperAdmin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "0d45fe11-1e9a-409b-8021-4974a8b1689d", "2816141a-d075-486b-b82d-7002d275a03b" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "77da3a4d-8f94-4a8c-ab28-2e60a75bdd8c");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "0d45fe11-1e9a-409b-8021-4974a8b1689d", "2816141a-d075-486b-b82d-7002d275a03b" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0d45fe11-1e9a-409b-8021-4974a8b1689d");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2816141a-d075-486b-b82d-7002d275a03b");

            migrationBuilder.DropColumn(
                name: "IsBanned",
                table: "ApplicationUsers");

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
    }
}
