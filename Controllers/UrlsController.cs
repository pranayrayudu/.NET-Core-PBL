using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortenerNotion.DTOs;
using UrlShortenerNotion.Services;

namespace UrlShortenerNotion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlsController : ControllerBase
    {
        private readonly IUrlService _service;
        public UrlsController(IUrlService service) => _service = service;

        [HttpPost]
        public ActionResult<CreateShortUrlResponse> Create([FromBody] CreateShortUrlRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Url)) return BadRequest("Url is required.");
            try
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var res = _service.CreateShortUrl(req.Url, baseUrl);
                return Created(res.ShortUrl, res);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpGet]
        public ActionResult<IEnumerable<object>> List()
            => Ok(_service.List().Select(m => new { m.ShortId, m.OriginalUrl, m.CreatedAt, m.Clicks }));

        [HttpDelete("{shortId}")]
        public IActionResult Delete(string shortId)
            => _service.Delete(shortId) ? NoContent() : NotFound();
    }
}
