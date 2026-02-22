using _02_razor.Models;
using Microsoft.EntityFrameworkCore;

namespace _02_razor.Data
{
    public class MiContexto : DbContext
    {
        public MiContexto(DbContextOptions <MiContexto> options) : base(options)
        {
            
        }
        public DbSet <Persona> Personas { get; set; }
    }
}
