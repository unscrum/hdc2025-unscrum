using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Trility.Sample.Db.Migrations
{
    /// <inheritdoc />
    public partial class InitialDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Todo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Completed = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Todo", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Todo",
                columns: new[] { "Id", "Completed", "Title" },
                values: new object[,]
                {
                    { new Guid("1302c86c-a592-4505-9207-4a683ce78eb8"), null, "Build the Slide Deck" },
                    { new Guid("26875bea-783a-4503-bff5-08307521e2dd"), null, "Build Dev environment, SqlDb, Function, Storage, KeyVault" },
                    { new Guid("56e0e1bc-cded-4208-9baf-d1c9c63d6e87"), null, "Deploy to QA with the CD pipeline" },
                    { new Guid("61f58642-4ab5-4f71-b7ea-bbd1661a0815"), null, "Buy Ticket to HDC" },
                    { new Guid("71ab4f63-1529-4d8b-8918-f504f5e34a7d"), null, "Build Local Dev App Registration" },
                    { new Guid("77f6c520-710f-4304-b2fc-aa24f2202cba"), null, "Deploy to Dev with the CD pipeline" },
                    { new Guid("91609c6a-62e0-4f7a-b67e-06a216348bbc"), null, "Roll back QA" },
                    { new Guid("abec0f6e-0d7d-48d5-bd7d-ca52fd861b6f"), null, "Build the Build CI Pipeline" },
                    { new Guid("ae403638-68b0-472c-9c55-3967cd35accd"), null, "Present at  HDC" },
                    { new Guid("d4ad2720-2492-4089-a7b9-ca517bdb3bd0"), null, "Build out OIDC Logins for Build & Deploy" },
                    { new Guid("dd207a35-0d37-4c70-8e21-a5592fc3d26c"), null, "Write the application and db code" },
                    { new Guid("df3ad80c-a94c-40d8-8c14-b9becadebac7"), null, "Build the Build & Deploy Key Vaults" },
                    { new Guid("f39d44dd-c175-4427-89c7-ad92cab057f8"), null, "Finalize Deck" },
                    { new Guid("f9eae9a0-0278-47df-a755-50ee56ea3fbf"), null, "Build QA environment, SqlDb, Function, Storage, KeyVault" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Todo");
        }
    }
}
