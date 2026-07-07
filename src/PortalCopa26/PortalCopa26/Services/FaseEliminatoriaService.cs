using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;

namespace PortalCopa26.Services;

public class FaseEliminatoriaService(AppDbContext db)
{
    private static Selecao? CalcularVencedorComParticipantes(Jogo jogo, Selecao? mandante, Selecao? visitante)
    {
        if (jogo.GolsMandante is null || jogo.GolsVisitante is null) return null;

        int gM = jogo.GolsMandante.Value;
        int gV = jogo.GolsVisitante.Value;

        if (gM > gV) return mandante;
        if (gV > gM) return visitante;

        int? prM = jogo.GolsMandanteProrrogacao;
        int? prV = jogo.GolsVisitanteProrrogacao;

        if (prM.HasValue && prV.HasValue)
        {
            if (prM > prV) return mandante;
            if (prV > prM) return visitante;

            int? penM = jogo.GolsMandantePenaltis;
            int? penV = jogo.GolsVisitantePenaltis;

            if (penM.HasValue && penV.HasValue && penM != penV)
                return penM > penV ? mandante : visitante;
        }

        return null;
    }

    public Selecao? CalcularVencedor(Jogo jogo)
    {
        var mandante = jogo.SelecaoMandante ?? jogo.JogoOrigemMandante?.Vencedor;
        var visitante = jogo.SelecaoVisitante ?? jogo.JogoOrigemVisitante?.Vencedor;
        return CalcularVencedorComParticipantes(jogo, mandante, visitante);
    }

    public Selecao? ResolverPerdedor(Jogo jogoOrigem)
    {
        if (jogoOrigem.VencedorId is null) return null;
        var mandante = jogoOrigem.SelecaoMandante ?? jogoOrigem.JogoOrigemMandante?.Vencedor;
        var visitante = jogoOrigem.SelecaoVisitante ?? jogoOrigem.JogoOrigemVisitante?.Vencedor;
        return jogoOrigem.VencedorId == mandante?.Id ? visitante : mandante;
    }

    public (Selecao? Mandante, Selecao? Visitante) ResolverParticipantesTerceiroLugar(Jogo jogoTerceiro)
    {
        var mandante = jogoTerceiro.JogoOrigemMandante is not null
            ? ResolverPerdedor(jogoTerceiro.JogoOrigemMandante)
            : jogoTerceiro.SelecaoMandante;
        var visitante = jogoTerceiro.JogoOrigemVisitante is not null
            ? ResolverPerdedor(jogoTerceiro.JogoOrigemVisitante)
            : jogoTerceiro.SelecaoVisitante;
        return (mandante, visitante);
    }

