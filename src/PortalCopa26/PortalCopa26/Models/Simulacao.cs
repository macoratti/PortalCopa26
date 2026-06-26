namespace PortalCopa26.Models;

public class Simulacao
{
    public int Id { get; set; }
    public string? Nome { get; set; }
    public bool IsAtual { get; set; } = false;
    public DateTime DataCriacao { get; set; }
    public string? Descricao { get; set; }

    public ICollection<SimulacaoJogo> SimulacaoJogos { get; set; } = [];
}
