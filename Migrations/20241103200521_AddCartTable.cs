using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _8bits.Migrations
{
    /// <inheritdoc />
    public partial class AddCartTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(       //table to make the cart.
                name: "Cart",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProductId = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: false)
                },
                constraints: table =>           //primary and foriegn key.
                {
                    table.PrimaryKey("PK_Cart", x => x.Id);
                    table.ForeignKey(name: "FK_Cart_AspNetUsers_UserId",column: x => x.UserId,principalTable: "AspNetUsers",principalColumn: "Id",onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(name: "FK_Cart_Products_ProductId",column: x => x.ProductId,principalTable: "Products",principalColumn: "Id",onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Cart");
        }
    }
}
