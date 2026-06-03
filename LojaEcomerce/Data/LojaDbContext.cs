using Microsoft.EntityFrameworkCore;
using LojaEcomerce.Models;

namespace LojaEcomerce.Data
{
    public class LojaDbContext : DbContext
    {
        public LojaDbContext(DbContextOptions<LojaDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
