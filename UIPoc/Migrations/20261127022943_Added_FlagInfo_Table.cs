using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UIPooc.Migrations
{
    /// <inheritdoc />
    public partial class Added_FlagInfo_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Flags",
                columns: table => new
                {
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    EntityType = table.Column<int>(type: "int", nullable: false),
                    FlagOn = table.Column<bool>(type: "bit", nullable: false),
                    FlagDate = table.Column<DateOnly>(type: "date", nullable: false),
                    FlagMax = table.Column<float>(type: "real", nullable: false),
                    FlagMin = table.Column<float>(type: "real", nullable: false),
                    DayPercentageThreshold = table.Column<int>(type: "int", nullable: false),
                    AllTimeHighLow = table.Column<bool>(type: "bit", nullable: false),
                    MaxReminderDays = table.Column<int>(type: "int", nullable: false),
                    ReminderDays = table.Column<int>(type: "int", nullable: false),
                    FlagMessage = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flags", x => new { x.EntityType, x.EntityId });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Flags");
        }
    }
}
