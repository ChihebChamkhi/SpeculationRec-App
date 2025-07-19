using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemRec.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Centres",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Centres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SousTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SousTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeReclamations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeReclamations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    NomPrenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Matricule = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    AdresseMessagerie = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecSousTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    FKSousType = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FKTypeReclamation = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecSousTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecSousTypes_SousTypes_FKSousType",
                        column: x => x.FKSousType,
                        principalTable: "SousTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecSousTypes_TypeReclamations_FKTypeReclamation",
                        column: x => x.FKTypeReclamation,
                        principalTable: "TypeReclamations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Speculations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FKUtilisateur = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Speculations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Speculations_Utilisateurs_FKUtilisateur",
                        column: x => x.FKUtilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    NomUsine = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FKUtilisateur = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usines_Utilisateurs_FKUtilisateur",
                        column: x => x.FKUtilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FKSpeculation = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Speculations_FKSpeculation",
                        column: x => x.FKSpeculation,
                        principalTable: "Speculations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CentreSpeculations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    Activation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FKCentre = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FKSpeculation = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CentreSpeculations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CentreSpeculations_Centres_FKCentre",
                        column: x => x.FKCentre,
                        principalTable: "Centres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CentreSpeculations_Speculations_FKSpeculation",
                        column: x => x.FKSpeculation,
                        principalTable: "Speculations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Messageries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    FKUtilisateur = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FKSpeculation = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messageries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messageries_Speculations_FKSpeculation",
                        column: x => x.FKSpeculation,
                        principalTable: "Speculations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messageries_Utilisateurs_FKUtilisateur",
                        column: x => x.FKUtilisateur,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FicheReclamations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    Lot = table.Column<int>(type: "int", nullable: false),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateReclamation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Datecloture = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Datereponsereclamat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Datereponsecommen = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConsultReponse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dateconsultationreponse = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Commentaireaudit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reponsereclamation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Datereception = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Numerocamion = table.Column<int>(type: "int", nullable: false),
                    NumeroBatiment = table.Column<int>(type: "int", nullable: false),
                    Respsaisie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FKCentreSpeculation = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FKRec_soustype = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FKUsine = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FicheReclamations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FicheReclamations_CentreSpeculations_FKCentreSpeculation",
                        column: x => x.FKCentreSpeculation,
                        principalTable: "CentreSpeculations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FicheReclamations_RecSousTypes_FKRec_soustype",
                        column: x => x.FKRec_soustype,
                        principalTable: "RecSousTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FicheReclamations_Usines_FKUsine",
                        column: x => x.FKUsine,
                        principalTable: "Usines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PiecesJointes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActif = table.Column<bool>(type: "bit", nullable: false),
                    NomFichier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CheminFichier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FKFicheReclamation = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PiecesJointes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PiecesJointes_FicheReclamations_FKFicheReclamation",
                        column: x => x.FKFicheReclamation,
                        principalTable: "FicheReclamations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_FKSpeculation",
                table: "Articles",
                column: "FKSpeculation");

            migrationBuilder.CreateIndex(
                name: "IX_CentreSpeculations_FKCentre",
                table: "CentreSpeculations",
                column: "FKCentre");

            migrationBuilder.CreateIndex(
                name: "IX_CentreSpeculations_FKSpeculation",
                table: "CentreSpeculations",
                column: "FKSpeculation");

            migrationBuilder.CreateIndex(
                name: "IX_FicheReclamations_FKCentreSpeculation",
                table: "FicheReclamations",
                column: "FKCentreSpeculation");

            migrationBuilder.CreateIndex(
                name: "IX_FicheReclamations_FKRec_soustype",
                table: "FicheReclamations",
                column: "FKRec_soustype");

            migrationBuilder.CreateIndex(
                name: "IX_FicheReclamations_FKUsine",
                table: "FicheReclamations",
                column: "FKUsine");

            migrationBuilder.CreateIndex(
                name: "IX_Messageries_FKSpeculation",
                table: "Messageries",
                column: "FKSpeculation");

            migrationBuilder.CreateIndex(
                name: "IX_Messageries_FKUtilisateur",
                table: "Messageries",
                column: "FKUtilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_PiecesJointes_FKFicheReclamation",
                table: "PiecesJointes",
                column: "FKFicheReclamation");

            migrationBuilder.CreateIndex(
                name: "IX_RecSousTypes_FKSousType",
                table: "RecSousTypes",
                column: "FKSousType");

            migrationBuilder.CreateIndex(
                name: "IX_RecSousTypes_FKTypeReclamation",
                table: "RecSousTypes",
                column: "FKTypeReclamation");

            migrationBuilder.CreateIndex(
                name: "IX_Speculations_FKUtilisateur",
                table: "Speculations",
                column: "FKUtilisateur");

            migrationBuilder.CreateIndex(
                name: "IX_Usines_FKUtilisateur",
                table: "Usines",
                column: "FKUtilisateur");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "Messageries");

            migrationBuilder.DropTable(
                name: "PiecesJointes");

            migrationBuilder.DropTable(
                name: "FicheReclamations");

            migrationBuilder.DropTable(
                name: "CentreSpeculations");

            migrationBuilder.DropTable(
                name: "RecSousTypes");

            migrationBuilder.DropTable(
                name: "Usines");

            migrationBuilder.DropTable(
                name: "Centres");

            migrationBuilder.DropTable(
                name: "Speculations");

            migrationBuilder.DropTable(
                name: "SousTypes");

            migrationBuilder.DropTable(
                name: "TypeReclamations");

            migrationBuilder.DropTable(
                name: "Utilisateurs");
        }
    }
}
