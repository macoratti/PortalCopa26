namespace PortalCopa26.Models;

public class SelecaoListaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodigoPais { get; set; } = string.Empty;
    public string Letra { get; set; } = string.Empty;
}

public class SelecaoDetalheDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodigoPais { get; set; } = string.Empty;
    public string Letra { get; set; } = string.Empty;
    public string? Tecnico { get; set; }
    public int? PosicaoRankingFifa { get; set; }
    public List<JogadorDto> Jogadores { get; set; } = [];
}

public class JogadorDto
{
    public string Nome { get; set; } = string.Empty;
    public string Posicao { get; set; } = string.Empty;
    public int Idade { get; set; }
    public int GolsSelecao { get; set; }
}
