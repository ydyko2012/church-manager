using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChurchManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class Phase3_EventsModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EvenementParticipants_EvenementId",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "DateInscription",
                table: "EvenementParticipants");

            migrationBuilder.RenameColumn(
                name: "DateFin",
                table: "Evenements",
                newName: "DateModification");

            migrationBuilder.RenameColumn(
                name: "DateDebut",
                table: "Evenements",
                newName: "DateEvenement");

            migrationBuilder.RenameColumn(
                name: "Presence",
                table: "EvenementParticipants",
                newName: "EstPresent");

            migrationBuilder.AlterColumn<string>(
                name: "Lieu",
                table: "Evenements",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Evenements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresseComplete",
                table: "Evenements",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CapaciteMaximum",
                table: "Evenements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Evenements",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CodePostal",
                table: "Evenements",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUtilisateurId",
                table: "Evenements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreation",
                table: "Evenements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstPublic",
                table: "Evenements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstVirtuel",
                table: "Evenements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "HeureDebut",
                table: "Evenements",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "HeureFin",
                table: "Evenements",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LienVirtuel",
                table: "Evenements",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalisationMap",
                table: "Evenements",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModifiedByUtilisateurId",
                table: "Evenements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrganisationId",
                table: "Evenements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatutEvenement",
                table: "Evenements",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Ville",
                table: "Evenements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUtilisateurId",
                table: "EvenementParticipants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateArrivee",
                table: "EvenementParticipants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreation",
                table: "EvenementParticipants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDepart",
                table: "EvenementParticipants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateModification",
                table: "EvenementParticipants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModifiedByUtilisateurId",
                table: "EvenementParticipants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NombreAccompagnants",
                table: "EvenementParticipants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Remarques",
                table: "EvenementParticipants",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatutParticipation",
                table: "EvenementParticipants",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "TypeEvenements",
                columns: table => new
                {
                    TypeEvenementId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Libelle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserIdModified = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeEvenements", x => x.TypeEvenementId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Evenements_Code",
                table: "Evenements",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Evenements_DateEvenement",
                table: "Evenements",
                column: "DateEvenement");

            migrationBuilder.CreateIndex(
                name: "IX_Evenements_OrganisationId",
                table: "Evenements",
                column: "OrganisationId");

            migrationBuilder.CreateIndex(
                name: "IX_Evenements_TypeEvenementId",
                table: "Evenements",
                column: "TypeEvenementId");

            migrationBuilder.CreateIndex(
                name: "IX_EvenementParticipants_EvenementId_MembreId",
                table: "EvenementParticipants",
                columns: new[] { "EvenementId", "MembreId" },
                unique: true,
                filter: "[MembreId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TypeEvenements_Code",
                table: "TypeEvenements",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Evenements_Organisations_OrganisationId",
                table: "Evenements",
                column: "OrganisationId",
                principalTable: "Organisations",
                principalColumn: "OrganisationId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Evenements_TypeEvenements_TypeEvenementId",
                table: "Evenements",
                column: "TypeEvenementId",
                principalTable: "TypeEvenements",
                principalColumn: "TypeEvenementId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Evenements_Organisations_OrganisationId",
                table: "Evenements");

            migrationBuilder.DropForeignKey(
                name: "FK_Evenements_TypeEvenements_TypeEvenementId",
                table: "Evenements");

            migrationBuilder.DropTable(
                name: "TypeEvenements");

            migrationBuilder.DropIndex(
                name: "IX_Evenements_Code",
                table: "Evenements");

            migrationBuilder.DropIndex(
                name: "IX_Evenements_DateEvenement",
                table: "Evenements");

            migrationBuilder.DropIndex(
                name: "IX_Evenements_OrganisationId",
                table: "Evenements");

            migrationBuilder.DropIndex(
                name: "IX_Evenements_TypeEvenementId",
                table: "Evenements");

            migrationBuilder.DropIndex(
                name: "IX_EvenementParticipants_EvenementId_MembreId",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "AdresseComplete",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "CapaciteMaximum",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "CodePostal",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "CreatedByUtilisateurId",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "DateCreation",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "EstPublic",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "EstVirtuel",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "HeureDebut",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "HeureFin",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "LienVirtuel",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "LocalisationMap",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "ModifiedByUtilisateurId",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "OrganisationId",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "StatutEvenement",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "Ville",
                table: "Evenements");

            migrationBuilder.DropColumn(
                name: "CreatedByUtilisateurId",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "DateArrivee",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "DateCreation",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "DateDepart",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "DateModification",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "ModifiedByUtilisateurId",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "NombreAccompagnants",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "Remarques",
                table: "EvenementParticipants");

            migrationBuilder.DropColumn(
                name: "StatutParticipation",
                table: "EvenementParticipants");

            migrationBuilder.RenameColumn(
                name: "DateModification",
                table: "Evenements",
                newName: "DateFin");

            migrationBuilder.RenameColumn(
                name: "DateEvenement",
                table: "Evenements",
                newName: "DateDebut");

            migrationBuilder.RenameColumn(
                name: "EstPresent",
                table: "EvenementParticipants",
                newName: "Presence");

            migrationBuilder.AlterColumn<string>(
                name: "Lieu",
                table: "Evenements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(254)",
                oldMaxLength: 254,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Evenements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateInscription",
                table: "EvenementParticipants",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_EvenementParticipants_EvenementId",
                table: "EvenementParticipants",
                column: "EvenementId");
        }
    }
}
