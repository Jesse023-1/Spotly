using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Spotly.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    ResourceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Capacity = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.ResourceId);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ResourceId = table.Column<int>(type: "int", nullable: false),
                    Start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    End = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.CheckConstraint("CK_Booking_EndAfterStart", "[End] > [Start]");
                    table.ForeignKey(
                        name: "FK_Bookings_Resources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "Resources",
                        principalColumn: "ResourceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Resources",
                columns: new[] { "ResourceId", "Capacity", "Category", "Code", "IsActive", "Location", "Name" },
                values: new object[,]
                {
                    { 1, 30, "Lab", "A101", true, "Building A, 1st floor", "Computer Lab" },
                    { 2, 35, "Room", "A102", true, "Building A, 1st floor", "Mathematics Room" },
                    { 3, 6, "Room", "B201", true, "Library, 2nd floor", "Study Room 1" },
                    { 4, 6, "Room", "B202", true, "Library, 2nd floor", "Study Room 2" },
                    { 5, 24, "Lab", "C110", true, "Building C, 1st floor", "Chemistry Lab" },
                    { 6, 16, "Lab", "C210", true, "Building C, 2nd floor", "Media Lab" },
                    { 7, null, "Equipment", "PRJ-01", true, "IT desk", "Projector Epson" },
                    { 8, null, "Equipment", "PRJ-02", true, "IT desk", "Projector BenQ" },
                    { 9, null, "Equipment", "LAP-01", true, "IT desk", "Laptop Dell Latitude" },
                    { 10, null, "Equipment", "LAP-02", true, "IT desk", "Laptop MacBook Air" },
                    { 11, null, "Equipment", "CAM-01", true, "Media Lab", "Camera Canon EOS" },
                    { 12, 12, "Room", "D300", false, "Building D, 3rd floor", "Conference Room" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "BookingId", "CreatedAt", "End", "ResourceId", "Start", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 12, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), "Approved", "member-1" },
                    { 2, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 15, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 12, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), "Pending", "member-2" },
                    { 3, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 12, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), "Approved", "member-1" },
                    { 4, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 16, 0, 0, 0, DateTimeKind.Unspecified), 7, new DateTime(2026, 12, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), "Pending", "member-3" },
                    { 5, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 12, 0, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2026, 12, 9, 9, 0, 0, 0, DateTimeKind.Unspecified), "Approved", "member-2" },
                    { 6, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 17, 0, 0, 0, DateTimeKind.Unspecified), 9, new DateTime(2026, 12, 9, 13, 0, 0, 0, DateTimeKind.Unspecified), "Rejected", "member-3" },
                    { 7, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), 11, new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "Pending", "member-1" },
                    { 8, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 15, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2026, 12, 10, 13, 0, 0, 0, DateTimeKind.Unspecified), "Cancelled", "member-2" },
                    { 9, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 10, 30, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 12, 11, 9, 0, 0, 0, DateTimeKind.Unspecified), "Approved", "member-3" },
                    { 10, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2026, 12, 11, 13, 0, 0, 0, DateTimeKind.Unspecified), "Pending", "member-1" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ResourceId_Start_End",
                table: "Bookings",
                columns: new[] { "ResourceId", "Start", "End" });

            migrationBuilder.CreateIndex(
                name: "IX_Resources_Code",
                table: "Resources",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Resources");
        }
    }
}
