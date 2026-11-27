using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Internet_Programciligi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeworkFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Homeworks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "Homeworks",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "Homeworks");
        }
    }
}
