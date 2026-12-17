using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RulebookBuddy.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRulebookChunks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RulebookChunks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RulebookId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    PageNumber = table.Column<int>(type: "integer", nullable: false),
                    ChunkIndex = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RulebookChunks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RulebookChunks_Rulebooks_RulebookId",
                        column: x => x.RulebookId,
                        principalTable: "Rulebooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RulebookChunks_RulebookId_ChunkIndex",
                table: "RulebookChunks",
                columns: new[] { "RulebookId", "ChunkIndex" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RulebookChunks");
        }
    }
}
