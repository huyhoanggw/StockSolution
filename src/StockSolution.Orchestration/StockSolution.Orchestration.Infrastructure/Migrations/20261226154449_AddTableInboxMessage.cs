using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockSolution.Orchestration.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTableInboxMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Topic",
                table: "OutBoxMessages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "InBoxMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Consumer = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProcessAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InBoxMessages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InBoxMessages_Id_Consumer",
                table: "InBoxMessages",
                columns: new[] { "Id", "Consumer" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InBoxMessages");

            migrationBuilder.DropColumn(
                name: "Topic",
                table: "OutBoxMessages");
        }
    }
}
