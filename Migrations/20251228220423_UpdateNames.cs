using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreHW.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Films_Certificates_CertificateID",
                table: "Films");

            migrationBuilder.DropForeignKey(
                name: "FK_Films_Countries_CountryID",
                table: "Films");

            migrationBuilder.DropForeignKey(
                name: "FK_Films_Directors_DirectorID",
                table: "Films");

            migrationBuilder.DropForeignKey(
                name: "FK_Films_Genres_GenreID",
                table: "Films");

            migrationBuilder.DropForeignKey(
                name: "FK_Films_Languages_LanguageID",
                table: "Films");

            migrationBuilder.DropForeignKey(
                name: "FK_Films_Studios_StudioID",
                table: "Films");

            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Actors_ActorID",
                table: "Roles");

            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Films_FilmID",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Studios",
                table: "Studios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Languages",
                table: "Languages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genres",
                table: "Genres");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Films",
                table: "Films");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Directors",
                table: "Directors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Countries",
                table: "Countries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Certificates",
                table: "Certificates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Actors",
                table: "Actors");

            migrationBuilder.RenameTable(
                name: "Studios",
                newName: "Studio");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "Role");

            migrationBuilder.RenameTable(
                name: "Languages",
                newName: "Language");

            migrationBuilder.RenameTable(
                name: "Genres",
                newName: "Genre");

            migrationBuilder.RenameTable(
                name: "Films",
                newName: "Film");

            migrationBuilder.RenameTable(
                name: "Directors",
                newName: "Director");

            migrationBuilder.RenameTable(
                name: "Countries",
                newName: "Country");

            migrationBuilder.RenameTable(
                name: "Certificates",
                newName: "Certificate");

            migrationBuilder.RenameTable(
                name: "Actors",
                newName: "Actor");

            migrationBuilder.RenameIndex(
                name: "IX_Roles_FilmID",
                table: "Role",
                newName: "IX_Role_FilmID");

            migrationBuilder.RenameIndex(
                name: "IX_Roles_ActorID",
                table: "Role",
                newName: "IX_Role_ActorID");

            migrationBuilder.RenameIndex(
                name: "IX_Films_StudioID",
                table: "Film",
                newName: "IX_Film_StudioID");

            migrationBuilder.RenameIndex(
                name: "IX_Films_LanguageID",
                table: "Film",
                newName: "IX_Film_LanguageID");

            migrationBuilder.RenameIndex(
                name: "IX_Films_GenreID",
                table: "Film",
                newName: "IX_Film_GenreID");

            migrationBuilder.RenameIndex(
                name: "IX_Films_DirectorID",
                table: "Film",
                newName: "IX_Film_DirectorID");

            migrationBuilder.RenameIndex(
                name: "IX_Films_CountryID",
                table: "Film",
                newName: "IX_Film_CountryID");

            migrationBuilder.RenameIndex(
                name: "IX_Films_CertificateID",
                table: "Film",
                newName: "IX_Film_CertificateID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Studio",
                table: "Studio",
                column: "StudioID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Role",
                table: "Role",
                column: "RoleID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Language",
                table: "Language",
                column: "LanguageID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genre",
                table: "Genre",
                column: "GenreID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Film",
                table: "Film",
                column: "FilmID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Director",
                table: "Director",
                column: "DirectorID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Country",
                table: "Country",
                column: "CountryID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Certificate",
                table: "Certificate",
                column: "CertificateID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Actor",
                table: "Actor",
                column: "ActorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Film_Certificate_CertificateID",
                table: "Film",
                column: "CertificateID",
                principalTable: "Certificate",
                principalColumn: "CertificateID");

            migrationBuilder.AddForeignKey(
                name: "FK_Film_Country_CountryID",
                table: "Film",
                column: "CountryID",
                principalTable: "Country",
                principalColumn: "CountryID");

            migrationBuilder.AddForeignKey(
                name: "FK_Film_Director_DirectorID",
                table: "Film",
                column: "DirectorID",
                principalTable: "Director",
                principalColumn: "DirectorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Film_Genre_GenreID",
                table: "Film",
                column: "GenreID",
                principalTable: "Genre",
                principalColumn: "GenreID");

            migrationBuilder.AddForeignKey(
                name: "FK_Film_Language_LanguageID",
                table: "Film",
                column: "LanguageID",
                principalTable: "Language",
                principalColumn: "LanguageID");

            migrationBuilder.AddForeignKey(
                name: "FK_Film_Studio_StudioID",
                table: "Film",
                column: "StudioID",
                principalTable: "Studio",
                principalColumn: "StudioID");

            migrationBuilder.AddForeignKey(
                name: "FK_Role_Actor_ActorID",
                table: "Role",
                column: "ActorID",
                principalTable: "Actor",
                principalColumn: "ActorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Role_Film_FilmID",
                table: "Role",
                column: "FilmID",
                principalTable: "Film",
                principalColumn: "FilmID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Film_Certificate_CertificateID",
                table: "Film");

            migrationBuilder.DropForeignKey(
                name: "FK_Film_Country_CountryID",
                table: "Film");

            migrationBuilder.DropForeignKey(
                name: "FK_Film_Director_DirectorID",
                table: "Film");

            migrationBuilder.DropForeignKey(
                name: "FK_Film_Genre_GenreID",
                table: "Film");

            migrationBuilder.DropForeignKey(
                name: "FK_Film_Language_LanguageID",
                table: "Film");

            migrationBuilder.DropForeignKey(
                name: "FK_Film_Studio_StudioID",
                table: "Film");

            migrationBuilder.DropForeignKey(
                name: "FK_Role_Actor_ActorID",
                table: "Role");

            migrationBuilder.DropForeignKey(
                name: "FK_Role_Film_FilmID",
                table: "Role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Studio",
                table: "Studio");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Role",
                table: "Role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Language",
                table: "Language");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genre",
                table: "Genre");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Film",
                table: "Film");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Director",
                table: "Director");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Country",
                table: "Country");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Certificate",
                table: "Certificate");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Actor",
                table: "Actor");

            migrationBuilder.RenameTable(
                name: "Studio",
                newName: "Studios");

            migrationBuilder.RenameTable(
                name: "Role",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "Language",
                newName: "Languages");

            migrationBuilder.RenameTable(
                name: "Genre",
                newName: "Genres");

            migrationBuilder.RenameTable(
                name: "Film",
                newName: "Films");

            migrationBuilder.RenameTable(
                name: "Director",
                newName: "Directors");

            migrationBuilder.RenameTable(
                name: "Country",
                newName: "Countries");

            migrationBuilder.RenameTable(
                name: "Certificate",
                newName: "Certificates");

            migrationBuilder.RenameTable(
                name: "Actor",
                newName: "Actors");

            migrationBuilder.RenameIndex(
                name: "IX_Role_FilmID",
                table: "Roles",
                newName: "IX_Roles_FilmID");

            migrationBuilder.RenameIndex(
                name: "IX_Role_ActorID",
                table: "Roles",
                newName: "IX_Roles_ActorID");

            migrationBuilder.RenameIndex(
                name: "IX_Film_StudioID",
                table: "Films",
                newName: "IX_Films_StudioID");

            migrationBuilder.RenameIndex(
                name: "IX_Film_LanguageID",
                table: "Films",
                newName: "IX_Films_LanguageID");

            migrationBuilder.RenameIndex(
                name: "IX_Film_GenreID",
                table: "Films",
                newName: "IX_Films_GenreID");

            migrationBuilder.RenameIndex(
                name: "IX_Film_DirectorID",
                table: "Films",
                newName: "IX_Films_DirectorID");

            migrationBuilder.RenameIndex(
                name: "IX_Film_CountryID",
                table: "Films",
                newName: "IX_Films_CountryID");

            migrationBuilder.RenameIndex(
                name: "IX_Film_CertificateID",
                table: "Films",
                newName: "IX_Films_CertificateID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Studios",
                table: "Studios",
                column: "StudioID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "RoleID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Languages",
                table: "Languages",
                column: "LanguageID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genres",
                table: "Genres",
                column: "GenreID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Films",
                table: "Films",
                column: "FilmID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Directors",
                table: "Directors",
                column: "DirectorID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Countries",
                table: "Countries",
                column: "CountryID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Certificates",
                table: "Certificates",
                column: "CertificateID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Actors",
                table: "Actors",
                column: "ActorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Films_Certificates_CertificateID",
                table: "Films",
                column: "CertificateID",
                principalTable: "Certificates",
                principalColumn: "CertificateID");

            migrationBuilder.AddForeignKey(
                name: "FK_Films_Countries_CountryID",
                table: "Films",
                column: "CountryID",
                principalTable: "Countries",
                principalColumn: "CountryID");

            migrationBuilder.AddForeignKey(
                name: "FK_Films_Directors_DirectorID",
                table: "Films",
                column: "DirectorID",
                principalTable: "Directors",
                principalColumn: "DirectorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Films_Genres_GenreID",
                table: "Films",
                column: "GenreID",
                principalTable: "Genres",
                principalColumn: "GenreID");

            migrationBuilder.AddForeignKey(
                name: "FK_Films_Languages_LanguageID",
                table: "Films",
                column: "LanguageID",
                principalTable: "Languages",
                principalColumn: "LanguageID");

            migrationBuilder.AddForeignKey(
                name: "FK_Films_Studios_StudioID",
                table: "Films",
                column: "StudioID",
                principalTable: "Studios",
                principalColumn: "StudioID");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Actors_ActorID",
                table: "Roles",
                column: "ActorID",
                principalTable: "Actors",
                principalColumn: "ActorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Films_FilmID",
                table: "Roles",
                column: "FilmID",
                principalTable: "Films",
                principalColumn: "FilmID");
        }
    }
}
