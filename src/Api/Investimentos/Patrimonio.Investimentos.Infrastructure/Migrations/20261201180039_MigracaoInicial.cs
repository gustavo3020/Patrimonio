using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Patrimonio.Investimentos.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "investimentos");

            migrationBuilder.CreateTable(
                name: "Ativos",
                schema: "investimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomeNormalizado = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Ticker = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DataAlteracao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ativos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estrategias",
                schema: "investimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AtivoId = table.Column<int>(type: "integer", nullable: false),
                    DataInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    DataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DataAlteracao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estrategias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Estrategias_Ativos_AtivoId",
                        column: x => x.AtivoId,
                        principalSchema: "investimentos",
                        principalTable: "Ativos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Operacoes",
                schema: "investimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    TipoOpcao = table.Column<int>(type: "integer", nullable: false),
                    TipoNegociacao = table.Column<int>(type: "integer", nullable: false),
                    Opcao = table.Column<string>(type: "text", nullable: false),
                    Vencimento = table.Column<DateOnly>(type: "date", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false),
                    Encerramento = table.Column<DateOnly>(type: "date", nullable: true),
                    Exercido = table.Column<bool>(type: "boolean", nullable: true),
                    EstrategiaId = table.Column<int>(type: "integer", nullable: false),
                    Corretagem = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Emolumentos = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Iss = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Liquidacao = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Preco = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Registro = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Strike = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DataAlteracao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Operacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Operacoes_Estrategias_EstrategiaId",
                        column: x => x.EstrategiaId,
                        principalSchema: "investimentos",
                        principalTable: "Estrategias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ativos_NomeNormalizado",
                schema: "investimentos",
                table: "Ativos",
                column: "NomeNormalizado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ativos_Ticker",
                schema: "investimentos",
                table: "Ativos",
                column: "Ticker",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Estrategias_AtivoId",
                schema: "investimentos",
                table: "Estrategias",
                column: "AtivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Operacoes_EstrategiaId",
                schema: "investimentos",
                table: "Operacoes",
                column: "EstrategiaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Operacoes",
                schema: "investimentos");

            migrationBuilder.DropTable(
                name: "Estrategias",
                schema: "investimentos");

            migrationBuilder.DropTable(
                name: "Ativos",
                schema: "investimentos");
        }
    }
}
