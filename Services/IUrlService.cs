using UrlShortenerNotion.DTOs;
using UrlShortenerNotion.Models;

namespace UrlShortenerNotion.Services
{
    public interface IUrlService
    {
        CreateShortUrlResponse CreateShortUrl(string originalUrl, string baseUrl);
        UrlMap? Resolve(string shortId);
        IEnumerable<UrlMap> List();
        bool Delete(string shortId);
    }
}
