using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CountryExplorer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedCountryData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Capital", "FlagUrl", "LastUpdated", "Name", "Population" },
                values: new object[,]
                {
                    { 1, "Pretoria", "https://flagsapi.com/ZA/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "South Africa", 60000000L },
                    { 2, "Washington, D.C.", "https://flagsapi.com/US/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "United States", 331000000L },
                    { 3, "New Delhi", "https://flagsapi.com/IN/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "India", 1400000000L },
                    { 4, "Brasília", "https://flagsapi.com/BR/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Brazil", 214000000L },
                    { 5, "London", "https://flagsapi.com/GB/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "United Kingdom", 67000000L },
                    { 6, "Berlin", "https://flagsapi.com/DE/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Germany", 83000000L },
                    { 7, "Paris", "https://flagsapi.com/FR/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "France", 65000000L },
                    { 8, "Canberra", "https://flagsapi.com/AU/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Australia", 26000000L },
                    { 9, "Tokyo", "https://flagsapi.com/JP/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Japan", 125000000L },
                    { 10, "Ottawa", "https://flagsapi.com/CA/flat/64.png", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Canada", 39000000L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
