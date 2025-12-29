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
                    EditAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    InternalId = table.Column<string>(type: "text", nullable: true)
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
                    Address = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    EditAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    InternalId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradePoints", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ALegalEntityTradePoint",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ALegalId = table.Column<Guid>(type: "uuid", nullable: false),
                    TradePointId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALegalEntityTradePoint", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ALegalEntityTradePoint_ALegalEntity_ALegalId",
                        column: x => x.ALegalId,
                        principalTable: "ALegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ALegalEntityTradePoint_TradePoints_TradePointId",
                        column: x => x.TradePointId,
                        principalTable: "TradePoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ALegalEntity",
                columns: new[] { "Id", "INN", "InternalId", "LegalAddress", "LegalEntityType", "Name" },
                values: new object[] { new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), "333777222111", null, "Улица Пушкина дом Кукушкина", "ИП", "ИП Пупкин" });

            migrationBuilder.InsertData(
                table: "TradePoints",
                columns: new[] { "Id", "Address", "InternalId" },
                values: new object[] { new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7"), "Улица Пушкина дом Кукушкина офис 1", null });

            migrationBuilder.InsertData(
                table: "ALegalEntityTradePoint",
                columns: new[] { "Id", "ALegalId", "TradePointId" },
                values: new object[] { new Guid("75ded6aa-4383-4ca7-b64c-3f9d7dfed597"), new Guid("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"), new Guid("7a7cac43-47bc-4672-8037-6213b8f9fff7") });

            migrationBuilder.CreateIndex(
                name: "IX_ALegalEntity_Id",
                table: "ALegalEntity",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ALegalEntityTradePoint_ALegalId_TradePointId",
                table: "ALegalEntityTradePoint",
                columns: new[] { "ALegalId", "TradePointId" });

            migrationBuilder.CreateIndex(
                name: "IX_ALegalEntityTradePoint_Id",
                table: "ALegalEntityTradePoint",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ALegalEntityTradePoint_TradePointId",
                table: "ALegalEntityTradePoint",
                column: "TradePointId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ALegalEntityTradePoint");

            migrationBuilder.DropTable(
                name: "ALegalEntity");

            migrationBuilder.DropTable(
                name: "TradePoints");
        }
    }
}
