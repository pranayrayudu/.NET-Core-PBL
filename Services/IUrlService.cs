using UrlShortenerNotion.DTOs;
using UrlShortenerNotion.Models;

namespace UrlShortenerNotion.Services
{
    public interface IUrlService
    {
        Task<CreateShortUrlResponse> CreateShortUrlAsync(string originalUrl, string baseUrl);
        Task<UrlMap?> ResolveAsync(string shortId);
        Task<IEnumerable<UrlMap>> ListAsync();
        Task<bool> DeleteAsync(string shortId);
    }
}
