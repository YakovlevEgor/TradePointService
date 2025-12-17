using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ALegalEntityTPTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ALegalEntityTradePoint",
                keyColumns: new[] { "LegalEntitiesId", "TradePointsId" },
                keyValues: new object[] { new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ALegalEntityTradePoint",
                columns: new[] { "LegalEntitiesId", "TradePointsId" },
                values: new object[] { new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7") });
        }
    }
}
