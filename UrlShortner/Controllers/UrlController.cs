using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortner.Models;
using UrlShortner.Repositories;

namespace UrlShortner.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlController : ControllerBase
    {
        private readonly IUrlMappingRepository _urlMappingRepository;

        public UrlController(IUrlMappingRepository urlMappingRepository)
        {
            _urlMappingRepository = urlMappingRepository;
        }

        [HttpPost("shorten")]
        public async Task<IActionResult> ShortenUrl([FromBody] string longUrl)
        {
            if (Uri.TryCreate(longUrl, UriKind.Absolute, out _))
                return BadRequest("Invalid URL");

            UrlMapping mapping = await _urlMappingRepository.Create(longUrl);

            return CreatedAtAction(nameof(RedirectToUrl), new { code = mapping.ShortUrl }, mapping);
        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> RedirectToUrl(string code)
        {
            var mapping = _urlMappingRepository.Get(code);

            if (mapping is null) return NotFound();

            return RedirectPermanent(mapping.LongUrl);
        }
    }
}
