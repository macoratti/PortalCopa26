namespace PortalCopa26.Models;

public class EstadioSede
{
    public int Id { get; set; }
    public string Cidade { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int Capacidade { get; set; }

    public ICollection<Jogo> Jogos { get; set; } = [];
}
