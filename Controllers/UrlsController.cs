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
        public async Task<ActionResult<CreateShortUrlResponse>> Create([FromBody] CreateShortUrlRequest req)
        {
            //if (string.IsNullOrWhiteSpace(req.Url))
            //    return BadRequest("Url is required.");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(value => value.Errors).Select(err => err.ErrorMessage).ToList();
                return BadRequest(new { errors });
            }

            try
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var res = await _service.CreateShortUrlAsync(req.Url, baseUrl);
                return Created(res.ShortUrl, res);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> List()
        {
            var items = await _service.ListAsync(); // await first
            var result = items.Select(m => new
            {
                m.ShortId,
                m.OriginalUrl,
                m.CreatedAt,
                m.Clicks
            });
            return Ok(result);
        }

        [HttpDelete("{shortId}")]
        public async Task<IActionResult> Delete(string shortId)
        {
            var ok = await _service.DeleteAsync(shortId);
            return ok ? NoContent() : NotFound();
        }
    }
}
