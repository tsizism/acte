using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UIPooc.Migrations
{
    /// <inheritdoc />
    public partial class RemoveHoldingLegacyFlagColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[Holdings]', N'U') IS NOT NULL
   AND COL_LENGTH(N'[Holdings]', N'FlagMaxIndex') IS NOT NULL
BEGIN
    INSERT INTO [Flags]
        ([EntityId], [EntityType], [FlagOn], [FlagDate], [FlagMax], [FlagMin],
         [DayPercentageThreshold], [AllTimeHighLow], [MaxReminderDays], [ReminderDays],
         [FlagMessage], [IsDeleted])
    SELECT
        h.[HoldingId], 0,
        ISNULL(h.[Flag], 0),
        ISNULL(CAST(h.[FlagDate] AS date), CAST(GETUTCDATE() AS date)),
        ISNULL(CAST(h.[FlagMaxIndex] AS real), 0),
        ISNULL(CAST(h.[FlagMinIndex] AS real), 0),
        5, 1, 5, 5,
        ISNULL(h.[FlagMessage], N'Migrated holding flag'), 0
    FROM [Holdings] h
    WHERE h.[IsDeleted] = 0
      AND NOT EXISTS (
          SELECT 1 FROM [Flags] f
          WHERE f.[EntityType] = 0 AND f.[EntityId] = h.[HoldingId] AND f.[IsDeleted] = 0);
END;

IF OBJECT_ID(N'[Equities]', N'U') IS NOT NULL
   AND COL_LENGTH(N'[Equities]', N'FlagMax') IS NOT NULL
BEGIN
    INSERT INTO [Flags]
        ([EntityId], [EntityType], [FlagOn], [FlagDate], [FlagMax], [FlagMin],
         [DayPercentageThreshold], [AllTimeHighLow], [MaxReminderDays], [ReminderDays],
         [FlagMessage], [IsDeleted])
    SELECT
        e.[EquityId], 1,
        ISNULL(e.[Flag], 0),
        ISNULL(CAST(e.[FlagDate] AS date), CAST(GETUTCDATE() AS date)),
        ISNULL(CAST(e.[FlagMax] AS real), 0),
        ISNULL(CAST(e.[FlagMin] AS real), 0),
        5, 1, 5, 5,
        ISNULL(e.[FlagMessage], N'Migrated equity flag'), 0
    FROM [Equities] e
    WHERE e.[IsDeleted] = 0
      AND NOT EXISTS (
          SELECT 1 FROM [Flags] f
          WHERE f.[EntityType] = 1 AND f.[EntityId] = e.[EquityId] AND f.[IsDeleted] = 0);
END;");

            migrationBuilder.DropColumn(
                name: "Flag",
                table: "Holdings");

            migrationBuilder.DropColumn(
                name: "FlagDate",
                table: "Holdings");

            migrationBuilder.DropColumn(
                name: "FlagMaxIndex",
                table: "Holdings");

            migrationBuilder.DropColumn(
                name: "FlagMessage",
                table: "Holdings");

            migrationBuilder.DropColumn(
                name: "FlagMinIndex",
                table: "Holdings");

            migrationBuilder.DropColumn(
                name: "Flag",
                table: "Equities");

            migrationBuilder.DropColumn(
                name: "FlagDate",
                table: "Equities");

            migrationBuilder.DropColumn(
                name: "FlagMax",
                table: "Equities");

            migrationBuilder.DropColumn(
                name: "FlagMessage",
                table: "Equities");

            migrationBuilder.DropColumn(
                name: "FlagMin",
                table: "Equities");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Flag",
                table: "Holdings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FlagDate",
                table: "Holdings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FlagMaxIndex",
                table: "Holdings",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FlagMessage",
                table: "Holdings",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FlagMinIndex",
                table: "Holdings",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Flag",
                table: "Equities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FlagDate",
                table: "Equities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FlagMax",
                table: "Equities",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "FlagMessage",
                table: "Equities",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FlagMin",
                table: "Equities",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
