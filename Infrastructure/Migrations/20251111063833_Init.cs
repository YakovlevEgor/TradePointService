using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ALegalEntity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    INN = table.Column<string>(type: "text", nullable: false),
                    LegalAddress = table.Column<string>(type: "text", nullable: false),
                    LegalEntityType = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    KPP = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    EditAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALegalEntity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TradePoints",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalId = table.Column<Guid>(type: "uuid", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    EditAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradePoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradePoints_ALegalEntity_LegalId",
                        column: x => x.LegalId,
                        principalTable: "ALegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ALegalEntity",
                columns: new[] { "Id", "INN", "LegalAddress", "LegalEntityType", "Name" },
                values: new object[] { new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), "333777222111", "Улица Пушкина дом Кукушкина", "ИП", "ИП Пупкин" });

            migrationBuilder.InsertData(
                table: "TradePoints",
                columns: new[] { "Id", "Address", "LegalId" },
                values: new object[] { new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7"), "Улица Пушкина дом Кукушкина офис 1", new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f") });

            migrationBuilder.CreateIndex(
                name: "IX_ALegalEntity_Id",
                table: "ALegalEntity",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TradePoints_LegalId",
                table: "TradePoints",
                column: "LegalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TradePoints");

            migrationBuilder.DropTable(
                name: "ALegalEntity");
        }
    }
}
