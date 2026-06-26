using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;

namespace PortalCopa26.Services;

public class GruposService(AppDbContext db)
{
    public async Task<List<GrupoSimuladorDto>> GetGruposAsync()
    {
        return await db.Grupos
            .OrderBy(g => g.Letra)
            .Select(g => new GrupoSimuladorDto
            {
                Id    = g.Id,
                Letra = g.Letra,
                Nome  = g.Nome,
                Selecoes = g.Selecoes
                    .OrderBy(s => s.Nome)
                    .Select(s => new SelecaoSimuladorDto
                    {
                        Id                 = s.Id,
                        Nome               = s.Nome,
                        CodigoPais         = s.CodigoPais,
                        PosicaoRankingFifa = s.RankingFifa != null ? s.RankingFifa.Posicao : (int?)null
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<List<SimuladorJogoDto>> GetJogosPorGrupoAsync(string letraGrupo)
    {
        return await db.Jogos
            .Where(j => j.Fase == "Grupos" && j.Grupo != null && j.Grupo.Letra == letraGrupo)
            .OrderBy(j => j.DataHora)
            .Select(j => new SimuladorJogoDto
            {
                JogoId              = j.Id,
                DataHora            = j.DataHora,
                NomeMandante        = j.SelecaoMandante  != null ? j.SelecaoMandante.Nome       : string.Empty,
                CodigoPaisMandante  = j.SelecaoMandante  != null ? j.SelecaoMandante.CodigoPais : string.Empty,
                NomeVisitante       = j.SelecaoVisitante != null ? j.SelecaoVisitante.Nome       : string.Empty,
                CodigoPaisVisitante = j.SelecaoVisitante != null ? j.SelecaoVisitante.CodigoPais : string.Empty,
                GolsMandante        = j.GolsMandante,
                GolsVisitante       = j.GolsVisitante
            })
            .ToListAsync();
    }

    public async Task<List<ClassificacaoItemDto>> GetClassificacaoDoGrupoAsync(string letraGrupo)
    {
        var jogos = await GetJogosPorGrupoAsync(letraGrupo);

        var selecoes = await db.Selecoes
            .Where(s => s.Grupo.Letra == letraGrupo)
            .Select(s => new SelecaoSimuladorDto
            {
                Id                 = s.Id,
                Nome               = s.Nome,
                CodigoPais         = s.CodigoPais,
                PosicaoRankingFifa = s.RankingFifa != null ? s.RankingFifa.Posicao : (int?)null
            })
            .ToListAsync();

        return ClassificacaoCalculator.Calcular(jogos, selecoes);
    }

    public async Task SalvarResultadoAsync(int jogoId, int? golsMandante, int? golsVisitante)
    {
        var jogo = await db.Jogos.FindAsync(jogoId);
        if (jogo is null) return;

        jogo.GolsMandante  = golsMandante;
        jogo.GolsVisitante = golsVisitante;
        await db.SaveChangesAsync();
    }
}
