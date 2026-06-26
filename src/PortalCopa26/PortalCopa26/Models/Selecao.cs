namespace PortalCopa26.Models;

public class Selecao
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodigoPais { get; set; } = string.Empty;
    public string FlagUrl { get; set; } = string.Empty;
    public string Confederacao { get; set; } = string.Empty;
    public int GrupoId { get; set; }
    public string? Tecnico { get; set; }

    public Grupo Grupo { get; set; } = null!;
    public ICollection<Jogador> Jogadores { get; set; } = [];
    public ICollection<Jogo> JogosMandante { get; set; } = [];
    public ICollection<Jogo> JogosVisitante { get; set; } = [];
    public RankingFifa? RankingFifa { get; set; }
}
