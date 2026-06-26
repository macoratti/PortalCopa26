using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;

namespace PortalCopa26.Services;

public class RankingService(AppDbContext db) : IRankingService
{
    public async Task<List<RankingDto>> GetRankingAsync()
    {
        return await db.RankingFifa
            .Include(r => r.Selecao)
            .ThenInclude(s => s.Grupo)
            .Where(r => r.Selecao != null && r.Selecao.Grupo != null)
            .OrderBy(r => r.Posicao)
            .Select(r => new RankingDto(
                r.Posicao,
                r.Selecao.Nome,
                r.Selecao.CodigoPais,
                r.Selecao.FlagUrl,
                r.Pontuacao,
                r.Selecao.Grupo.Letra
            ))
            .ToListAsync();
    }
}
