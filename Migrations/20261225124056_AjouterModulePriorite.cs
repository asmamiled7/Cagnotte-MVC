using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cagnotte.Migrations
{
    /// <inheritdoc />
    public partial class AjouterModulePriorite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DemandePrioritaire",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    CagnotteId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateSoumission = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstApprouvee = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandePrioritaire", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DemandePrioritaire_Cagnottes_CagnotteId",
                        column: x => x.CagnotteId,
                        principalTable: "Cagnottes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DemandePrioritaire_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "UtilisateurId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FichierJoint",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DemandeId = table.Column<int>(type: "int", nullable: false),
                    NomFichier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeMime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlAcces = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateAjout = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FichierJoint", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FichierJoint_DemandePrioritaire_DemandeId",
                        column: x => x.DemandeId,
                        principalTable: "DemandePrioritaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DemandeId = table.Column<int>(type: "int", nullable: false),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    EstAccepte = table.Column<bool>(type: "bit", nullable: false),
                    DateVote = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vote_DemandePrioritaire_DemandeId",
                        column: x => x.DemandeId,
                        principalTable: "DemandePrioritaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DemandePrioritaire_CagnotteId",
                table: "DemandePrioritaire",
                column: "CagnotteId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandePrioritaire_UtilisateurId",
                table: "DemandePrioritaire",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_FichierJoint_DemandeId",
                table: "FichierJoint",
                column: "DemandeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vote_DemandeId_UtilisateurId",
                table: "Vote",
                columns: new[] { "DemandeId", "UtilisateurId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FichierJoint");

            migrationBuilder.DropTable(
                name: "Vote");

            migrationBuilder.DropTable(
                name: "DemandePrioritaire");
        }
    }
}
