using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;

namespace PortalCopa26.Services;

public class JogosService(AppDbContext db)
{
    public async Task<List<JogoDto>> GetJogosAsync()
    {
        return await db.Jogos
            .Where(j => j.Fase == "Grupos")
            .OrderBy(j => j.DataHora)
            .Select(j => new JogoDto
            {
                Id                  = j.Id,
                DataHora            = j.DataHora,
                NomeGrupo           = j.Grupo != null ? j.Grupo.Nome      : string.Empty,
                LetraGrupo          = j.Grupo != null ? j.Grupo.Letra     : string.Empty,
                NomeMandante        = j.SelecaoMandante  != null ? j.SelecaoMandante.Nome       : string.Empty,
                CodigoPaisMandante  = j.SelecaoMandante  != null ? j.SelecaoMandante.CodigoPais : string.Empty,
                NomeVisitante       = j.SelecaoVisitante != null ? j.SelecaoVisitante.Nome       : string.Empty,
                CodigoPaisVisitante = j.SelecaoVisitante != null ? j.SelecaoVisitante.CodigoPais : string.Empty,
                Estadio             = j.Estadio,
                Cidade              = j.Cidade,
                GolsMandante        = j.GolsMandante,
                GolsVisitante       = j.GolsVisitante
            })
            .ToListAsync();
    }
}
