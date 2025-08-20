using UrlShortenerNotion.Models;

namespace UrlShortenerNotion.Repositories
{
    public interface IUrlRepository
    {
        Task<UrlMap?> GetByShortIdAsync(string shortId);
        Task<UrlMap> AddAsync(UrlMap urlMap);
        Task<IEnumerable<UrlMap>> GetAllAsync();
        Task<bool> DeleteAsync(string shortId);
        Task<int> IncrementClicksAsync(string shortId);

    }
}
