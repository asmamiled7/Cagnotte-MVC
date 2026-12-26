using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cagnotte.Migrations
{
    /// <inheritdoc />
    public partial class RetirerFichierJointDeSqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.Sql("""
        IF OBJECT_ID(N'[dbo].[FichierJoint]', N'U') IS NOT NULL
        BEGIN
            DROP TABLE [dbo].[FichierJoint];
        END
        """);
}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FichierJoint",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DemandeId = table.Column<int>(type: "int", nullable: false),
                    DateAjout = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NomFichier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeMime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlAcces = table.Column<string>(type: "nvarchar(max)", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_FichierJoint_DemandeId",
                table: "FichierJoint",
                column: "DemandeId");
        }
    }
}
