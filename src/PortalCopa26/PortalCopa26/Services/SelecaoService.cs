using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;

namespace PortalCopa26.Services;

public class SelecaoService(AppDbContext db)
{
    public async Task<List<SelecaoListaDto>> GetSelecoesAsync(string? busca, string? letraGrupo)
    {
        var query = db.Selecoes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(letraGrupo))
            query = query.Where(s => s.Grupo.Letra == letraGrupo);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var buscaLower = busca.ToLower();
            query = query.Where(s => s.Nome.ToLower().Contains(buscaLower) || s.CodigoPais.ToLower().Contains(buscaLower));
        }

        return await query
            .OrderBy(s => s.Nome)
            .Select(s => new SelecaoListaDto
            {
                Id = s.Id,
                Nome = s.Nome,
                CodigoPais = s.CodigoPais,
                Letra = s.Grupo.Letra
            })
            .ToListAsync();
    }

    public async Task<SelecaoDetalheDto?> GetDetalheAsync(int selecaoId)
    {
        return await db.Selecoes
            .Where(s => s.Id == selecaoId)
            .Select(s => new SelecaoDetalheDto
            {
                Id = s.Id,
                Nome = s.Nome,
                CodigoPais = s.CodigoPais,
                Letra = s.Grupo.Letra,
                Tecnico = s.Tecnico,
                PosicaoRankingFifa = s.RankingFifa != null ? s.RankingFifa.Posicao : (int?)null,
                Jogadores = s.Jogadores
                    .OrderBy(j => j.Nome)
                    .Select(j => new JogadorDto
                    {
                        Nome = j.Nome,
                        Posicao = j.Posicao,
                        Idade = j.Idade,
                        GolsSelecao = j.GolsSelecao
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }
}
