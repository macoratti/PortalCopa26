namespace PortalCopa26.Models;

public class Jogo
{
    public int Id { get; set; }
    public DateTime DataHora { get; set; }
    public int? GrupoId { get; set; }
    public int? SelecaoMandanteId { get; set; }
    public int? SelecaoVisitanteId { get; set; }
    public string Estadio { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Fase { get; set; } = string.Empty;
    public int? EstadioSedeId { get; set; }
    public int? GolsMandante { get; set; }
    public int? GolsVisitante { get; set; }

    // Fases eliminatórias
    public int? JogoOrigemMandanteId { get; set; }
    public int? JogoOrigemVisitanteId { get; set; }
    public int? VencedorId { get; set; }
    public int? NumeroNaFase { get; set; }
    public int? GolsMandanteProrrogacao { get; set; }
    public int? GolsVisitanteProrrogacao { get; set; }
    public int? GolsMandantePenaltis { get; set; }
    public int? GolsVisitantePenaltis { get; set; }

    public Grupo? Grupo { get; set; }
    public Selecao? SelecaoMandante { get; set; }
    public Selecao? SelecaoVisitante { get; set; }
    public EstadioSede? EstadioSede { get; set; }
    public Jogo? JogoOrigemMandante { get; set; }
    public Jogo? JogoOrigemVisitante { get; set; }
    public Selecao? Vencedor { get; set; }
    public ICollection<SimulacaoJogo> SimulacaoJogos { get; set; } = [];
}
