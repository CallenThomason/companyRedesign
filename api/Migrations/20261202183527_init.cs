using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MainPage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Header = table.Column<string>(type: "TEXT", nullable: false),
                    Hero = table.Column<string>(type: "TEXT", nullable: false),
                    ImgOne = table.Column<string>(type: "TEXT", nullable: false),
                    ImgTwo = table.Column<string>(type: "TEXT", nullable: false),
                    SupportTitleOne = table.Column<string>(type: "TEXT", nullable: false),
                    SupportTitleTwo = table.Column<string>(type: "TEXT", nullable: false),
                    SupportTextOne = table.Column<string>(type: "TEXT", nullable: false),
                    SupportTextTwo = table.Column<string>(type: "TEXT", nullable: false),
                    CallHeader = table.Column<string>(type: "TEXT", nullable: false),
                    CallText = table.Column<string>(type: "TEXT", nullable: false),
                    ButtonText = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainPage", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MainPage");
        }
    }
}
