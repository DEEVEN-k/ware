using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wade.Modules.Pilotage.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class Initiale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "pilotage");

            migrationBuilder.CreateTable(
                name: "definition_alerte",
                schema: "pilotage",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    objet = table.Column<string>(type: "text", nullable: false),
                    fait_generateur = table.Column<string>(type: "text", nullable: false),
                    declenchement = table.Column<string>(type: "text", nullable: false),
                    rappel = table.Column<string>(type: "text", nullable: false),
                    canal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    urgence = table.Column<int>(type: "integer", nullable: false),
                    modele_libelle = table.Column<string>(type: "text", nullable: false),
                    parametrable_organisation = table.Column<bool>(type: "boolean", nullable: false),
                    objet_parametrage = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_definition_alerte", x => x.code);
                    table.CheckConstraint("ck_definition_alerte_urgence", "urgence >= 1");
                });

            migrationBuilder.CreateTable(
                name: "parametre",
                schema: "pilotage",
                columns: table => new
                {
                    cle = table.Column<string>(type: "text", nullable: false),
                    portee = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cible = table.Column<string>(type: "text", nullable: false),
                    libelle = table.Column<string>(type: "text", nullable: false),
                    valeur = table.Column<JsonDocument>(type: "jsonb", nullable: false),
                    niveau_administration = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    modifiable_par = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    source = table.Column<string>(type: "text", nullable: false),
                    modifie_par_id = table.Column<Guid>(type: "uuid", nullable: false),
                    modifie_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_parametre", x => new { x.cle, x.portee, x.cible });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "definition_alerte",
                schema: "pilotage");

            migrationBuilder.DropTable(
                name: "parametre",
                schema: "pilotage");
        }
    }
}
