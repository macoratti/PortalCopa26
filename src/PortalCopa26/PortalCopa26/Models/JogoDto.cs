namespace PortalCopa26.Models;

public class JogoDto
{
    public int Id { get; set; }
    public DateTime DataHora { get; set; }
    public string Hora => DataHora.ToString("HH:mm");
    public string NomeGrupo { get; set; } = string.Empty;
    public string LetraGrupo { get; set; } = string.Empty;
    public string NomeMandante { get; set; } = string.Empty;
    public string CodigoPaisMandante { get; set; } = string.Empty;
    public string NomeVisitante { get; set; } = string.Empty;
    public string CodigoPaisVisitante { get; set; } = string.Empty;
    public string Estadio { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public int? GolsMandante { get; set; }
    public int? GolsVisitante { get; set; }
}
