using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioMe.Migrations
{
    /// <inheritdoc />
    public partial class Mig4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CompanyName",
                table: "Experiences",
                newName: "TypeOfExp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TypeOfExp",
                table: "Experiences",
                newName: "CompanyName");
        }
    }
}
