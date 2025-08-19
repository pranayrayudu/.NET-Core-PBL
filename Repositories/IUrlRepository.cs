using UrlShortenerNotion.Models;

namespace UrlShortenerNotion.Repositories
{
    public interface IUrlRepository
    {
        UrlMap? GetByShortId(string shortId);
        UrlMap Add(UrlMap urlMap);
        IEnumerable<UrlMap> GetAll();
        bool Delete(string shortId);

    }
}
