using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortenerNotion.Services;

namespace UrlShortenerNotion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RedirectController : ControllerBase
    {
        private readonly IUrlService _service;
        public RedirectController(IUrlService service) => _service = service;

        [HttpGet("{shortId}")]
        public async Task<IActionResult> Go(string shortId)
        {
            var map = await _service.ResolveAsync(shortId);
            if (map is null) return NotFound();
            //map.Clicks++; // tiny metric for demo
            return Ok(map);
        }
    }
}
