using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _8bits.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(           //creates table for payment information.
                name: "Payment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Cvc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PaymentAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExpirationMonth = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    ExpirationYear = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false)
                },
                constraints: table =>           //primary and foriegn keys.
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                    table.ForeignKey(name: "FK_Payment_AspNetUsers_UserId", column: x => x.UserId, principalTable: "AspNetUsers", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
                });
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Payment");
        }
    }
}
