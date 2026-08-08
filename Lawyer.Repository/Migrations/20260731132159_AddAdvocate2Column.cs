using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lawyer.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddAdvocate2Column : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Advocate2",
                table: "CaseInfos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Advocate2",
                table: "CaseInfos");
        }
    }
}
