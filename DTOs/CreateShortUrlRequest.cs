using System.ComponentModel.DataAnnotations;

namespace UrlShortenerNotion.DTOs
{
    public class CreateShortUrlRequest
    {
        [Url]
        [Required]
        public string Url { get; set; } = ""; 

    }
}
