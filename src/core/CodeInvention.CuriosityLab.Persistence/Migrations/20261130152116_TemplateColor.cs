using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeInvention.CuriosityLab.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TemplateColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Templates",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Color",
                table: "Templates");
        }
    }
}
