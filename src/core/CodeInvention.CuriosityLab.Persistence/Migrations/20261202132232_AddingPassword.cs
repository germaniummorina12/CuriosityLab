using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeInvention.CuriosityLab.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddingPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_Value",
                table: "Contacts",
                column: "Value",
                unique: true,
                filter: "\"Contact_Type_Id\" = 1 AND \"IsDeleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Contacts_Value",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Users");
        }
    }
}
