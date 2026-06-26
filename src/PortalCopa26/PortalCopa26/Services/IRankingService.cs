using PortalCopa26.Models;

namespace PortalCopa26.Services;

public interface IRankingService
{
    Task<List<RankingDto>> GetRankingAsync();
}
