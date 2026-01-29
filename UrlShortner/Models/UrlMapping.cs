using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace UrlShortner.Models
{
    public class UrlMapping
    {
        public int Id { get; set; }
        public string LongUrl { get; set; } = string.Empty;
        public string ShortUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
