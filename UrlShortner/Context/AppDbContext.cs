using Microsoft.EntityFrameworkCore;
using UrlShortner.Models;

namespace UrlShortner.Context
{
    public class AppDbContext :DbContext
    {
        public DbSet<UrlMapping> UrlMappings { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
    }
}
