using Microsoft.EntityFrameworkCore;
using Task19.Models;

namespace Task19.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Client> Clients { get; set; }
    }
}
