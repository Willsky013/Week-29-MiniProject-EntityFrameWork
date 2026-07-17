using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Week_29_MiniProject_EntityFrameWork.Migrations
{
    /// <inheritdoc />
    public partial class SeedOffices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Offices",
                columns: new[] { "Id", "Country", "Currency", "Name" },
                values: new object[,]
                {
                    { 1, "Sweden", "SEK", "Sweden Office" },
                    { 2, "USA", "USD", "USA Office" },
                    { 3, "Germany", "EUR", "Germany Office" },
                    { 4, "Turkey", "TRY", "Turkey Office" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Offices",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Offices",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Offices",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Offices",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
