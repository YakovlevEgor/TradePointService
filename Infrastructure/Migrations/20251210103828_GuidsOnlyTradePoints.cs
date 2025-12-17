using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GuidsOnlyTradePoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ALegalEntityTradePoint_ALegalEntity_LegalEntityId",
                table: "ALegalEntityTradePoint");

            migrationBuilder.DropForeignKey(
                name: "FK_ALegalEntityTradePoint_TradePoints_LegalId",
                table: "ALegalEntityTradePoint");

            migrationBuilder.DeleteData(
                table: "ALegalEntityTradePoint",
                keyColumns: new[] { "LegalEntityId", "LegalId" },
                keyValues: new object[] { new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7") });

            migrationBuilder.DropColumn(
                name: "LegalId",
                table: "TradePoints");

            migrationBuilder.RenameColumn(
                name: "LegalId",
                table: "ALegalEntityTradePoint",
                newName: "TradePointsId");

            migrationBuilder.RenameColumn(
                name: "LegalEntityId",
                table: "ALegalEntityTradePoint",
                newName: "LegalEntitiesId");

            migrationBuilder.RenameIndex(
                name: "IX_ALegalEntityTradePoint_LegalId",
                table: "ALegalEntityTradePoint",
                newName: "IX_ALegalEntityTradePoint_TradePointsId");

            migrationBuilder.AddForeignKey(
                name: "FK_ALegalEntityTradePoint_ALegalEntity_LegalEntitiesId",
                table: "ALegalEntityTradePoint",
                column: "LegalEntitiesId",
                principalTable: "ALegalEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ALegalEntityTradePoint_TradePoints_TradePointsId",
                table: "ALegalEntityTradePoint",
                column: "TradePointsId",
                principalTable: "TradePoints",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ALegalEntityTradePoint_ALegalEntity_LegalEntitiesId",
                table: "ALegalEntityTradePoint");

            migrationBuilder.DropForeignKey(
                name: "FK_ALegalEntityTradePoint_TradePoints_TradePointsId",
                table: "ALegalEntityTradePoint");

            migrationBuilder.RenameColumn(
                name: "TradePointsId",
                table: "ALegalEntityTradePoint",
                newName: "LegalId");

            migrationBuilder.RenameColumn(
                name: "LegalEntitiesId",
                table: "ALegalEntityTradePoint",
                newName: "LegalEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_ALegalEntityTradePoint_TradePointsId",
                table: "ALegalEntityTradePoint",
                newName: "IX_ALegalEntityTradePoint_LegalId");

            migrationBuilder.AddColumn<List<Guid>>(
                name: "LegalId",
                table: "TradePoints",
                type: "uuid[]",
                nullable: false);

            migrationBuilder.InsertData(
                table: "ALegalEntityTradePoint",
                columns: new[] { "LegalEntityId", "LegalId" },
                values: new object[] { new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7") });

            migrationBuilder.UpdateData(
                table: "TradePoints",
                keyColumn: "Id",
                keyValue: new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7"),
                column: "LegalId",
                value: new List<Guid> { new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f") });

            migrationBuilder.AddForeignKey(
                name: "FK_ALegalEntityTradePoint_ALegalEntity_LegalEntityId",
                table: "ALegalEntityTradePoint",
                column: "LegalEntityId",
                principalTable: "ALegalEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ALegalEntityTradePoint_TradePoints_LegalId",
                table: "ALegalEntityTradePoint",
                column: "LegalId",
                principalTable: "TradePoints",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
