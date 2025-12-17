using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InternalIdInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InternalId",
                table: "TradePoints",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InternalId",
                table: "ALegalEntity",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ALegalEntity",
                keyColumn: "Id",
                keyValue: new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"),
                column: "InternalId",
                value: null);

            migrationBuilder.UpdateData(
                table: "TradePoints",
                keyColumn: "Id",
                keyValue: new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7"),
                column: "InternalId",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternalId",
                table: "TradePoints");

            migrationBuilder.DropColumn(
                name: "InternalId",
                table: "ALegalEntity");
        }
    }
}
