using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreHW.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNames2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CertificateName",
                table: "Certificate",
                newName: "Certificate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Certificate",
                table: "Certificate",
                newName: "CertificateName");
        }
    }
}
