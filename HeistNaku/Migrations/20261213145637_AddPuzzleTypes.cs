using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeistNaku.Migrations
{
    /// <inheritdoc />
    public partial class AddPuzzleTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PuzzleRevealUntilUtc",
                table: "GameRuns",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PuzzleType",
                table: "GameRuns",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PuzzleRevealUntilUtc",
                table: "GameRuns");

            migrationBuilder.DropColumn(
                name: "PuzzleType",
                table: "GameRuns");
        }
    }
}
