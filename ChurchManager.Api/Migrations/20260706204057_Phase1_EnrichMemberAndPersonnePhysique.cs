using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChurchManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class Phase1_EnrichMemberAndPersonnePhysique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Prenom",
                table: "PersonnesPhysiques",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NomJeuneFille",
                table: "PersonnesPhysiques",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "PersonnesPhysiques",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LieuNaissance",
                table: "PersonnesPhysiques",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Civilite",
                table: "PersonnesPhysiques",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "PersonnesPhysiques",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NomCourant",
                table: "PersonnesPhysiques",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Photo",
                table: "PersonnesPhysiques",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Matricule",
                table: "Membres",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateBaptemeEau",
                table: "Membres",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateBaptemeFeu",
                table: "Membres",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstUnEnfant",
                table: "Membres",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Fonction",
                table: "Membres",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProfessionId",
                table: "Membres",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ModeContacts",
                columns: table => new
                {
                    ModeContactId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonneId = table.Column<int>(type: "int", nullable: false),
                    TelephonePrincipal = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TelephoneSecondaire = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EmailProfessionnel = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    EmailPersonnel = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    FaxBureau = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FaxDomicile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SiteWeb = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    AdressePostale = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Quartier = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    AutreAdresse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LocalisationMap = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Facebook = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    LinkedIn = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    WhatsApp = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Instagram = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    Twitter = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    TikTok = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserIdModified = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeContacts", x => x.ModeContactId);
                    table.ForeignKey(
                        name: "FK_ModeContacts_Personnes_PersonneId",
                        column: x => x.PersonneId,
                        principalTable: "Personnes",
                        principalColumn: "PersonneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sexes",
                columns: table => new
                {
                    SexeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserIdModified = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sexes", x => x.SexeId);
                });

            migrationBuilder.CreateTable(
                name: "SituationsMatrimoniales",
                columns: table => new
                {
                    SituationMatrimonialeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserIdModified = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SituationsMatrimoniales", x => x.SituationMatrimonialeId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModeContacts_PersonneId",
                table: "ModeContacts",
                column: "PersonneId");

            migrationBuilder.CreateIndex(
                name: "IX_Sexes_Code",
                table: "Sexes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SituationsMatrimoniales_Code",
                table: "SituationsMatrimoniales",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModeContacts");

            migrationBuilder.DropTable(
                name: "Sexes");

            migrationBuilder.DropTable(
                name: "SituationsMatrimoniales");

            migrationBuilder.DropColumn(
                name: "Civilite",
                table: "PersonnesPhysiques");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "PersonnesPhysiques");

            migrationBuilder.DropColumn(
                name: "NomCourant",
                table: "PersonnesPhysiques");

            migrationBuilder.DropColumn(
                name: "Photo",
                table: "PersonnesPhysiques");

            migrationBuilder.DropColumn(
                name: "DateBaptemeEau",
                table: "Membres");

            migrationBuilder.DropColumn(
                name: "DateBaptemeFeu",
                table: "Membres");

            migrationBuilder.DropColumn(
                name: "EstUnEnfant",
                table: "Membres");

            migrationBuilder.DropColumn(
                name: "Fonction",
                table: "Membres");

            migrationBuilder.DropColumn(
                name: "ProfessionId",
                table: "Membres");

            migrationBuilder.AlterColumn<string>(
                name: "Prenom",
                table: "PersonnesPhysiques",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(254)",
                oldMaxLength: 254,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NomJeuneFille",
                table: "PersonnesPhysiques",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(254)",
                oldMaxLength: 254,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "PersonnesPhysiques",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(254)",
                oldMaxLength: 254,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LieuNaissance",
                table: "PersonnesPhysiques",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(254)",
                oldMaxLength: 254,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Matricule",
                table: "Membres",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
