using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class change : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hero",
                table: "MainPage");

            migrationBuilder.DropColumn(
                name: "ImgOne",
                table: "MainPage");

            migrationBuilder.DropColumn(
                name: "ImgTwo",
                table: "MainPage");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Hero",
                table: "MainPage",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImgOne",
                table: "MainPage",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImgTwo",
                table: "MainPage",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
