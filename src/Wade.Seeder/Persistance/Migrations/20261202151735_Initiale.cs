using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Wade.Seeder.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class Initiale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "seed");

            migrationBuilder.CreateTable(
                name: "execution",
                schema: "seed",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    seeder = table.Column<string>(type: "text", nullable: false),
                    revision = table.Column<int>(type: "integer", nullable: false),
                    empreinte_sources = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: false),
                    execute_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    bilan = table.Column<string>(type: "text", nullable: false),
                    avertissements = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_execution", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_execution_seeder_execute_le",
                schema: "seed",
                table: "execution",
                columns: new[] { "seeder", "execute_le" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "execution",
                schema: "seed");
        }
    }
}
