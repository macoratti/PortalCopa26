using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;

namespace PortalCopa26.Services;

public class SimuladorService(AppDbContext db)
{
    public async Task<int> ObterOuCriarSimulacaoAtualAsync()
    {
        var atual = await db.Simulacoes.FirstOrDefaultAsync(s => s.IsAtual);
        if (atual is not null)
            return atual.Id;

        atual = new Simulacao { IsAtual = true, DataCriacao = DateTime.UtcNow };
        db.Simulacoes.Add(atual);
        await db.SaveChangesAsync();
        return atual.Id;
    }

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
                        Id               = s.Id,
                        Nome             = s.Nome,
                        CodigoPais       = s.CodigoPais,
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
                JogoId             = j.Id,
                DataHora           = j.DataHora,
                NomeMandante       = j.SelecaoMandante != null ? j.SelecaoMandante.Nome       : string.Empty,
                CodigoPaisMandante = j.SelecaoMandante != null ? j.SelecaoMandante.CodigoPais : string.Empty,
                NomeVisitante      = j.SelecaoVisitante != null ? j.SelecaoVisitante.Nome       : string.Empty,
                CodigoPaisVisitante = j.SelecaoVisitante != null ? j.SelecaoVisitante.CodigoPais : string.Empty,
                GolsMandante       = null,
                GolsVisitante      = null
            })
            .ToListAsync();
    }

    public async Task<Dictionary<int, (int? GolsMandante, int? GolsVisitante)>> GetPlacaresPorJogoAsync(int simulacaoId)
    {
        var registros = await db.SimulacaoJogos
            .Where(sj => sj.SimulacaoId == simulacaoId)
            .Select(sj => new { sj.JogoId, sj.GolsMandante, sj.GolsVisitante })
            .ToListAsync();

        return registros.ToDictionary(
            r => r.JogoId,
            r => (r.GolsMandante, r.GolsVisitante));
    }

    public async Task SalvarPlacarAsync(int simulacaoId, int jogoId, int? golsMandante, int? golsVisitante)
    {
        var registro = await db.SimulacaoJogos
            .FirstOrDefaultAsync(sj => sj.SimulacaoId == simulacaoId && sj.JogoId == jogoId);

        if (golsMandante is null && golsVisitante is null)
        {
            if (registro is not null)
            {
                db.SimulacaoJogos.Remove(registro);
                await db.SaveChangesAsync();
            }
            return;
        }

        if (registro is null)
        {
            db.SimulacaoJogos.Add(new SimulacaoJogo
            {
                SimulacaoId   = simulacaoId,
                JogoId        = jogoId,
                GolsMandante  = golsMandante,
                GolsVisitante = golsVisitante
            });
        }
        else
        {
            registro.GolsMandante  = golsMandante;
            registro.GolsVisitante = golsVisitante;
        }

        await db.SaveChangesAsync();
    }

    public async Task LimparGrupoAsync(int simulacaoId, string letraGrupo)
    {
        var jogoIds = await db.Jogos
            .Where(j => j.Grupo != null && j.Grupo.Letra == letraGrupo)
            .Select(j => j.Id)
            .ToListAsync();

        var registros = await db.SimulacaoJogos
            .Where(sj => sj.SimulacaoId == simulacaoId && jogoIds.Contains(sj.JogoId))
            .ToListAsync();

        db.SimulacaoJogos.RemoveRange(registros);
        await db.SaveChangesAsync();
    }

    public async Task LimparTudoAsync(int simulacaoId)
    {
        var registros = await db.SimulacaoJogos
            .Where(sj => sj.SimulacaoId == simulacaoId)
            .ToListAsync();

        db.SimulacaoJogos.RemoveRange(registros);
        await db.SaveChangesAsync();
    }

    public List<ClassificacaoItemDto> CalcularClassificacao(
        List<SimuladorJogoDto> jogos,
        List<SelecaoSimuladorDto> selecoes) =>
        ClassificacaoCalculator.Calcular(jogos, selecoes);
}
