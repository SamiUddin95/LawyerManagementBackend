using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lawyer.Repository.Migrations
{
    /// <inheritdoc />
    public partial class addColumnsInLawyerInfos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Active_Cases",
                table: "LawyerInfos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Experience",
                table: "LawyerInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Expertise",
                table: "LawyerInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Office_hours",
                table: "LawyerInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "LawyerInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Total_Cases",
                table: "LawyerInfos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Win_Rate",
                table: "LawyerInfos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Active_Cases",
                table: "LawyerInfos");

            migrationBuilder.DropColumn(
                name: "Experience",
                table: "LawyerInfos");

            migrationBuilder.DropColumn(
                name: "Expertise",
                table: "LawyerInfos");

            migrationBuilder.DropColumn(
                name: "Office_hours",
                table: "LawyerInfos");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "LawyerInfos");

            migrationBuilder.DropColumn(
                name: "Total_Cases",
                table: "LawyerInfos");

            migrationBuilder.DropColumn(
                name: "Win_Rate",
                table: "LawyerInfos");
        }
    }
}
