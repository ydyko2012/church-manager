using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChurchManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class Phase2_EnrichOrganisations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TypeOrganisation",
                table: "Organisations");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Organisations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdressePostale",
                table: "Organisations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AutreAdresse",
                table: "Organisations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "Organisations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateEtablissement",
                table: "Organisations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateModified",
                table: "Organisations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailPrincipal",
                table: "Organisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailSecondaire",
                table: "Organisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Identifiant",
                table: "Organisations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IdentifiantEglise",
                table: "Organisations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalisationMap",
                table: "Organisations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NomCourant",
                table: "Organisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroRegistre",
                table: "Organisations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrganisationSourceId",
                table: "Organisations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Quartier",
                table: "Organisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RaisonSociale",
                table: "Organisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sigle",
                table: "Organisations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteWeb",
                table: "Organisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelephonePrincipal",
                table: "Organisations",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelephoneSecondaire",
                table: "Organisations",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TypeOrganisationId",
                table: "Organisations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Organisations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserIdModified",
                table: "Organisations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "MembreOrganisations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDebut",
                table: "MembreOrganisations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateFin",
                table: "MembreOrganisations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateModified",
                table: "MembreOrganisations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstActif",
                table: "MembreOrganisations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstResponsable",
                table: "MembreOrganisations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Fonction",
                table: "MembreOrganisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsDeleted",
                table: "MembreOrganisations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Titre",
                table: "MembreOrganisations",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "MembreOrganisations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserIdModified",
                table: "MembreOrganisations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TypeOrganisations",
                columns: table => new
                {
                    TypeOrganisationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_TypeOrganisations", x => x.TypeOrganisationId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_Code",
                table: "Organisations",
                column: "Code",
                unique: true);

            // Évite l'échec de création d'index unique sur les données historiques
            // où Identifiant a été initialisé à la valeur par défaut vide.
            migrationBuilder.Sql(@"
                ;WITH Identifiants AS (
                    SELECT OrganisationId, Identifiant,
                           ROW_NUMBER() OVER (PARTITION BY Identifiant ORDER BY OrganisationId) AS Rn
                    FROM Organisations
                )
                UPDATE o
                SET Identifiant = CONCAT('ORG-', o.OrganisationId)
                FROM Organisations o
                INNER JOIN Identifiants i ON i.OrganisationId = o.OrganisationId
                WHERE o.Identifiant IS NULL
                   OR LTRIM(RTRIM(o.Identifiant)) = ''
                   OR i.Rn > 1;
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_Identifiant",
                table: "Organisations",
                column: "Identifiant",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_OrganisationSourceId",
                table: "Organisations",
                column: "OrganisationSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_TypeOrganisationId",
                table: "Organisations",
                column: "TypeOrganisationId");

            migrationBuilder.CreateIndex(
                name: "IX_TypeOrganisations_Code",
                table: "TypeOrganisations",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Organisations_Organisations_OrganisationSourceId",
                table: "Organisations",
                column: "OrganisationSourceId",
                principalTable: "Organisations",
                principalColumn: "OrganisationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Organisations_TypeOrganisations_TypeOrganisationId",
                table: "Organisations",
                column: "TypeOrganisationId",
                principalTable: "TypeOrganisations",
                principalColumn: "TypeOrganisationId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organisations_Organisations_OrganisationSourceId",
                table: "Organisations");

            migrationBuilder.DropForeignKey(
                name: "FK_Organisations_TypeOrganisations_TypeOrganisationId",
                table: "Organisations");

            migrationBuilder.DropTable(
                name: "TypeOrganisations");

            migrationBuilder.DropIndex(
                name: "IX_Organisations_Code",
                table: "Organisations");

            migrationBuilder.DropIndex(
                name: "IX_Organisations_Identifiant",
                table: "Organisations");

            migrationBuilder.DropIndex(
                name: "IX_Organisations_OrganisationSourceId",
                table: "Organisations");

            migrationBuilder.DropIndex(
                name: "IX_Organisations_TypeOrganisationId",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "AdressePostale",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "AutreAdresse",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "DateEtablissement",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "DateModified",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "EmailPrincipal",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "EmailSecondaire",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "Identifiant",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "IdentifiantEglise",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "LocalisationMap",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "NomCourant",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "NumeroRegistre",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "OrganisationSourceId",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "Quartier",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "RaisonSociale",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "Sigle",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "SiteWeb",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "TelephonePrincipal",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "TelephoneSecondaire",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "TypeOrganisationId",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "UserIdModified",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "DateDebut",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "DateFin",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "DateModified",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "EstActif",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "EstResponsable",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "Fonction",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "Titre",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MembreOrganisations");

            migrationBuilder.DropColumn(
                name: "UserIdModified",
                table: "MembreOrganisations");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Organisations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "TypeOrganisation",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
