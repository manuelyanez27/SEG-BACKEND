using Microsoft.EntityFrameworkCore;
using SEG_BACKEND.Models;

namespace SEG_BACKEND
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar que el Id no sea autoincremental
            modelBuilder.Entity<Empleado>()
                .Property(e => e.Id)
                .ValueGeneratedNever();

            base.OnModelCreating(modelBuilder);
        }
    }
}
