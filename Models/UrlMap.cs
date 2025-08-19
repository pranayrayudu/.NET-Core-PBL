namespace UrlShortenerNotion.Models
{
    public class UrlMap
    {
        public int Id { get; set; }
        public string ShortId { get; set; } = "";
        public string OriginalUrl { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int Clicks { get; set; }

    }
}
