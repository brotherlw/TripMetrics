using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripMetricsBackendFunctionApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    C_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.C_Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    U_Id = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.U_Id);
                });

            migrationBuilder.CreateTable(
                name: "Achievements",
                columns: table => new
                {
                    A_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AchievementStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AchievementExpirationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RequiredTripCount = table.Column<int>(type: "int", nullable: false),
                    RequiredConsecutiveDays = table.Column<int>(type: "int", nullable: false),
                    RequiredDistanceKm = table.Column<int>(type: "int", nullable: false),
                    RequiredDriveDuration = table.Column<TimeOnly>(type: "time", nullable: false),
                    Daytime_ToDriveIn_Start = table.Column<TimeOnly>(type: "time", nullable: false),
                    Daytime_ToDriveIn_End = table.Column<TimeOnly>(type: "time", nullable: false),
                    RequiredTopSpeedKmH = table.Column<double>(type: "float", nullable: false),
                    RequiredAverageSpeedKmH = table.Column<double>(type: "float", nullable: false),
                    RequiredTimeOfDay = table.Column<int>(type: "int", nullable: false),
                    Category_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Achievements", x => x.A_Id);
                    table.ForeignKey(
                        name: "FK_Achievements_Categories_Category_Id",
                        column: x => x.Category_Id,
                        principalTable: "Categories",
                        principalColumn: "C_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DriverLogbooks",
                columns: table => new
                {
                    DL_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    U_Id = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DistanceKm = table.Column<double>(type: "float", nullable: false),
                    Start_Date_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    End_Date_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TopSpeedKmH = table.Column<double>(type: "float(8)", precision: 8, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverLogbooks", x => x.DL_Id);
                    table.ForeignKey(
                        name: "FK_DriverLogbooks_Users_U_Id",
                        column: x => x.U_Id,
                        principalTable: "Users",
                        principalColumn: "U_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DriverStatistics",
                columns: table => new
                {
                    U_Id = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    TotalTrips = table.Column<int>(type: "int", nullable: false),
                    TotalDistanceKm = table.Column<double>(type: "float", nullable: false),
                    AverageDistancePerTripKm = table.Column<double>(type: "float", nullable: false),
                    TotalDrivingHours = table.Column<double>(type: "float", nullable: false),
                    AverageSpeedKmH = table.Column<double>(type: "float", nullable: false),
                    TopSpeedKmH = table.Column<double>(type: "float", nullable: false),
                    FirstTripDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastTripDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalAchievements = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverStatistics", x => x.U_Id);
                    table.ForeignKey(
                        name: "FK_DriverStatistics_Users_U_Id",
                        column: x => x.U_Id,
                        principalTable: "Users",
                        principalColumn: "U_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Friendships",
                columns: table => new
                {
                    User1_Id = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    User2_Id = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Friendships", x => new { x.User1_Id, x.User2_Id });
                    table.ForeignKey(
                        name: "FK_Friendships_Users_User1_Id",
                        column: x => x.User1_Id,
                        principalTable: "Users",
                        principalColumn: "U_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Friendships_Users_User2_Id",
                        column: x => x.User2_Id,
                        principalTable: "Users",
                        principalColumn: "U_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecurringAchievements",
                columns: table => new
                {
                    RA_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Achievement_Id = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Recurrence = table.Column<int>(type: "int", nullable: false),
                    NextOccurrence = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringAchievements", x => x.RA_Id);
                    table.ForeignKey(
                        name: "FK_RecurringAchievements_Achievements_Achievement_Id",
                        column: x => x.Achievement_Id,
                        principalTable: "Achievements",
                        principalColumn: "A_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserAchievements",
                columns: table => new
                {
                    U_Id = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    A_Id = table.Column<int>(type: "int", nullable: false),
                    AchievementPercentage = table.Column<double>(type: "float", nullable: false),
                    IsDone = table.Column<bool>(type: "bit", nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAchievements", x => new { x.U_Id, x.A_Id });
                    table.ForeignKey(
                        name: "FK_UserAchievements_Achievements_A_Id",
                        column: x => x.A_Id,
                        principalTable: "Achievements",
                        principalColumn: "A_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserAchievements_Users_U_Id",
                        column: x => x.U_Id,
                        principalTable: "Users",
                        principalColumn: "U_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GPSPositions",
                columns: table => new
                {
                    G_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DL_Id = table.Column<int>(type: "int", nullable: false),
                    Date_Time = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    GPS_Coordinates = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPSPositions", x => x.G_Id);
                    table.ForeignKey(
                        name: "FK_GPSPositions_DriverLogbooks_DL_Id",
                        column: x => x.DL_Id,
                        principalTable: "DriverLogbooks",
                        principalColumn: "DL_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Achievements_Category_Id",
                table: "Achievements",
                column: "Category_Id");

            migrationBuilder.CreateIndex(
                name: "IX_DriverLogbooks_U_Id",
                table: "DriverLogbooks",
                column: "U_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_User2_Id",
                table: "Friendships",
                column: "User2_Id");

            migrationBuilder.CreateIndex(
                name: "IX_GPSPositions_DL_Id",
                table: "GPSPositions",
                column: "DL_Id");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringAchievements_Achievement_Id",
                table: "RecurringAchievements",
                column: "Achievement_Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserAchievements_A_Id",
                table: "UserAchievements",
                column: "A_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DriverStatistics");

            migrationBuilder.DropTable(
                name: "Friendships");

            migrationBuilder.DropTable(
                name: "GPSPositions");

            migrationBuilder.DropTable(
                name: "RecurringAchievements");

            migrationBuilder.DropTable(
                name: "UserAchievements");

            migrationBuilder.DropTable(
                name: "DriverLogbooks");

            migrationBuilder.DropTable(
                name: "Achievements");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
