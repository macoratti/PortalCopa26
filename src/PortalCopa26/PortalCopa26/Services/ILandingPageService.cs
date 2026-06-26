namespace PortalCopa26.Services;

public interface ILandingPageService
{
    Task<EstatisticasDto> GetEstatisticasAsync();
    Task<List<JogoResumoDto>> GetProximosJogosAsync(int maxDias = 2);
    Task<List<RankingItemDto>> GetTopRankingAsync(int top = 10);
}
