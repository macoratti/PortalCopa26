namespace PortalCopa26.Models;

public record RankingDto(
    int Posicao,
    string Nome,
    string CodigoPais,
    string FlagUrl,
    decimal Pontuacao,
    string GrupoLetra
);
