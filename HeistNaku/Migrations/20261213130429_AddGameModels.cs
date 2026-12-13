using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeistNaku.Migrations
{
    /// <inheritdoc />
    public partial class AddGameModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameRuns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    StartedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DeadlineUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FinishedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    NodesJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentNodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PuzzleQuestion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PuzzleAnswer = table.Column<int>(type: "int", nullable: true),
                    BonusNodesVisited = table.Column<int>(type: "int", nullable: false),
                    PenaltyNodesVisited = table.Column<int>(type: "int", nullable: false),
                    PuzzlesSolved = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameRuns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameRuns_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameRuns_Score",
                table: "GameRuns",
                column: "Score");

            migrationBuilder.CreateIndex(
                name: "IX_GameRuns_UserId",
                table: "GameRuns",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameRuns");
        }
    }
}
