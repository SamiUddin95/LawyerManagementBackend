using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lawyer.Repository.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLawyerCategoryAddCaseType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "LawyerInfos");

            migrationBuilder.AddColumn<string>(
                name: "CaseType",
                table: "CaseInfos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaseType",
                table: "CaseInfos");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "LawyerInfos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
