
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Spotly.Migrations
{
    /// <inheritdoc />
    public partial class MoreSeedResources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Resources",
                columns: new[] { "ResourceId", "Capacity", "Category", "Code", "IsActive", "Location", "Name" },
                values: new object[,]
                {
                    { 13, 24, "Lab", "C120", true, "Building C, 1st floor", "Physics Lab" },
                    { 14, 24, "Lab", "C130", true, "Building C, 1st floor", "Biology Lab" },
                    { 15, 20, "Lab", "A201", true, "Building A, 2nd floor", "Networking Lab" },
                    { 16, 4, "Room", "B203", true, "Library, 2nd floor", "Study Room 3" },
                    { 17, 40, "Room", "D210", true, "Building D, 2nd floor", "Seminar Room" },
                    { 18, 120, "Room", "E100", true, "Building E, ground floor", "Lecture Hall" },
                    { 19, 4, "Room", "C220", true, "Building C, 2nd floor", "Podcast Studio" },
                    { 20, null, "Equipment", "DOC-01", true, "IT desk", "Document Camera" },
                    { 21, null, "Equipment", "MIC-01", true, "Media Lab", "Microphone Kit" },
                    { 22, null, "Equipment", "VR-01", true, "IT desk", "VR Headset Meta Quest" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "ResourceId",
                keyValue: 22);
        }
    }
}
