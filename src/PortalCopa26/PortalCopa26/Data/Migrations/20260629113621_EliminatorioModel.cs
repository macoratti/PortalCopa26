using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortalCopa26.Data.Migrations
{
    /// <inheritdoc />
    public partial class EliminatorioModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoCasaId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoForaId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Selecoes_Grupos_GrupoId",
                table: "Selecoes");

            migrationBuilder.DropForeignKey(
                name: "FK_SimulacoesJogos_Jogos_JogoId",
                table: "SimulacoesJogos");

            migrationBuilder.DropForeignKey(
                name: "FK_SimulacoesJogos_Simulacoes_SimulacaoId",
                table: "SimulacoesJogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_SelecaoCasaId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_SelecaoForaId",
                table: "Jogos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SimulacoesJogos",
                table: "SimulacoesJogos");

            migrationBuilder.DropColumn(
                name: "UrlBandeira",
                table: "Selecoes");

            migrationBuilder.DropColumn(
                name: "CodigoPais",
                table: "RankingFifa");

            migrationBuilder.DropColumn(
                name: "Confederacao",
                table: "RankingFifa");

            migrationBuilder.DropColumn(
                name: "SelecaoNome",
                table: "RankingFifa");

            migrationBuilder.DropColumn(
                name: "SelecaoCasaId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "SelecaoForaId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "Gols",
                table: "Jogadores");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "Grupos");

            migrationBuilder.DropColumn(
                name: "GolsCasa",
                table: "SimulacoesJogos");

            migrationBuilder.DropColumn(
                name: "GolsFora",
                table: "SimulacoesJogos");

            migrationBuilder.RenameTable(
                name: "SimulacoesJogos",
                newName: "SimulacaoJogos");

            migrationBuilder.RenameColumn(
                name: "GolsFora",
                table: "Jogos",
                newName: "VencedorId");

            migrationBuilder.RenameColumn(
                name: "GolsCasa",
                table: "Jogos",
                newName: "SelecaoVisitanteId");

            migrationBuilder.RenameColumn(
                name: "ParticipacoesCopas",
                table: "Jogadores",
                newName: "GolsSelecao");

            migrationBuilder.RenameIndex(
                name: "IX_SimulacoesJogos_SimulacaoId",
                table: "SimulacaoJogos",
                newName: "IX_SimulacaoJogos_SimulacaoId");

            migrationBuilder.RenameIndex(
                name: "IX_SimulacoesJogos_JogoId",
                table: "SimulacaoJogos",
                newName: "IX_SimulacaoJogos_JogoId");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Simulacoes",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<bool>(
                name: "IsAtual",
                table: "Simulacoes",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FlagUrl",
                table: "Selecoes",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tecnico",
                table: "Selecoes",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelecaoId",
                table: "RankingFifa",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Variacao",
                table: "RankingFifa",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstadioSedeId",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsMandante",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsMandantePenaltis",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsMandanteProrrogacao",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsVisitante",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsVisitantePenaltis",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsVisitanteProrrogacao",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JogoOrigemMandanteId",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JogoOrigemVisitanteId",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroNaFase",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelecaoMandanteId",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Letra",
                table: "Grupos",
                type: "TEXT",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "GolsMandante",
                table: "SimulacaoJogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsVisitante",
                table: "SimulacaoJogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SimulacaoJogos",
                table: "SimulacaoJogos",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "EstadioSedes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Cidade = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Pais = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Capacidade = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadioSedes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RankingFifa_SelecaoId",
                table: "RankingFifa",
                column: "SelecaoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_EstadioSedeId",
                table: "Jogos",
                column: "EstadioSedeId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_JogoOrigemMandanteId",
                table: "Jogos",
                column: "JogoOrigemMandanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_JogoOrigemVisitanteId",
                table: "Jogos",
                column: "JogoOrigemVisitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_SelecaoMandanteId",
                table: "Jogos",
                column: "SelecaoMandanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_SelecaoVisitanteId",
                table: "Jogos",
                column: "SelecaoVisitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_VencedorId",
                table: "Jogos",
                column: "VencedorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_EstadioSedes_EstadioSedeId",
                table: "Jogos",
                column: "EstadioSedeId",
                principalTable: "EstadioSedes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemMandanteId",
                table: "Jogos",
                column: "JogoOrigemMandanteId",
                principalTable: "Jogos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemVisitanteId",
                table: "Jogos",
                column: "JogoOrigemVisitanteId",
                principalTable: "Jogos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoMandanteId",
                table: "Jogos",
                column: "SelecaoMandanteId",
                principalTable: "Selecoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoVisitanteId",
                table: "Jogos",
                column: "SelecaoVisitanteId",
                principalTable: "Selecoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Selecoes_VencedorId",
                table: "Jogos",
                column: "VencedorId",
                principalTable: "Selecoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_RankingFifa_Selecoes_SelecaoId",
                table: "RankingFifa",
                column: "SelecaoId",
                principalTable: "Selecoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Selecoes_Grupos_GrupoId",
                table: "Selecoes",
                column: "GrupoId",
                principalTable: "Grupos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SimulacaoJogos_Jogos_JogoId",
                table: "SimulacaoJogos",
                column: "JogoId",
                principalTable: "Jogos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SimulacaoJogos_Simulacoes_SimulacaoId",
                table: "SimulacaoJogos",
                column: "SimulacaoId",
                principalTable: "Simulacoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_EstadioSedes_EstadioSedeId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemMandanteId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemVisitanteId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoMandanteId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoVisitanteId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Selecoes_VencedorId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_RankingFifa_Selecoes_SelecaoId",
                table: "RankingFifa");

            migrationBuilder.DropForeignKey(
                name: "FK_Selecoes_Grupos_GrupoId",
                table: "Selecoes");

            migrationBuilder.DropForeignKey(
                name: "FK_SimulacaoJogos_Jogos_JogoId",
                table: "SimulacaoJogos");

            migrationBuilder.DropForeignKey(
                name: "FK_SimulacaoJogos_Simulacoes_SimulacaoId",
                table: "SimulacaoJogos");

            migrationBuilder.DropTable(
                name: "EstadioSedes");

            migrationBuilder.DropIndex(
                name: "IX_RankingFifa_SelecaoId",
                table: "RankingFifa");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_EstadioSedeId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_JogoOrigemMandanteId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_JogoOrigemVisitanteId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_SelecaoMandanteId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_SelecaoVisitanteId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_VencedorId",
                table: "Jogos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SimulacaoJogos",
                table: "SimulacaoJogos");

            migrationBuilder.DropColumn(
                name: "IsAtual",
                table: "Simulacoes");

            migrationBuilder.DropColumn(
                name: "FlagUrl",
                table: "Selecoes");

            migrationBuilder.DropColumn(
                name: "Tecnico",
                table: "Selecoes");

            migrationBuilder.DropColumn(
                name: "SelecaoId",
                table: "RankingFifa");

            migrationBuilder.DropColumn(
                name: "Variacao",
                table: "RankingFifa");

            migrationBuilder.DropColumn(
                name: "EstadioSedeId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "GolsMandante",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "GolsMandantePenaltis",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "GolsMandanteProrrogacao",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "GolsVisitante",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "GolsVisitantePenaltis",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "GolsVisitanteProrrogacao",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "JogoOrigemMandanteId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "JogoOrigemVisitanteId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "NumeroNaFase",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "SelecaoMandanteId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "Letra",
                table: "Grupos");

            migrationBuilder.DropColumn(
                name: "GolsMandante",
                table: "SimulacaoJogos");

            migrationBuilder.DropColumn(
                name: "GolsVisitante",
                table: "SimulacaoJogos");

            migrationBuilder.RenameTable(
                name: "SimulacaoJogos",
                newName: "SimulacoesJogos");

            migrationBuilder.RenameColumn(
                name: "VencedorId",
                table: "Jogos",
                newName: "GolsFora");

            migrationBuilder.RenameColumn(
                name: "SelecaoVisitanteId",
                table: "Jogos",
                newName: "GolsCasa");

            migrationBuilder.RenameColumn(
                name: "GolsSelecao",
                table: "Jogadores",
                newName: "ParticipacoesCopas");

            migrationBuilder.RenameIndex(
                name: "IX_SimulacaoJogos_SimulacaoId",
                table: "SimulacoesJogos",
                newName: "IX_SimulacoesJogos_SimulacaoId");

            migrationBuilder.RenameIndex(
                name: "IX_SimulacaoJogos_JogoId",
                table: "SimulacoesJogos",
                newName: "IX_SimulacoesJogos_JogoId");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Simulacoes",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UrlBandeira",
                table: "Selecoes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoPais",
                table: "RankingFifa",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Confederacao",
                table: "RankingFifa",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SelecaoNome",
                table: "RankingFifa",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SelecaoCasaId",
                table: "Jogos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SelecaoForaId",
                table: "Jogos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gols",
                table: "Jogadores",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "Grupos",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GolsCasa",
                table: "SimulacoesJogos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GolsFora",
                table: "SimulacoesJogos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SimulacoesJogos",
                table: "SimulacoesJogos",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_SelecaoCasaId",
                table: "Jogos",
                column: "SelecaoCasaId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_SelecaoForaId",
                table: "Jogos",
                column: "SelecaoForaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoCasaId",
                table: "Jogos",
                column: "SelecaoCasaId",
                principalTable: "Selecoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Selecoes_SelecaoForaId",
                table: "Jogos",
                column: "SelecaoForaId",
                principalTable: "Selecoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Selecoes_Grupos_GrupoId",
                table: "Selecoes",
                column: "GrupoId",
                principalTable: "Grupos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SimulacoesJogos_Jogos_JogoId",
                table: "SimulacoesJogos",
                column: "JogoId",
                principalTable: "Jogos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SimulacoesJogos_Simulacoes_SimulacaoId",
                table: "SimulacoesJogos",
                column: "SimulacaoId",
                principalTable: "Simulacoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
