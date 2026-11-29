using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UIPooc.Migrations
{
    /// <inheritdoc />
    public partial class Added_FlagId_ToFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Flags",
                table: "Flags");

            migrationBuilder.AddColumn<int>(
                name: "FlagId",
                table: "Flags",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Flags",
                table: "Flags",
                column: "FlagId");

            migrationBuilder.CreateIndex(
                name: "IX_Flags_EntityId",
                table: "Flags",
                column: "EntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Flags",
                table: "Flags");

            migrationBuilder.DropIndex(
                name: "IX_Flags_EntityId",
                table: "Flags");

            migrationBuilder.DropColumn(
                name: "FlagId",
                table: "Flags");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Flags",
                table: "Flags",
                columns: new[] { "EntityType", "EntityId" });
        }
    }
}
