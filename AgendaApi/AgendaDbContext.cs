using Microsoft.EntityFrameworkCore;
using AgendaApi.Models;
namespace AgendaApi.Data
{
    public class AgendaDbContext : DbContext
    {
        public DbSet<Contato> Contatos => Set<Contato>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Agenda.db");
        }
    }
}