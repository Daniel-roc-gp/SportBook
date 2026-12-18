using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportBook.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class BloqueoCancha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bloqueo_cancha",
                columns: table => new
                {
                    id_bloqueo = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_cancha = table.Column<long>(type: "bigint", nullable: false),
                    id_horario = table.Column<long>(type: "bigint", nullable: false),
                    fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    motivo = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false, collation: "utf8mb4_0900_ai_ci")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.id_bloqueo);
                    table.ForeignKey(
                        name: "fk_bloqueo_cancha_cancha",
                        column: x => x.id_cancha,
                        principalTable: "cancha",
                        principalColumn: "id_cancha",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bloqueo_cancha_horario",
                        column: x => x.id_horario,
                        principalTable: "horario",
                        principalColumn: "id_horario",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateIndex(
                name: "idx_bloqueo_cancha_fecha_horario",
                table: "bloqueo_cancha",
                columns: new[] { "id_cancha", "id_horario", "fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_bloqueo_cancha_id_horario",
                table: "bloqueo_cancha",
                column: "id_horario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bloqueo_cancha");
        }
    }
}
