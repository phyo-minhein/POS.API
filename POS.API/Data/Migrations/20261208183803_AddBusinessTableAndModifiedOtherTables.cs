using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.API.Data.Migrations;

/// <inheritdoc />
public partial class _20261208183803_AddBusinessTableAndModifiedOtherTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Product_Category",
            table: "Product");

        migrationBuilder.DropForeignKey(
            name: "FK_SaleDetail_Product",
            table: "SaleDetail");

        migrationBuilder.DropForeignKey(
            name: "FK_SaleDetail_Sale",
            table: "SaleDetail");

        migrationBuilder.DropIndex(
            name: "IX_Users_NormalizedUserName",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_SaleDetail_ProductId",
            table: "SaleDetail");

        migrationBuilder.DropUniqueConstraint(
            name: "UQ_Product_ProductCode",
            table: "Product");

        migrationBuilder.DropIndex(
            name: "IX_Product_CatId",
            table: "Product");

        migrationBuilder.DropColumn(
            name: "NormalizedUserName",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "UserName",
            table: "Users");

        migrationBuilder.AddColumn<int>(
            name: "BusinessId",
            table: "Users",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "Email",
            table: "Users",
            type: "nvarchar(254)",
            maxLength: 254,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "NormalizedEmail",
            table: "Users",
            type: "nvarchar(254)",
            maxLength: 254,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "BusinessId",
            table: "SaleDetail",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "BusinessId",
            table: "Sale",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "BusinessId",
            table: "Product",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "BusinessId",
            table: "Category",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddUniqueConstraint(
            name: "AK_Sale_BusinessId_SaleId",
            table: "Sale",
            columns: new[] { "BusinessId", "SaleId" });

        migrationBuilder.AddUniqueConstraint(
            name: "AK_Product_BusinessId_ProductId",
            table: "Product",
            columns: new[] { "BusinessId", "ProductId" });

        migrationBuilder.AddUniqueConstraint(
            name: "AK_Category_BusinessId_CatId",
            table: "Category",
            columns: new[] { "BusinessId", "CatId" });

        migrationBuilder.CreateTable(
            name: "Business",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Business", x => x.Id);
            });

        migrationBuilder.Sql("""
        INSERT INTO [Business] ([Name], [Address], [PhoneNumber])
        VALUES (N'Mandalay Mini Mart', N'110st, Mandalay', N'+959789791515');

        DECLARE @BusinessId int = CONVERT(int, SCOPE_IDENTITY());

        IF (SELECT COUNT_BIG(*) FROM [Users]) <> 1
            THROW 50001, 'Expected exactly one existing user.', 1;

        UPDATE [Users]
        SET [BusinessId] = @BusinessId,
            [Email] = N'pmh@gmail.com',
            [NormalizedEmail] = N'PMH@GMAIL.COM'
        WHERE [BusinessId] = 0;
        UPDATE [Category] SET [BusinessId] = @BusinessId WHERE [BusinessId] = 0;
        UPDATE [Product]  SET [BusinessId] = @BusinessId WHERE [BusinessId] = 0;
        UPDATE [Sale]     SET [BusinessId] = @BusinessId WHERE [BusinessId] = 0;

        UPDATE detail
        SET detail.[BusinessId] = sale.[BusinessId]
        FROM [SaleDetail] AS detail
        JOIN [Sale] AS sale ON sale.[SaleId] = detail.[SaleId]
        WHERE detail.[BusinessId] = 0;
        """);

        migrationBuilder.CreateIndex(
            name: "IX_Users_BusinessId",
            table: "Users",
            column: "BusinessId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_NormalizedEmail",
            table: "Users",
            column: "NormalizedEmail",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SaleDetail_BusinessId_ProductId",
            table: "SaleDetail",
            columns: new[] { "BusinessId", "ProductId" });

        migrationBuilder.CreateIndex(
            name: "IX_SaleDetail_BusinessId_SaleId",
            table: "SaleDetail",
            columns: new[] { "BusinessId", "SaleId" });

        migrationBuilder.CreateIndex(
            name: "IX_Product_BusinessId_CatId",
            table: "Product",
            columns: new[] { "BusinessId", "CatId" });

        migrationBuilder.CreateIndex(
            name: "IX_Product_BusinessId_ProductCode",
            table: "Product",
            columns: new[] { "BusinessId", "ProductCode" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Category_Business_BusinessId",
            table: "Category",
            column: "BusinessId",
            principalTable: "Business",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Product_Business_BusinessId",
            table: "Product",
            column: "BusinessId",
            principalTable: "Business",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Product_Category",
            table: "Product",
            columns: new[] { "BusinessId", "CatId" },
            principalTable: "Category",
            principalColumns: new[] { "BusinessId", "CatId" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Sale_Business_BusinessId",
            table: "Sale",
            column: "BusinessId",
            principalTable: "Business",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SaleDetail_Product",
            table: "SaleDetail",
            columns: new[] { "BusinessId", "ProductId" },
            principalTable: "Product",
            principalColumns: new[] { "BusinessId", "ProductId" });

        migrationBuilder.AddForeignKey(
            name: "FK_SaleDetail_Sale",
            table: "SaleDetail",
            columns: new[] { "BusinessId", "SaleId" },
            principalTable: "Sale",
            principalColumns: new[] { "BusinessId", "SaleId" });

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Business_BusinessId",
            table: "Users",
            column: "BusinessId",
            principalTable: "Business",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Category_Business_BusinessId",
            table: "Category");

        migrationBuilder.DropForeignKey(
            name: "FK_Product_Business_BusinessId",
            table: "Product");

        migrationBuilder.DropForeignKey(
            name: "FK_Product_Category",
            table: "Product");

        migrationBuilder.DropForeignKey(
            name: "FK_Sale_Business_BusinessId",
            table: "Sale");

        migrationBuilder.DropForeignKey(
            name: "FK_SaleDetail_Product",
            table: "SaleDetail");

        migrationBuilder.DropForeignKey(
            name: "FK_SaleDetail_Sale",
            table: "SaleDetail");

        migrationBuilder.DropForeignKey(
            name: "FK_Users_Business_BusinessId",
            table: "Users");

        migrationBuilder.DropTable(
            name: "Business");

        migrationBuilder.DropIndex(
            name: "IX_Users_BusinessId",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Users_NormalizedEmail",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_SaleDetail_BusinessId_ProductId",
            table: "SaleDetail");

        migrationBuilder.DropIndex(
            name: "IX_SaleDetail_BusinessId_SaleId",
            table: "SaleDetail");

        migrationBuilder.DropUniqueConstraint(
            name: "AK_Sale_BusinessId_SaleId",
            table: "Sale");

        migrationBuilder.DropUniqueConstraint(
            name: "AK_Product_BusinessId_ProductId",
            table: "Product");

        migrationBuilder.DropIndex(
            name: "IX_Product_BusinessId_CatId",
            table: "Product");

        migrationBuilder.DropIndex(
            name: "IX_Product_BusinessId_ProductCode",
            table: "Product");

        migrationBuilder.DropUniqueConstraint(
            name: "AK_Category_BusinessId_CatId",
            table: "Category");

        migrationBuilder.DropColumn(
            name: "BusinessId",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "Email",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "NormalizedEmail",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "BusinessId",
            table: "SaleDetail");

        migrationBuilder.DropColumn(
            name: "BusinessId",
            table: "Sale");

        migrationBuilder.DropColumn(
            name: "BusinessId",
            table: "Product");

        migrationBuilder.DropColumn(
            name: "BusinessId",
            table: "Category");

        migrationBuilder.AddColumn<string>(
            name: "NormalizedUserName",
            table: "Users",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "UserName",
            table: "Users",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddUniqueConstraint(
            name: "UQ_Product_ProductCode",
            table: "Product",
            column: "ProductCode");

        migrationBuilder.CreateIndex(
            name: "IX_Users_NormalizedUserName",
            table: "Users",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SaleDetail_ProductId",
            table: "SaleDetail",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Product_CatId",
            table: "Product",
            column: "CatId");

        migrationBuilder.AddForeignKey(
            name: "FK_Product_Category",
            table: "Product",
            column: "CatId",
            principalTable: "Category",
            principalColumn: "CatId");

        migrationBuilder.AddForeignKey(
            name: "FK_SaleDetail_Product",
            table: "SaleDetail",
            column: "ProductId",
            principalTable: "Product",
            principalColumn: "ProductId");

        migrationBuilder.AddForeignKey(
            name: "FK_SaleDetail_Sale",
            table: "SaleDetail",
            column: "SaleId",
            principalTable: "Sale",
            principalColumn: "SaleId");
    }
}
