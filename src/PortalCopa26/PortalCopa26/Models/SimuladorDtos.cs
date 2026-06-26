namespace PortalCopa26.Models;

public enum StatusClassificacao { Avanca, Wildcard, Eliminado }

public class GrupoSimuladorDto
{
    public int Id { get; set; }
    public string Letra { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public List<SelecaoSimuladorDto> Selecoes { get; set; } = [];
}

public class SelecaoSimuladorDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodigoPais { get; set; } = string.Empty;
    public int? PosicaoRankingFifa { get; set; }
}

public class SimuladorJogoDto
{
    public int JogoId { get; set; }
    public DateTime DataHora { get; set; }
    public string NomeMandante { get; set; } = string.Empty;
    public string CodigoPaisMandante { get; set; } = string.Empty;
    public string NomeVisitante { get; set; } = string.Empty;
    public string CodigoPaisVisitante { get; set; } = string.Empty;
    public int? GolsMandante { get; set; }
    public int? GolsVisitante { get; set; }
}

public class ClassificacaoItemDto
{
    public int Posicao { get; set; }
    public string CodigoPais { get; set; } = string.Empty;
    public string NomePais { get; set; } = string.Empty;
    public int Jogos { get; set; }
    public int Vitorias { get; set; }
    public int Empates { get; set; }
    public int Derrotas { get; set; }
    public int GolsPro { get; set; }
    public int GolsContra { get; set; }
    public int SaldoGols => GolsPro - GolsContra;
    public int Pontos { get; set; }
    public StatusClassificacao Classificacao { get; set; }
}
