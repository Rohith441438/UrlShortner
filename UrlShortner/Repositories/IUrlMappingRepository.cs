using UrlShortner.Models;

namespace UrlShortner.Repositories
{
    public interface IUrlMappingRepository
    {
        Task<UrlMapping> Create(string longUrl);

        UrlMapping Get(string code);
    }
}