using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lawyer.Repository.Migrations
{
    /// <inheritdoc />
    public partial class PendingLawyers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "LawyerInfos",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "LawyerInfos");
        }
    }
}
