namespace PortalCopa26.Models;

public class JogoEliminatorioDto
{
    public int JogoId { get; set; }
    public string Fase { get; set; } = string.Empty;
    public int? NumeroNaFase { get; set; }
    public int? MandanteId { get; set; }
    public string? MandanteNome { get; set; }
    public string? MandanteCodigoPais { get; set; }
    public int? VisitanteId { get; set; }
    public string? VisitanteNome { get; set; }
    public string? VisitanteCodigoPais { get; set; }
    public string MandantePlaceholder { get; set; } = string.Empty;
    public string VisitantePlaceholder { get; set; } = string.Empty;
    public string Estadio { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public DateTime DataHora { get; set; }
    public int? GolsMandante { get; set; }
    public int? GolsVisitante { get; set; }
    public int? GolsMandanteProrrogacao { get; set; }
    public int? GolsVisitanteProrrogacao { get; set; }
    public int? GolsMandantePenaltis { get; set; }
    public int? GolsVisitantePenaltis { get; set; }
    public string? VencedorNome { get; set; }
    public string? VencedorCodigoPais { get; set; }

    public bool MandanteDefinido => MandanteNome != null;
    public bool VisitanteDefinido => VisitanteNome != null;
    public bool TemResultado => GolsMandante.HasValue && GolsVisitante.HasValue;
    public string Hora => DataHora.ToString("HH:mm");
}
