using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations;

/// <inheritdoc />
public partial class _20261216025216_AddStockIdToComments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "StockId",
            table: "Comments",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_Comments_StockId",
            table: "Comments",
            column: "StockId");

        migrationBuilder.AddForeignKey(
            name: "FK_Comments_Stocks_StockId",
            table: "Comments",
            column: "StockId",
            principalTable: "Stocks",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Comments_Stocks_StockId",
            table: "Comments");

        migrationBuilder.DropIndex(
            name: "IX_Comments_StockId",
            table: "Comments");

        migrationBuilder.DropColumn(
            name: "StockId",
            table: "Comments");
    }
}
