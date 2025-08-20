using UrlShortenerNotion.DTOs;
using UrlShortenerNotion.Models;
using UrlShortenerNotion.Repositories;
using UrlShortenerNotion.Utilities;

namespace UrlShortenerNotion.Services
{
    public class UrlService : IUrlService
    {
        private readonly IUrlRepository _repo;
        public UrlService(IUrlRepository repo)
        {
            _repo = repo;
        }

        public async Task<CreateShortUrlResponse> CreateShortUrlAsync(string originalUrl, string baseUrl)
        {
            //if (!Uri.TryCreate(originalUrl, UriKind.Absolute, out _))
            //    throw new ArgumentException("Invalid URL.");
            // note: in a real project prefer Model Validation instead of manual checks
            string shortId;
            do { shortId = ShortIdGenerator.New(); }
            while (await _repo.GetByShortIdAsync(shortId) is not null); // checking whether shortId collides or not.

            var map = new UrlMap
            {
                ShortId = shortId,
                OriginalUrl = originalUrl,
                CreatedAt = DateTime.UtcNow
            };
            await _repo.AddAsync(map);

            return new CreateShortUrlResponse
            {
                ShortId = shortId,
                ShortUrl = $"{baseUrl.TrimEnd('/')}/{shortId}"
            };
        }

        public async Task<UrlMap?> ResolveAsync(string shortId) {
            var map = await _repo.GetByShortIdAsync(shortId);
            if (map is null) return null;

            // increment click count atomically
            await _repo.IncrementClicksAsync(shortId);

            // reflect increment in returned object too
            map.Clicks++;
            return map;
        }
        public async Task<IEnumerable<UrlMap>> ListAsync() => await _repo.GetAllAsync();
        public async Task<bool> DeleteAsync(string shortId) => await _repo.DeleteAsync(shortId);
    }
}
