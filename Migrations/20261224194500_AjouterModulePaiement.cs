using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cagnotte.Migrations
{
    /// <inheritdoc />
    public partial class AjouterModulePaiement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Distributions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CagnotteId = table.Column<int>(type: "int", nullable: false),
                    BeneficiaireId = table.Column<int>(type: "int", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DateDistribution = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ParPriorite = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Distributions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Distributions_Cagnottes_CagnotteId",
                        column: x => x.CagnotteId,
                        principalTable: "Cagnottes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Distributions_Utilisateurs_BeneficiaireId",
                        column: x => x.BeneficiaireId,
                        principalTable: "Utilisateurs",
                        principalColumn: "UtilisateurId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Virements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    CagnotteId = table.Column<int>(type: "int", nullable: false),
                    RIBEmetteur = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: false),
                    RIBDestinataire = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TypeVirement = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DateVirement = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Virements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Virements_Cagnottes_CagnotteId",
                        column: x => x.CagnotteId,
                        principalTable: "Cagnottes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Virements_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "UtilisateurId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_BeneficiaireId",
                table: "Distributions",
                column: "BeneficiaireId");

            migrationBuilder.CreateIndex(
                name: "IX_Distributions_CagnotteId",
                table: "Distributions",
                column: "CagnotteId");

            migrationBuilder.CreateIndex(
                name: "IX_Virements_CagnotteId",
                table: "Virements",
                column: "CagnotteId");

            migrationBuilder.CreateIndex(
                name: "IX_Virements_UtilisateurId",
                table: "Virements",
                column: "UtilisateurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Distributions");

            migrationBuilder.DropTable(
                name: "Virements");
        }
    }
}
