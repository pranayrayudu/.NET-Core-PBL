using UrlShortenerNotion.Models;

namespace UrlShortenerNotion.Repositories
{
    public class InMemoryUrlRepository : IUrlRepository
    {
        private readonly List<UrlMap> _store = new();
        private int _nextId = 1;
        private readonly object _gate = new();

        public UrlMap? GetByShortId(string shortId)
        {
            lock (_gate) return _store.FirstOrDefault(x => x.ShortId == shortId);
        }

        public UrlMap Add(UrlMap urlMap)
        {
            lock (_gate)
            {
                urlMap.Id = _nextId++;
                _store.Add(urlMap);
                return urlMap;
            }
        }

        public IEnumerable<UrlMap> GetAll()
        {
            lock (_gate) return _store.ToList();
        }

        public bool Delete(string shortId)
        {
            lock (_gate)
            {
                var item = _store.FirstOrDefault(x => x.ShortId == shortId);
                if (item is null) return false;
                _store.Remove(item);
                return true;
            }
        }
    }
}
