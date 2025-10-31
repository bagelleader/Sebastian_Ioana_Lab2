using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sebastian_Ioana_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailToAuthor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Author",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Author");
        }
    }
}
