using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChurchManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class Phase4_GeneralSettingsEnrichment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Valeur",
                table: "ParametresGeneraux",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ParametresGeneraux",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Categorie",
                table: "ParametresGeneraux",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "ParametresGeneraux",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ConstraintesValidation",
                table: "ParametresGeneraux",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByUtilisateurId",
                table: "ParametresGeneraux",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreation",
                table: "ParametresGeneraux",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateModification",
                table: "ParametresGeneraux",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstActif",
                table: "ParametresGeneraux",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstModifiable",
                table: "ParametresGeneraux",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstRequis",
                table: "ParametresGeneraux",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstSensible",
                table: "ParametresGeneraux",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ParametresGeneraux",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Libelle",
                table: "ParametresGeneraux",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedByUtilisateurId",
                table: "ParametresGeneraux",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OptionsPossibles",
                table: "ParametresGeneraux",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrdreAffichage",
                table: "ParametresGeneraux",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Remarques",
                table: "ParametresGeneraux",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeDonnee",
                table: "ParametresGeneraux",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ValeurParDefaut",
                table: "ParametresGeneraux",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Categorie",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "ConstraintesValidation",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "CreatedByUtilisateurId",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "DateCreation",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "DateModification",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "EstActif",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "EstModifiable",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "EstRequis",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "EstSensible",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "Libelle",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "ModifiedByUtilisateurId",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "OptionsPossibles",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "OrdreAffichage",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "Remarques",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "TypeDonnee",
                table: "ParametresGeneraux");

            migrationBuilder.DropColumn(
                name: "ValeurParDefaut",
                table: "ParametresGeneraux");

            migrationBuilder.AlterColumn<string>(
                name: "Valeur",
                table: "ParametresGeneraux",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ParametresGeneraux",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
