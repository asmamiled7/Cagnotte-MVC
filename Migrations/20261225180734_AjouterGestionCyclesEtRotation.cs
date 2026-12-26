using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cagnotte.Migrations
{
    /// <inheritdoc />
    public partial class AjouterGestionCyclesEtRotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Virements_CagnotteId",
                table: "Virements");

            migrationBuilder.DropIndex(
                name: "IX_Distributions_CagnotteId",
                table: "Distributions");

            migrationBuilder.AddColumn<int>(
                name: "NumeroCycle",
                table: "Virements",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "PeriodeConcernee",
                table: "Virements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "NumeroCycle",
                table: "Distributions",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "PeriodeConcernee",
                table: "Distributions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCloture",
                table: "Cagnottes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstTerminee",
                table: "Cagnottes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "NumeroCycleEnCours",
                table: "Cagnottes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Virements_CagnotteId_UtilisateurId_NumeroCycle",
                table: "Virements",
                columns: new[] { "CagnotteId", "UtilisateurId", "NumeroCycle" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_CagnotteId_BeneficiaireId",
                table: "Distributions",
                columns: new[] { "CagnotteId", "BeneficiaireId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_CagnotteId_NumeroCycle",
                table: "Distributions",
                columns: new[] { "CagnotteId", "NumeroCycle" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Virements_CagnotteId_UtilisateurId_NumeroCycle",
                table: "Virements");

            migrationBuilder.DropIndex(
                name: "IX_Distributions_CagnotteId_BeneficiaireId",
                table: "Distributions");

            migrationBuilder.DropIndex(
                name: "IX_Distributions_CagnotteId_NumeroCycle",
                table: "Distributions");

            migrationBuilder.DropColumn(
                name: "NumeroCycle",
                table: "Virements");

            migrationBuilder.DropColumn(
                name: "PeriodeConcernee",
                table: "Virements");

            migrationBuilder.DropColumn(
                name: "NumeroCycle",
                table: "Distributions");

            migrationBuilder.DropColumn(
                name: "PeriodeConcernee",
                table: "Distributions");

            migrationBuilder.DropColumn(
                name: "DateCloture",
                table: "Cagnottes");

            migrationBuilder.DropColumn(
                name: "EstTerminee",
                table: "Cagnottes");

            migrationBuilder.DropColumn(
                name: "NumeroCycleEnCours",
                table: "Cagnottes");

            migrationBuilder.CreateIndex(
                name: "IX_Virements_CagnotteId",
                table: "Virements",
                column: "CagnotteId");

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_CagnotteId",
                table: "Distributions",
                column: "CagnotteId");
        }
    }
}
