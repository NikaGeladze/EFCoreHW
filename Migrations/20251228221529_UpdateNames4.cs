using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreHW.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNames4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StudioName",
                table: "Studio",
                newName: "Studio");

            migrationBuilder.RenameColumn(
                name: "RoleName",
                table: "Role",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "LanguageName",
                table: "Language",
                newName: "Language");

            migrationBuilder.RenameColumn(
                name: "GenreName",
                table: "Genre",
                newName: "Genre");

            migrationBuilder.RenameColumn(
                name: "CountryName",
                table: "Country",
                newName: "Country");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Studio",
                table: "Studio",
                newName: "StudioName");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "Role",
                newName: "RoleName");

            migrationBuilder.RenameColumn(
                name: "Language",
                table: "Language",
                newName: "LanguageName");

            migrationBuilder.RenameColumn(
                name: "Genre",
                table: "Genre",
                newName: "GenreName");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "Country",
                newName: "CountryName");
        }
    }
}
