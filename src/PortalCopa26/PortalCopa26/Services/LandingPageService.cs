using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;

namespace PortalCopa26.Services;

public class LandingPageService(AppDbContext db) : ILandingPageService
{
    public async Task<EstatisticasDto> GetEstatisticasAsync()
    {
        return new EstatisticasDto
        {
            TotalSelecoes = await db.Selecoes.CountAsync(),
            TotalGrupos   = await db.Grupos.CountAsync(),
            TotalJogos    = await db.Jogos.CountAsync(),
            TotalEstadios = await db.EstadioSedes.CountAsync()
        };
    }

    public async Task<List<JogoResumoDto>> GetProximosJogosAsync(int maxDias = 2)
    {
        var hoje = DateTime.Today;

        var jogos = await db.Jogos
            .Where(j => j.DataHora >= hoje)
            .OrderBy(j => j.DataHora)
            .Include(j => j.SelecaoMandante)
            .Include(j => j.SelecaoVisitante)
            .Include(j => j.Grupo)
            .ToListAsync();

        var diasDistintos = jogos
            .Select(j => j.DataHora.Date)
            .Distinct()
            .OrderBy(d => d)
            .Take(maxDias)
            .ToHashSet();

        return jogos
            .Where(j => diasDistintos.Contains(j.DataHora.Date))
            .Select(j => new JogoResumoDto
            {
                DataHora              = j.DataHora,
                NomeMandante          = j.SelecaoMandante?.Nome ?? string.Empty,
                CodigoPaisMandante    = j.SelecaoMandante?.CodigoPais ?? string.Empty,
                NomeVisitante         = j.SelecaoVisitante?.Nome ?? string.Empty,
                CodigoPaisVisitante   = j.SelecaoVisitante?.CodigoPais ?? string.Empty,
                Estadio               = j.Estadio,
                Cidade                = j.Cidade,
                GrupoLetra            = j.Grupo?.Letra ?? string.Empty
            })
            .ToList();
    }

    public async Task<List<RankingItemDto>> GetTopRankingAsync(int top = 10)
    {
        return await db.RankingFifa
            .OrderBy(r => r.Posicao)
            .Take(top)
            .Select(r => new RankingItemDto
            {
                Posicao      = r.Posicao,
                NomeSelecao  = r.Selecao.Nome,
                Pontuacao    = r.Pontuacao
            })
            .ToListAsync();
    }
}
