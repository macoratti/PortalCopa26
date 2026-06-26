using PortalCopa26.Models;

namespace PortalCopa26.Services;

public static class ClassificacaoCalculator
{
    public static List<ClassificacaoItemDto> Calcular(
        List<SimuladorJogoDto> jogos,
        List<SelecaoSimuladorDto> selecoes)
    {
        var stats = ComputeStats(jogos, selecoes);
        var sorted = SortWithConfronto(stats, jogos);

        return sorted.Select((s, i) => new ClassificacaoItemDto
        {
            Posicao       = i + 1,
            CodigoPais    = s.CodigoPais,
            NomePais      = s.Nome,
            Jogos         = s.Jogos,
            Vitorias      = s.Vitorias,
            Empates       = s.Empates,
            Derrotas      = s.Derrotas,
            GolsPro       = s.GolsPro,
            GolsContra    = s.GolsContra,
            Pontos        = s.Pontos,
            Classificacao = i < 2  ? StatusClassificacao.Avanca
                          : i == 2 ? StatusClassificacao.Wildcard
                                   : StatusClassificacao.Eliminado
        }).ToList();
    }

    private static List<TeamStats> ComputeStats(List<SimuladorJogoDto> jogos, List<SelecaoSimuladorDto> selecoes)
    {
        var stats = selecoes.ToDictionary(s => s.CodigoPais, s => new TeamStats
        {
            CodigoPais         = s.CodigoPais,
            Nome               = s.Nome,
            PosicaoRankingFifa = s.PosicaoRankingFifa
        });

        foreach (var jogo in jogos)
        {
            if (jogo.GolsMandante is null || jogo.GolsVisitante is null) continue;
            if (!stats.TryGetValue(jogo.CodigoPaisMandante, out var m)) continue;
            if (!stats.TryGetValue(jogo.CodigoPaisVisitante, out var v)) continue;

            int gm = jogo.GolsMandante.Value;
            int gv = jogo.GolsVisitante.Value;

            m.Jogos++; v.Jogos++;
            m.GolsPro += gm; m.GolsContra += gv;
            v.GolsPro += gv; v.GolsContra += gm;

            if (gm > gv)      { m.Vitorias++; m.Pontos += 3; v.Derrotas++; }
            else if (gm < gv) { v.Vitorias++; v.Pontos += 3; m.Derrotas++; }
            else              { m.Empates++; m.Pontos++; v.Empates++; v.Pontos++; }
        }

        return [.. stats.Values];
    }

    // Groups teams by points, then applies head-to-head tiebreakers within each tied subgroup.
    private static List<TeamStats> SortWithConfronto(List<TeamStats> stats, List<SimuladorJogoDto> todosJogos)
    {
        var byPoints = stats.OrderByDescending(s => s.Pontos).ToList();
        var result   = new List<TeamStats>();
        int i        = 0;

        while (i < byPoints.Count)
        {
            int pts  = byPoints[i].Pontos;
            var tied = new List<TeamStats>();
            while (i < byPoints.Count && byPoints[i].Pontos == pts)
                tied.Add(byPoints[i++]);

            if (tied.Count == 1)
                result.Add(tied[0]);
            else
                result.AddRange(SortTiedSubgroup(tied, todosJogos));
        }

        return result;
    }

    // Within a group of teams with equal points, computes head-to-head stats (games only among themselves)
    // and applies: H2H points → H2H GD → H2H GF → overall GD → overall GF → FIFA ranking.
    private static IEnumerable<TeamStats> SortTiedSubgroup(List<TeamStats> tied, List<SimuladorJogoDto> todosJogos)
    {
        var codes = tied.Select(t => t.CodigoPais).ToHashSet();
        var h2h   = tied.ToDictionary(t => t.CodigoPais, _ => new H2HStats());

        foreach (var jogo in todosJogos)
        {
            if (jogo.GolsMandante is null || jogo.GolsVisitante is null) continue;
            if (!codes.Contains(jogo.CodigoPaisMandante))  continue;
            if (!codes.Contains(jogo.CodigoPaisVisitante)) continue;

            int gm = jogo.GolsMandante.Value;
            int gv = jogo.GolsVisitante.Value;

            h2h[jogo.CodigoPaisMandante].GolsPro   += gm;
            h2h[jogo.CodigoPaisMandante].GolsContra += gv;
            h2h[jogo.CodigoPaisVisitante].GolsPro   += gv;
            h2h[jogo.CodigoPaisVisitante].GolsContra += gm;

            if (gm > gv)       h2h[jogo.CodigoPaisMandante].Pontos  += 3;
            else if (gm < gv)  h2h[jogo.CodigoPaisVisitante].Pontos += 3;
            else              { h2h[jogo.CodigoPaisMandante].Pontos++; h2h[jogo.CodigoPaisVisitante].Pontos++; }
        }

        return tied
            .OrderByDescending(t => h2h[t.CodigoPais].Pontos)
            .ThenByDescending(t => h2h[t.CodigoPais].SaldoGols)
            .ThenByDescending(t => h2h[t.CodigoPais].GolsPro)
            .ThenByDescending(t => t.SaldoGols)
            .ThenByDescending(t => t.GolsPro)
            .ThenBy(t => t.PosicaoRankingFifa ?? int.MaxValue);
    }

    private sealed class TeamStats
    {
        public string  CodigoPais         { get; init; } = string.Empty;
        public string  Nome               { get; init; } = string.Empty;
        public int?    PosicaoRankingFifa { get; init; }
        public int Jogos    { get; set; }
        public int Vitorias { get; set; }
        public int Empates  { get; set; }
        public int Derrotas { get; set; }
        public int GolsPro     { get; set; }
        public int GolsContra  { get; set; }
        public int Pontos      { get; set; }
        public int SaldoGols   => GolsPro - GolsContra;
    }

    private sealed class H2HStats
    {
        public int Pontos    { get; set; }
        public int GolsPro   { get; set; }
        public int GolsContra { get; set; }
        public int SaldoGols  => GolsPro - GolsContra;
    }
}
