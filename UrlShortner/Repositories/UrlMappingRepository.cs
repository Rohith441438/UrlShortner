using Microsoft.Identity.Client;
using System.Threading.Tasks;
using UrlShortner.Context;
using UrlShortner.Models;

namespace UrlShortner.Repositories
{
    public class UrlMappingRepository : IUrlMappingRepository
    {
        public readonly AppDbContext _context;
        public UrlMappingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UrlMapping> Create(string longUrl)
        {
            var urlMapping = new UrlMapping();
            urlMapping.LongUrl = longUrl;

            _context.UrlMappings.Add(urlMapping);
            await _context.SaveChangesAsync();

            urlMapping.ShortUrl = EncodeBase62(urlMapping.Id);

            await _context.SaveChangesAsync();

            return urlMapping;
        }

        public UrlMapping Get(string code)
        {
            var mapping = _context.UrlMappings
                .FirstOrDefault(um => um.ShortUrl == code);
            return mapping;
        }

        private static string EncodeBase62(int value)
        {
            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            if (value == 0) return chars[0].ToString();
            var result = string.Empty;
            while (value > 0)
            {
                result = chars[value % 62] + result;
                value /= 62;
            }
            return result;
        }
    }
}