    public async Task<(bool Success, string? Error)> SalvarResultadoAsync(
        int jogoId,
        int? golsMandante,
        int? golsVisitante,
        int? golsMandanteProrrogacao,
        int? golsVisitanteProrrogacao,
        int? golsMandantePenaltis,
        int? golsVisitantePenaltis)
    {
        if (golsMandante.HasValue && golsVisitante.HasValue)
        {
            bool empatado = golsMandante == golsVisitante;

            if (!empatado && (golsMandanteProrrogacao.HasValue || golsVisitanteProrrogacao.HasValue))
                return (false, "Prorrogação só é válida quando o regulamentar termina empatado.");

            if (!empatado && (golsMandantePenaltis.HasValue || golsVisitantePenaltis.HasValue))
                return (false, "Pênaltis só são válidos quando o regulamentar termina empatado.");

            if (golsMandantePenaltis.HasValue && golsVisitantePenaltis.HasValue
                && golsMandantePenaltis == golsVisitantePenaltis)
                return (false, "Resultado dos pênaltis não pode ser empatado.");
        }

        var jogo = await db.Jogos
            .Include(j => j.SelecaoMandante)
            .Include(j => j.SelecaoVisitante)
            .Include(j => j.JogoOrigemMandante).ThenInclude(jo => jo!.Vencedor)
            .Include(j => j.JogoOrigemVisitante).ThenInclude(jo => jo!.Vencedor)
            .FirstOrDefaultAsync(j => j.Id == jogoId);

        if (jogo is null) return (false, "Jogo não encontrado.");

        jogo.GolsMandante = golsMandante;
        jogo.GolsVisitante = golsVisitante;
        jogo.GolsMandanteProrrogacao = golsMandanteProrrogacao;
        jogo.GolsVisitanteProrrogacao = golsVisitanteProrrogacao;
        jogo.GolsMandantePenaltis = golsMandantePenaltis;
        jogo.GolsVisitantePenaltis = golsVisitantePenaltis;
        jogo.VencedorId = CalcularVencedor(jogo)?.Id;

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> SalvarResultadoTerceiroLugarAsync(
        int jogoId,
        int? mandanteId,
        int? visitanteId,
        int? golsMandante,
        int? golsVisitante,
        int? golsMandanteProrrogacao,
        int? golsVisitanteProrrogacao,
        int? golsMandantePenaltis,
        int? golsVisitantePenaltis)
    {
        if (golsMandante.HasValue && golsVisitante.HasValue)
        {
            bool empatado = golsMandante == golsVisitante;

            if (!empatado && (golsMandanteProrrogacao.HasValue || golsVisitanteProrrogacao.HasValue))
                return (false, "Prorrogação só é válida quando o regulamentar termina empatado.");

            if (!empatado && (golsMandantePenaltis.HasValue || golsVisitantePenaltis.HasValue))
                return (false, "Pênaltis só são válidos quando o regulamentar termina empatado.");

            if (golsMandantePenaltis.HasValue && golsVisitantePenaltis.HasValue
                && golsMandantePenaltis == golsVisitantePenaltis)
                return (false, "Resultado dos pênaltis não pode ser empatado.");
        }

        var jogo = await db.Jogos.FirstOrDefaultAsync(j => j.Id == jogoId);
        if (jogo is null) return (false, "Jogo não encontrado.");

        Selecao? mandante = mandanteId.HasValue ? await db.Selecoes.FindAsync(mandanteId.Value) : null;
        Selecao? visitante = visitanteId.HasValue ? await db.Selecoes.FindAsync(visitanteId.Value) : null;

        jogo.GolsMandante = golsMandante;
        jogo.GolsVisitante = golsVisitante;
        jogo.GolsMandanteProrrogacao = golsMandanteProrrogacao;
        jogo.GolsVisitanteProrrogacao = golsVisitanteProrrogacao;
        jogo.GolsMandantePenaltis = golsMandantePenaltis;
        jogo.GolsVisitantePenaltis = golsVisitantePenaltis;
        jogo.VencedorId = CalcularVencedorComParticipantes(jogo, mandante, visitante)?.Id;

        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(JogoEliminatorioDto? TerceiroLugar, JogoEliminatorioDto? Final)> GetJogosFinaisAsync()
    {
        var jogos = await db.Jogos
            .Where(j => j.Fase == "Terceiro Lugar" || j.Fase == "Final")
            .Include(j => j.SelecaoMandante)
            .Include(j => j.SelecaoVisitante)
            .Include(j => j.Vencedor)
            .Include(j => j.JogoOrigemMandante).ThenInclude(jo => jo!.Vencedor)
            .Include(j => j.JogoOrigemMandante).ThenInclude(jo => jo!.SelecaoMandante)
            .Include(j => j.JogoOrigemMandante).ThenInclude(jo => jo!.SelecaoVisitante)
            .Include(j => j.JogoOrigemMandante).ThenInclude(jo => jo!.JogoOrigemMandante!.Vencedor)
            .Include(j => j.JogoOrigemMandante).ThenInclude(jo => jo!.JogoOrigemVisitante!.Vencedor)
            .Include(j => j.JogoOrigemVisitante).ThenInclude(jo => jo!.Vencedor)
            .Include(j => j.JogoOrigemVisitante).ThenInclude(jo => jo!.SelecaoMandante)
            .Include(j => j.JogoOrigemVisitante).ThenInclude(jo => jo!.SelecaoVisitante)
            .Include(j => j.JogoOrigemVisitante).ThenInclude(jo => jo!.JogoOrigemMandante!.Vencedor)
            .Include(j => j.JogoOrigemVisitante).ThenInclude(jo => jo!.JogoOrigemVisitante!.Vencedor)
            .ToListAsync();

        var terceiro = jogos.FirstOrDefault(j => j.Fase == "Terceiro Lugar");
        var final    = jogos.FirstOrDefault(j => j.Fase == "Final");

        return (
            terceiro is null ? null : ToDtoTerceiroLugar(terceiro),
            final    is null ? null : ToDtoFinal(final));
    }

    public async Task<List<JogoEliminatorioDto>> GetJogosEliminatoriosAsync(string fase)
    {
        var jogos = await db.Jogos
            .Where(j => j.Fase == fase)
            .Include(j => j.SelecaoMandante)
            .Include(j => j.SelecaoVisitante)
            .Include(j => j.Vencedor)
            .Include(j => j.JogoOrigemMandante).ThenInclude(jo => jo!.Vencedor)
            .Include(j => j.JogoOrigemVisitante).ThenInclude(jo => jo!.Vencedor)
            .OrderBy(j => j.DataHora)
            .ToListAsync();

        return jogos.Select(ToDto).ToList();
    }

    private JogoEliminatorioDto ToDtoTerceiroLugar(Jogo j)
    {
        var (mandante, visitante) = ResolverParticipantesTerceiroLugar(j);

        var mandantePlaceholder = mandante is null && j.JogoOrigemMandante is not null
            ? $"Perd. Semifinal {j.JogoOrigemMandante.NumeroNaFase}"
            : string.Empty;

        var visitantePlaceholder = visitante is null && j.JogoOrigemVisitante is not null
            ? $"Perd. Semifinal {j.JogoOrigemVisitante.NumeroNaFase}"
            : string.Empty;

        return new JogoEliminatorioDto
        {
            JogoId                   = j.Id,
            Fase                     = j.Fase,
            NumeroNaFase             = j.NumeroNaFase,
            MandanteId               = mandante?.Id,
            MandanteNome             = mandante?.Nome,
            MandanteCodigoPais       = mandante?.CodigoPais,
            VisitanteId              = visitante?.Id,
            VisitanteNome            = visitante?.Nome,
            VisitanteCodigoPais      = visitante?.CodigoPais,
            MandantePlaceholder      = mandantePlaceholder,
            VisitantePlaceholder     = visitantePlaceholder,
            Estadio                  = j.Estadio,
            Cidade                   = j.Cidade,
            DataHora                 = j.DataHora,
            GolsMandante             = j.GolsMandante,
            GolsVisitante            = j.GolsVisitante,
            GolsMandanteProrrogacao  = j.GolsMandanteProrrogacao,
            GolsVisitanteProrrogacao = j.GolsVisitanteProrrogacao,
            GolsMandantePenaltis     = j.GolsMandantePenaltis,
            GolsVisitantePenaltis    = j.GolsVisitantePenaltis,
            VencedorNome             = j.Vencedor?.Nome,
            VencedorCodigoPais       = j.Vencedor?.CodigoPais,
        };
    }

    private static JogoEliminatorioDto ToDtoFinal(Jogo j)
    {
        var mandante = j.SelecaoMandante ?? j.JogoOrigemMandante?.Vencedor;
        var visitante = j.SelecaoVisitante ?? j.JogoOrigemVisitante?.Vencedor;

        var mandantePlaceholder = mandante is null && j.JogoOrigemMandante is not null
            ? $"Venc. Semifinal {j.JogoOrigemMandante.NumeroNaFase}"
            : string.Empty;

        var visitantePlaceholder = visitante is null && j.JogoOrigemVisitante is not null
            ? $"Venc. Semifinal {j.JogoOrigemVisitante.NumeroNaFase}"
            : string.Empty;

        return new JogoEliminatorioDto
        {
            JogoId                   = j.Id,
            Fase                     = j.Fase,
            NumeroNaFase             = j.NumeroNaFase,
            MandanteNome             = mandante?.Nome,
            MandanteCodigoPais       = mandante?.CodigoPais,
            VisitanteNome            = visitante?.Nome,
            VisitanteCodigoPais      = visitante?.CodigoPais,
            MandantePlaceholder      = mandantePlaceholder,
            VisitantePlaceholder     = visitantePlaceholder,
            Estadio                  = j.Estadio,
            Cidade                   = j.Cidade,
            DataHora                 = j.DataHora,
            GolsMandante             = j.GolsMandante,
            GolsVisitante            = j.GolsVisitante,
            GolsMandanteProrrogacao  = j.GolsMandanteProrrogacao,
            GolsVisitanteProrrogacao = j.GolsVisitanteProrrogacao,
            GolsMandantePenaltis     = j.GolsMandantePenaltis,
            GolsVisitantePenaltis    = j.GolsVisitantePenaltis,
            VencedorNome             = j.Vencedor?.Nome,
            VencedorCodigoPais       = j.Vencedor?.CodigoPais,
        };
    }

    private static JogoEliminatorioDto ToDto(Jogo j)
    {
        var mandante = j.SelecaoMandante ?? j.JogoOrigemMandante?.Vencedor;
        var visitante = j.SelecaoVisitante ?? j.JogoOrigemVisitante?.Vencedor;

        var mandantePlaceholder = mandante is null && j.JogoOrigemMandante is not null
            ? $"Venc. Jogo {j.JogoOrigemMandante.NumeroNaFase} – {j.JogoOrigemMandante.Fase}"
            : string.Empty;

        var visitantePlaceholder = visitante is null && j.JogoOrigemVisitante is not null
            ? $"Venc. Jogo {j.JogoOrigemVisitante.NumeroNaFase} – {j.JogoOrigemVisitante.Fase}"
            : string.Empty;

        return new JogoEliminatorioDto
        {
            JogoId                   = j.Id,
            Fase                     = j.Fase,
            NumeroNaFase             = j.NumeroNaFase,
            MandanteNome             = mandante?.Nome,
            MandanteCodigoPais       = mandante?.CodigoPais,
            VisitanteNome            = visitante?.Nome,
            VisitanteCodigoPais      = visitante?.CodigoPais,
            MandantePlaceholder      = mandantePlaceholder,
            VisitantePlaceholder     = visitantePlaceholder,
            Estadio                  = j.Estadio,
            Cidade                   = j.Cidade,
            DataHora                 = j.DataHora,
            GolsMandante             = j.GolsMandante,
            GolsVisitante            = j.GolsVisitante,
            GolsMandanteProrrogacao  = j.GolsMandanteProrrogacao,
            GolsVisitanteProrrogacao = j.GolsVisitanteProrrogacao,
            GolsMandantePenaltis     = j.GolsMandantePenaltis,
            GolsVisitantePenaltis    = j.GolsVisitantePenaltis,
            VencedorNome             = j.Vencedor?.Nome,
            VencedorCodigoPais       = j.Vencedor?.CodigoPais,
        };
    }
}
