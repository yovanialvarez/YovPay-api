using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YovPay.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { new Guid("a08646b0-51b2-4922-a3aa-8e3b72cb9e05"), "$2a$11$bybDFJCnci4CYMIiRUyQDOnWtgtq4ykLmLpx6yfByhp4U0pDl90VO", 0, "admin" },
                    { new Guid("d1fa77f5-6cd1-48b7-8f02-0d239d88d125"), "$2a$11$GLNGUvBvzsDAy.petjF6veNNMuda5GzwZdv2zG7uNjrx6YBVvVD/m", 1, "merchant1" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("a08646b0-51b2-4922-a3aa-8e3b72cb9e05"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d1fa77f5-6cd1-48b7-8f02-0d239d88d125"));
        }
    }
}
