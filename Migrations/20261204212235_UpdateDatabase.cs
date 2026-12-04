using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Spotly.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Classroom_ClassroomId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Students_StudentId",
                table: "Bookings");

            migrationBuilder.DropTable(
                name: "Classroom");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ClassroomId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_StudentId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "ClassroomId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Equipment",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "StudentId",
                table: "Bookings",
                newName: "ResourceId");

            migrationBuilder.RenameColumn(
                name: "BookedDate",
                table: "Bookings",
                newName: "Start");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Bookings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                table: "Bookings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Bookings",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Bookings",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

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

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "End", "Start", "Status", "UserId" },
                values: new object[] { new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), "Approved", "member-1" });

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

            migrationBuilder.AddCheckConstraint(
                name: "CK_Booking_EndAfterStart",
                table: "Bookings",
                sql: "[End] > [Start]");

            migrationBuilder.CreateIndex(
                name: "IX_Resources_Code",
                table: "Resources",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Resources_ResourceId",
                table: "Bookings",
                column: "ResourceId",
                principalTable: "Resources",
                principalColumn: "ResourceId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Resources_ResourceId",
                table: "Bookings");

            migrationBuilder.DropTable(
                name: "Resources");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ResourceId_Start_End",
                table: "Bookings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Booking_EndAfterStart",
                table: "Bookings");

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "End",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "Start",
                table: "Bookings",
                newName: "BookedDate");

            migrationBuilder.RenameColumn(
                name: "ResourceId",
                table: "Bookings",
                newName: "StudentId");

            migrationBuilder.AddColumn<int>(
                name: "ClassroomId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Equipment",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Classroom",
                columns: table => new
                {
                    ClassroomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassroomName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassroomNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassroomType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classroom", x => x.ClassroomId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentLastName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 1,
                columns: new[] { "BookedDate", "ClassroomId", "Equipment" },
                values: new object[] { new DateTime(2026, 12, 4, 14, 30, 0, 0, DateTimeKind.Unspecified), 1, null });

            migrationBuilder.InsertData(
                table: "Classroom",
                columns: new[] { "ClassroomId", "ClassroomName", "ClassroomNumber", "ClassroomType" },
                values: new object[,]
                {
                    { 1, "Computer Lab", "A101", "Laboratory" },
                    { 2, "Mathematics Room", "A102", "Lecture" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "StudentFirstName", "StudentLastName" },
                values: new object[,]
                {
                    { 1, "John", "Smith" },
                    { 2, "Emma", "Brown" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ClassroomId",
                table: "Bookings",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_StudentId",
                table: "Bookings",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Classroom_ClassroomId",
                table: "Bookings",
                column: "ClassroomId",
                principalTable: "Classroom",
                principalColumn: "ClassroomId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Students_StudentId",
                table: "Bookings",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
