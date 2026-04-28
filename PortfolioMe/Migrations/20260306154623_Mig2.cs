using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioMe.Migrations
{
    /// <inheritdoc />
    public partial class Mig2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LFacebook",
                table: "Abouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LInstagram",
                table: "Abouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LLinkedIn",
                table: "Abouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LTwitter",
                table: "Abouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LFacebook",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "LInstagram",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "LLinkedIn",
                table: "Abouts");

            migrationBuilder.DropColumn(
                name: "LTwitter",
                table: "Abouts");
        }
    }
}
