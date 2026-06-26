namespace PortalCopa26.Models;

public class RankingFifa
{
    public int Id { get; set; }
    public int Posicao { get; set; }
    public int SelecaoId { get; set; }
    public decimal Pontuacao { get; set; }
    public int Variacao { get; set; }

    public Selecao Selecao { get; set; } = null!;
}
