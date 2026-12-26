using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cagnotte.Migrations
{
    /// <inheritdoc />
    public partial class AddParrainage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Invitations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CagnotteId = table.Column<int>(type: "int", nullable: false),
                    ParrainId = table.Column<int>(type: "int", nullable: false),
                    EmailInvite = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    EstUtilise = table.Column<bool>(type: "bit", nullable: false),
                    DateExpiration = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invitations_Cagnottes_CagnotteId",
                        column: x => x.CagnotteId,
                        principalTable: "Cagnottes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invitations_Utilisateurs_ParrainId",
                        column: x => x.ParrainId,
                        principalTable: "Utilisateurs",
                        principalColumn: "UtilisateurId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Parrainages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParrainId = table.Column<int>(type: "int", nullable: false),
                    InviteId = table.Column<int>(type: "int", nullable: false),
                    CagnotteId = table.Column<int>(type: "int", nullable: false),
                    DateParrainage = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parrainages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Parrainages_Cagnottes_CagnotteId",
                        column: x => x.CagnotteId,
                        principalTable: "Cagnottes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Parrainages_Utilisateurs_InviteId",
                        column: x => x.InviteId,
                        principalTable: "Utilisateurs",
                        principalColumn: "UtilisateurId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Parrainages_Utilisateurs_ParrainId",
                        column: x => x.ParrainId,
                        principalTable: "Utilisateurs",
                        principalColumn: "UtilisateurId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_CagnotteId",
                table: "Invitations",
                column: "CagnotteId");

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_ParrainId",
                table: "Invitations",
                column: "ParrainId");

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_Token",
                table: "Invitations",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parrainages_CagnotteId_InviteId",
                table: "Parrainages",
                columns: new[] { "CagnotteId", "InviteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parrainages_InviteId",
                table: "Parrainages",
                column: "InviteId");

            migrationBuilder.CreateIndex(
                name: "IX_Parrainages_ParrainId",
                table: "Parrainages",
                column: "ParrainId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Invitations");

            migrationBuilder.DropTable(
                name: "Parrainages");
        }
    }
}
