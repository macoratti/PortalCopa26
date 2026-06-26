namespace PortalCopa26.Services;

public class EstatisticasDto
{
    public int TotalSelecoes { get; set; }
    public int TotalGrupos { get; set; }
    public int TotalJogos { get; set; }
    public int TotalEstadios { get; set; }
}

public class JogoResumoDto
{
    public DateTime DataHora { get; set; }
    public string Hora => DataHora.ToString("HH:mm");
    public string NomeMandante { get; set; } = string.Empty;
    public string CodigoPaisMandante { get; set; } = string.Empty;
    public string NomeVisitante { get; set; } = string.Empty;
    public string CodigoPaisVisitante { get; set; } = string.Empty;
    public string Estadio { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string GrupoLetra { get; set; } = string.Empty;
}

public class RankingItemDto
{
    public int Posicao { get; set; }
    public string NomeSelecao { get; set; } = string.Empty;
    public decimal Pontuacao { get; set; }
}
