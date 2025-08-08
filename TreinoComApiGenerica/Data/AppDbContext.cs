using Microsoft.EntityFrameworkCore;
using TreinoComApiGenerica.Model;
namespace TreinoComApiGenerica.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Menu> Cardapio { get; set; }
        public DbSet<Tarefa> Lista { get; set; }
        public DbSet<User> Cadastro { get; set; }
    }
}
