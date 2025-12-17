using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InternailIdIsUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TradePoints_InternalId",
                table: "TradePoints",
                column: "InternalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ALegalEntity_InternalId",
                table: "ALegalEntity",
                column: "InternalId",
                unique: true);
            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TradePoints_InternalId",
                table: "TradePoints");

            migrationBuilder.DropIndex(
                name: "IX_ALegalEntity_InternalId",
                table: "ALegalEntity");
        }
    }
}
