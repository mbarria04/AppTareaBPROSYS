
using api.Data.Modelos;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Tarea> Tareas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de la entidad Tarea
            modelBuilder.Entity<Tarea>(entity =>
            {
                entity.ToTable("Tareas"); // Nombre de la tabla

                entity.HasKey(e => e.Id); // Clave primaria

                entity.Property(e => e.Id)
                      .HasColumnName("id")
                      .ValueGeneratedOnAdd(); // Identity/autoincrement

                entity.Property(e => e.NombreTareas)
                      .HasColumnName("NombreTareas")
                      .HasMaxLength(70)
                      .IsUnicode(false);

                entity.Property(e => e.EstatusTarea)
                      .HasColumnName("EstatusTarea");

                entity.Property(e => e.FechaCreacion)
                      .HasColumnName("FechaCreacion")
                      .HasColumnType("datetime");

                entity.Property(e => e.FechaActualizacion)
                      .HasColumnName("FechaActualizacion")
                      .HasColumnType("datetime");
            });
        }
    }
}