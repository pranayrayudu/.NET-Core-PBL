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

        public CreateShortUrlResponse CreateShortUrl(string originalUrl, string baseUrl)
        {
            if (!Uri.TryCreate(originalUrl, UriKind.Absolute, out _))
                throw new ArgumentException("Invalid URL.");
            // for now we validate like this but there is a better way using Model Validation (do research yourself)

            string shortId;
            do { shortId = ShortIdGenerator.New(); }
            while (_repo.GetByShortId(shortId) is not null); // checking whether shortId collides or not.

            var map = new UrlMap { ShortId = shortId, OriginalUrl = originalUrl, CreatedAt = DateTime.UtcNow };
            _repo.Add(map);

            return new CreateShortUrlResponse { ShortId = shortId, ShortUrl = $"{baseUrl.TrimEnd('/')}/{shortId}" };
        }

        public UrlMap? Resolve(string shortId) => _repo.GetByShortId(shortId);
        public IEnumerable<UrlMap> List() => _repo.GetAll();
        public bool Delete(string shortId) => _repo.Delete(shortId);
    }
}
