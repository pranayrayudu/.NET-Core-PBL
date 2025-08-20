using UrlShortenerNotion.Models;

namespace UrlShortenerNotion.Repositories
{
    public class InMemoryUrlRepository : IUrlRepository
    {
        private readonly List<UrlMap> _store = new();
        private int _nextId = 1;
        private readonly object _gate = new();

        public Task<UrlMap?> GetByShortIdAsync(string shortId)
        {
            lock (_gate)
            {
                var result = _store.FirstOrDefault(x => x.ShortId == shortId);
                return Task.FromResult(result);
            }
        }

        public Task<UrlMap> AddAsync(UrlMap urlMap)
        {
            lock (_gate)
            {
                urlMap.Id = _nextId++;
                _store.Add(urlMap);
                return Task.FromResult(urlMap);
            }
        }

        public Task<IEnumerable<UrlMap>> GetAllAsync()
        {
            lock (_gate)
            {
                return Task.FromResult(_store.ToList().AsEnumerable());
            }
        }

        public Task<bool> DeleteAsync(string shortId)
        {
            lock (_gate)
            {
                var item = _store.FirstOrDefault(x => x.ShortId == shortId);
                if (item is null) return Task.FromResult(false);
                _store.Remove(item);
                return Task.FromResult(true);
            }
        }

        public Task<int> IncrementClicksAsync(string shortId)
        {
            lock (_gate)
            {
                var item = _store.FirstOrDefault(x => x.ShortId == shortId);
                if (item is null) return Task.FromResult(0); // nothing updated
                item.Clicks++;
                return Task.FromResult(1); // one "row" affected
            }
        }
    }
}
