using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wade.Modules.Acces.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class Initiale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "acces");

            migrationBuilder.CreateTable(
                name: "organisation",
                schema: "acces",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    denomination = table.Column<string>(type: "text", nullable: false),
                    forme_juridique = table.Column<string>(type: "text", nullable: true),
                    identifiant_fiscal = table.Column<string>(type: "text", nullable: true),
                    rccm = table.Column<string>(type: "text", nullable: true),
                    adresse = table.Column<string>(type: "text", nullable: true),
                    secteur = table.Column<string>(type: "text", nullable: true),
                    tranche_effectif = table.Column<string>(type: "text", nullable: true),
                    pays_etablissement = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    nature_publique = table.Column<bool>(type: "boolean", nullable: false),
                    mission_service_public = table.Column<bool>(type: "boolean", nullable: false),
                    visa_active = table.Column<bool>(type: "boolean", nullable: false),
                    circuit_fusionne = table.Column<bool>(type: "boolean", nullable: false),
                    groupe_parent_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organisation", x => x.id);
                    table.ForeignKey(
                        name: "fk_organisation_organisation_groupe_parent_id",
                        column: x => x.groupe_parent_id,
                        principalSchema: "acces",
                        principalTable: "organisation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "utilisateur",
                schema: "acces",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    courriel = table.Column<string>(type: "text", nullable: false),
                    nom_complet = table.Column<string>(type: "text", nullable: false),
                    double_auth_active = table.Column<bool>(type: "boolean", nullable: false),
                    actif = table.Column<bool>(type: "boolean", nullable: false),
                    derniere_connexion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_utilisateur", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cabinet",
                schema: "acces",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    denomination = table.Column<string>(type: "text", nullable: false),
                    organisation_propre_id = table.Column<Guid>(type: "uuid", nullable: false),
                    acces_dossier_propre_ouvert = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cabinet", x => x.id);
                    table.ForeignKey(
                        name: "fk_cabinet_organisation_organisation_propre_id",
                        column: x => x.organisation_propre_id,
                        principalSchema: "acces",
                        principalTable: "organisation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "service",
                schema: "acces",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    organisation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    libelle = table.Column<string>(type: "text", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service", x => x.id);
                    table.ForeignKey(
                        name: "fk_service_organisation_organisation_id",
                        column: x => x.organisation_id,
                        principalSchema: "acces",
                        principalTable: "organisation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_service_service_parent_id",
                        column: x => x.parent_id,
                        principalSchema: "acces",
                        principalTable: "service",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "membre_organisation",
                schema: "acces",
                columns: table => new
                {
                    utilisateur_id = table.Column<Guid>(type: "uuid", nullable: false),
                    organisation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    roles = table.Column<string[]>(type: "text[]", nullable: false),
                    perimetre_services = table.Column<List<Guid>>(type: "uuid[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_membre_organisation", x => x.utilisateur_id);
                    table.ForeignKey(
                        name: "fk_membre_organisation_organisation_organisation_id",
                        column: x => x.organisation_id,
                        principalSchema: "acces",
                        principalTable: "organisation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_membre_organisation_utilisateur_utilisateur_id",
                        column: x => x.utilisateur_id,
                        principalSchema: "acces",
                        principalTable: "utilisateur",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "mandat",
                schema: "acces",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    organisation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cabinet_id = table.Column<Guid>(type: "uuid", nullable: false),
                    niveau = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    portee = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    services_ou_entites = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    date_debut = table.Column<DateOnly>(type: "date", nullable: false),
                    date_fin = table.Column<DateOnly>(type: "date", nullable: true),
                    statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    actions_reservees = table.Column<string[]>(type: "text[]", nullable: false),
                    accepte_par_id = table.Column<Guid>(type: "uuid", nullable: true),
                    accepte_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_mandat", x => x.id);
                    table.ForeignKey(
                        name: "fk_mandat_cabinet_cabinet_id",
                        column: x => x.cabinet_id,
                        principalSchema: "acces",
                        principalTable: "cabinet",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_mandat_organisation_organisation_id",
                        column: x => x.organisation_id,
                        principalSchema: "acces",
                        principalTable: "organisation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "membre_cabinet",
                schema: "acces",
                columns: table => new
                {
                    utilisateur_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cabinet_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_membre_cabinet", x => x.utilisateur_id);
                    table.ForeignKey(
                        name: "fk_membre_cabinet_cabinet_cabinet_id",
                        column: x => x.cabinet_id,
                        principalSchema: "acces",
                        principalTable: "cabinet",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_membre_cabinet_utilisateur_utilisateur_id",
                        column: x => x.utilisateur_id,
                        principalSchema: "acces",
                        principalTable: "utilisateur",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "affectation",
                schema: "acces",
                columns: table => new
                {
                    mandat_id = table.Column<Guid>(type: "uuid", nullable: false),
                    utilisateur_id = table.Column<Guid>(type: "uuid", nullable: false),
                    opposee_par_organisation = table.Column<bool>(type: "boolean", nullable: false),
                    affecte_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_affectation", x => new { x.mandat_id, x.utilisateur_id });
                    table.ForeignKey(
                        name: "fk_affectation_mandat_mandat_id",
                        column: x => x.mandat_id,
                        principalSchema: "acces",
                        principalTable: "mandat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_affectation_membre_cabinet_utilisateur_id",
                        column: x => x.utilisateur_id,
                        principalSchema: "acces",
                        principalTable: "membre_cabinet",
                        principalColumn: "utilisateur_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_affectation_utilisateur_id",
                schema: "acces",
                table: "affectation",
                column: "utilisateur_id");

            migrationBuilder.CreateIndex(
                name: "ix_cabinet_organisation_propre_id",
                schema: "acces",
                table: "cabinet",
                column: "organisation_propre_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_mandat_cabinet_id",
                schema: "acces",
                table: "mandat",
                column: "cabinet_id");

            migrationBuilder.CreateIndex(
                name: "ix_mandat_organisation_id",
                schema: "acces",
                table: "mandat",
                column: "organisation_id");

            migrationBuilder.CreateIndex(
                name: "ix_membre_cabinet_cabinet_id",
                schema: "acces",
                table: "membre_cabinet",
                column: "cabinet_id");

            migrationBuilder.CreateIndex(
                name: "ix_membre_organisation_organisation_id",
                schema: "acces",
                table: "membre_organisation",
                column: "organisation_id");

            migrationBuilder.CreateIndex(
                name: "ix_organisation_groupe_parent_id",
                schema: "acces",
                table: "organisation",
                column: "groupe_parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_organisation_id",
                schema: "acces",
                table: "service",
                column: "organisation_id");

            migrationBuilder.CreateIndex(
                name: "ix_service_parent_id",
                schema: "acces",
                table: "service",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_utilisateur_courriel",
                schema: "acces",
                table: "utilisateur",
                column: "courriel",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "affectation",
                schema: "acces");

            migrationBuilder.DropTable(
                name: "membre_organisation",
                schema: "acces");

            migrationBuilder.DropTable(
                name: "service",
                schema: "acces");

            migrationBuilder.DropTable(
                name: "mandat",
                schema: "acces");

            migrationBuilder.DropTable(
                name: "membre_cabinet",
                schema: "acces");

            migrationBuilder.DropTable(
                name: "cabinet",
                schema: "acces");

            migrationBuilder.DropTable(
                name: "utilisateur",
                schema: "acces");

            migrationBuilder.DropTable(
                name: "organisation",
                schema: "acces");
        }
    }
}
