using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectGreenCarWash.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_ADDONS",
                columns: table => new
                {
                    AddOnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_ADDONS", x => x.AddOnId);
                });

            migrationBuilder.CreateTable(
                name: "T_CUSTOMERS",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_CUSTOMERS", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "T_SERVICE_PACKAGES",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_SERVICE_PACKAGES", x => x.PackageId);
                });

            migrationBuilder.CreateTable(
                name: "T_WASHERS",
                columns: table => new
                {
                    WasherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AverageRating = table.Column<decimal>(type: "decimal(3,2)", nullable: false, defaultValue: 0.00m),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_WASHERS", x => x.WasherId);
                });

            migrationBuilder.CreateTable(
                name: "T_CARS",
                columns: table => new
                {
                    CarId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Make = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_CARS", x => x.CarId);
                    table.ForeignKey(
                        name: "FK_T_CARS_T_CUSTOMERS_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "T_CUSTOMERS",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "T_BOOKINGS",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    WasherId = table.Column<int>(type: "int", nullable: true),
                    CarId = table.Column<int>(type: "int", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_BOOKINGS", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_T_BOOKINGS_T_CARS_CarId",
                        column: x => x.CarId,
                        principalTable: "T_CARS",
                        principalColumn: "CarId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_T_BOOKINGS_T_CUSTOMERS_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "T_CUSTOMERS",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_T_BOOKINGS_T_SERVICE_PACKAGES_PackageId",
                        column: x => x.PackageId,
                        principalTable: "T_SERVICE_PACKAGES",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_T_BOOKINGS_T_WASHERS_WasherId",
                        column: x => x.WasherId,
                        principalTable: "T_WASHERS",
                        principalColumn: "WasherId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "T_BOOKING_ADDONS",
                columns: table => new
                {
                    BookingAddOnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    AddOnId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_BOOKING_ADDONS", x => x.BookingAddOnId);
                    table.ForeignKey(
                        name: "FK_T_BOOKING_ADDONS_T_ADDONS_AddOnId",
                        column: x => x.AddOnId,
                        principalTable: "T_ADDONS",
                        principalColumn: "AddOnId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_T_BOOKING_ADDONS_T_BOOKINGS_BookingId",
                        column: x => x.BookingId,
                        principalTable: "T_BOOKINGS",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_REVIEWS",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    ReviewerId = table.Column<int>(type: "int", nullable: false),
                    RevieweeId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_REVIEWS", x => x.ReviewId);
                    table.ForeignKey(
                        name: "FK_T_REVIEWS_T_BOOKINGS_BookingId",
                        column: x => x.BookingId,
                        principalTable: "T_BOOKINGS",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_BOOKING_ADDONS_AddOnId",
                table: "T_BOOKING_ADDONS",
                column: "AddOnId");

            migrationBuilder.CreateIndex(
                name: "IX_T_BOOKING_ADDONS_BookingId",
                table: "T_BOOKING_ADDONS",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_T_BOOKINGS_CarId",
                table: "T_BOOKINGS",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_T_BOOKINGS_CustomerId",
                table: "T_BOOKINGS",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_T_BOOKINGS_PackageId",
                table: "T_BOOKINGS",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_T_BOOKINGS_WasherId",
                table: "T_BOOKINGS",
                column: "WasherId");

            migrationBuilder.CreateIndex(
                name: "IX_T_CARS_CustomerId",
                table: "T_CARS",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_T_CUSTOMERS_Email",
                table: "T_CUSTOMERS",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_T_REVIEWS_BookingId",
                table: "T_REVIEWS",
                column: "BookingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_T_WASHERS_Email",
                table: "T_WASHERS",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_BOOKING_ADDONS");

            migrationBuilder.DropTable(
                name: "T_REVIEWS");

            migrationBuilder.DropTable(
                name: "T_ADDONS");

            migrationBuilder.DropTable(
                name: "T_BOOKINGS");

            migrationBuilder.DropTable(
                name: "T_CARS");

            migrationBuilder.DropTable(
                name: "T_SERVICE_PACKAGES");

            migrationBuilder.DropTable(
                name: "T_WASHERS");

            migrationBuilder.DropTable(
                name: "T_CUSTOMERS");
        }
    }
}
