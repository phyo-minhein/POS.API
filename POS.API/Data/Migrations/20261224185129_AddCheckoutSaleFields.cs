using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.API.Data.Migrations;

/// <inheritdoc />
public partial class _20261224185129_AddCheckoutSaleFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Users_BusinessId",
            table: "Users");

        migrationBuilder.AlterColumn<string>(
            name: "InvoiceNo",
            table: "Sale",
            type: "varchar(14)",
            unicode: false,
            maxLength: 14,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(10)",
            oldUnicode: false,
            oldMaxLength: 10);

        migrationBuilder.AlterColumn<decimal>(
            name: "Amount",
            table: "Sale",
            type: "decimal(11,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(10,2)");

        migrationBuilder.AddColumn<int>(
            name: "CashierId",
            table: "Sale",
            type: "int",
            nullable: true);

        migrationBuilder.AddUniqueConstraint(
            name: "AK_Users_BusinessId_Id",
            table: "Users",
            columns: new[] { "BusinessId", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_Sale_BusinessId_CashierId",
            table: "Sale",
            columns: new[] { "BusinessId", "CashierId" });

        migrationBuilder.AddForeignKey(
            name: "FK_Sale_Users_BusinessId_CashierId",
            table: "Sale",
            columns: new[] { "BusinessId", "CashierId" },
            principalTable: "Users",
            principalColumns: new[] { "BusinessId", "Id" },
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Sale_Users_BusinessId_CashierId",
            table: "Sale");

        migrationBuilder.DropUniqueConstraint(
            name: "AK_Users_BusinessId_Id",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Sale_BusinessId_CashierId",
            table: "Sale");

        migrationBuilder.DropColumn(
            name: "CashierId",
            table: "Sale");

        migrationBuilder.AlterColumn<string>(
            name: "InvoiceNo",
            table: "Sale",
            type: "varchar(10)",
            unicode: false,
            maxLength: 10,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "varchar(14)",
            oldUnicode: false,
            oldMaxLength: 14);

        migrationBuilder.AlterColumn<decimal>(
            name: "Amount",
            table: "Sale",
            type: "decimal(10,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(11,2)");

        migrationBuilder.CreateIndex(
            name: "IX_Users_BusinessId",
            table: "Users",
            column: "BusinessId");
    }
}
