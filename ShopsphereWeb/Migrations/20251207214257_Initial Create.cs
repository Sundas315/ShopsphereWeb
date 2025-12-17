using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopsphereWeb.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    CustId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FName = table.Column<string>(type: "Varchar(25)", maxLength: 25, nullable: false),
                    LName = table.Column<string>(type: "Varchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "Varchar(50)", nullable: false),
                    Phone = table.Column<string>(type: "Varchar(255)", maxLength: 11, nullable: false),
                    password = table.Column<string>(type: "Varchar(40)", maxLength: 50, nullable: false),
                    CNPass = table.Column<string>(type: "Varchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "Varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.CustId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customer");
        }
    }
}
