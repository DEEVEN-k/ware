using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wade.Modules.Referentiels.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class Initiale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "referentiel");

            migrationBuilder.CreateTable(
                name: "bulle",
                schema: "referentiel",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    ordre = table.Column<int>(type: "integer", nullable: false),
                    domaine = table.Column<string>(type: "text", nullable: false),
                    libelle = table.Column<string>(type: "text", nullable: false),
                    determinante = table.Column<bool>(type: "boolean", nullable: false),
                    champs = table.Column<List<string>>(type: "text[]", nullable: false),
                    definition = table.Column<string>(type: "text", nullable: false),
                    exemples = table.Column<List<string>>(type: "text[]", nullable: false),
                    contre_exemple = table.Column<string>(type: "text", nullable: true),
                    consequence = table.Column<string>(type: "text", nullable: false),
                    fiche_developpee = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bulle", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "definition_champ",
                schema: "referentiel",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    ordre = table.Column<int>(type: "integer", nullable: false),
                    niveau = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    juridiction = table.Column<string>(type: "text", nullable: false),
                    bloc = table.Column<string>(type: "text", nullable: false),
                    libelle_affiche = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    valeurs = table.Column<List<string>>(type: "text[]", nullable: false),
                    source_valeurs = table.Column<string>(type: "text", nullable: true),
                    alimente_moteur = table.Column<bool>(type: "boolean", nullable: false),
                    rubrique_socle = table.Column<string>(type: "text", nullable: true),
                    aide_id = table.Column<string>(type: "text", nullable: true),
                    export_registre = table.Column<bool>(type: "boolean", nullable: false),
                    note = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_definition_champ", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "jeu_bulles",
                schema: "referentiel",
                columns: table => new
                {
                    version = table.Column<string>(type: "text", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: true),
                    reserve_interpretation = table.Column<string>(type: "text", nullable: false),
                    regle_heritage = table.Column<string>(type: "text", nullable: false),
                    empreinte = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_jeu_bulles", x => x.version);
                });

            migrationBuilder.CreateTable(
                name: "juridiction",
                schema: "referentiel",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    nom = table.Column<string>(type: "text", nullable: false),
                    nom_officiel = table.Column<string>(type: "text", nullable: false),
                    langue = table.Column<string>(type: "text", nullable: false),
                    socle_regional = table.Column<string>(type: "text", nullable: true),
                    herite_du_socle = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_juridiction", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "cas_recette",
                schema: "referentiel",
                columns: table => new
                {
                    code = table.Column<string>(type: "text", nullable: false),
                    juridiction_code = table.Column<string>(type: "character varying(8)", nullable: false),
                    ordre = table.Column<int>(type: "integer", nullable: false),
                    reponses = table.Column<string>(type: "jsonb", nullable: false),
                    regime_attendu = table.Column<string>(type: "text", nullable: false),
                    libelle_attendu = table.Column<string>(type: "text", nullable: false),
                    fondement = table.Column<string>(type: "text", nullable: false),
                    motif_attendu = table.Column<string>(type: "text", nullable: false),
                    aipd_attendue = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cas_recette", x => x.code);
                    table.ForeignKey(
                        name: "fk_cas_recette_juridiction_juridiction_code",
                        column: x => x.juridiction_code,
                        principalSchema: "referentiel",
                        principalTable: "juridiction",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "exigence_champ",
                schema: "referentiel",
                columns: table => new
                {
                    champ_id = table.Column<string>(type: "text", nullable: false),
                    juridiction_code = table.Column<string>(type: "character varying(8)", nullable: false),
                    niveau = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exigence_champ", x => new { x.champ_id, x.juridiction_code });
                    table.ForeignKey(
                        name: "fk_exigence_champ_definition_champ_champ_id",
                        column: x => x.champ_id,
                        principalSchema: "referentiel",
                        principalTable: "definition_champ",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_exigence_champ_juridiction_juridiction_code",
                        column: x => x.juridiction_code,
                        principalSchema: "referentiel",
                        principalTable: "juridiction",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "surcharge_bulle",
                schema: "referentiel",
                columns: table => new
                {
                    bulle_id = table.Column<string>(type: "text", nullable: false),
                    juridiction_code = table.Column<string>(type: "character varying(8)", nullable: false),
                    reference_surchargee = table.Column<bool>(type: "boolean", nullable: false),
                    reference = table.Column<string>(type: "text", nullable: true),
                    definition = table.Column<string>(type: "text", nullable: true),
                    consequence = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_surcharge_bulle", x => new { x.bulle_id, x.juridiction_code });
                    table.ForeignKey(
                        name: "fk_surcharge_bulle_bulle_bulle_id",
                        column: x => x.bulle_id,
                        principalSchema: "referentiel",
                        principalTable: "bulle",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_surcharge_bulle_juridiction_juridiction_code",
                        column: x => x.juridiction_code,
                        principalSchema: "referentiel",
                        principalTable: "juridiction",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "version",
                schema: "referentiel",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    juridiction_code = table.Column<string>(type: "character varying(8)", nullable: false),
                    numero = table.Column<string>(type: "text", nullable: false),
                    statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    date_version = table.Column<DateOnly>(type: "date", nullable: false),
                    charge_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    publie_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    publie_par = table.Column<Guid>(type: "uuid", nullable: true),
                    avertissement = table.Column<string>(type: "text", nullable: true),
                    contenu = table.Column<JsonDocument>(type: "jsonb", nullable: false),
                    empreinte = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_version", x => x.id);
                    table.ForeignKey(
                        name: "fk_version_juridiction_juridiction_code",
                        column: x => x.juridiction_code,
                        principalSchema: "referentiel",
                        principalTable: "juridiction",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bulle_ordre",
                schema: "referentiel",
                table: "bulle",
                column: "ordre");

            migrationBuilder.CreateIndex(
                name: "ix_cas_recette_juridiction_code",
                schema: "referentiel",
                table: "cas_recette",
                column: "juridiction_code");

            migrationBuilder.CreateIndex(
                name: "ix_definition_champ_ordre",
                schema: "referentiel",
                table: "definition_champ",
                column: "ordre");

            migrationBuilder.CreateIndex(
                name: "ix_exigence_champ_juridiction_code",
                schema: "referentiel",
                table: "exigence_champ",
                column: "juridiction_code");

            migrationBuilder.CreateIndex(
                name: "ix_surcharge_bulle_juridiction_code",
                schema: "referentiel",
                table: "surcharge_bulle",
                column: "juridiction_code");

            migrationBuilder.CreateIndex(
                name: "ix_version_juridiction_code_numero",
                schema: "referentiel",
                table: "version",
                columns: new[] { "juridiction_code", "numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_version_une_publiee_par_juridiction",
                schema: "referentiel",
                table: "version",
                column: "juridiction_code",
                unique: true,
                filter: "statut = 'Publie'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cas_recette",
                schema: "referentiel");

            migrationBuilder.DropTable(
                name: "exigence_champ",
                schema: "referentiel");

            migrationBuilder.DropTable(
                name: "jeu_bulles",
                schema: "referentiel");

            migrationBuilder.DropTable(
                name: "surcharge_bulle",
                schema: "referentiel");

            migrationBuilder.DropTable(
                name: "version",
                schema: "referentiel");

            migrationBuilder.DropTable(
                name: "definition_champ",
                schema: "referentiel");

            migrationBuilder.DropTable(
                name: "bulle",
                schema: "referentiel");

            migrationBuilder.DropTable(
                name: "juridiction",
                schema: "referentiel");
        }
    }
}
