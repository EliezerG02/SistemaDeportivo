using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SistemaDeportivo.Models;

namespace SistemaDeportivo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public ApplicationDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Si la app corre normal, esto ya viene configurado desde Program.cs
            if (!optionsBuilder.IsConfigured)
            {
                // Levantamos el appsettings.json de forma dinámica SOLO para las migraciones
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseNpgsql(connectionString);
            }
        }

        // DbSets
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Actividad> Actividades { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Reporte> Reportes { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Relación Usuario -> Actividad (Como Entrenador)
            modelBuilder.Entity<Actividad>()
                .HasOne(a => a.Entrenador)
                .WithMany(u => u.ActividadesComoEntrenador)
                .HasForeignKey(a => a.IdEntrenador)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Relación Usuario -> Reserva (Cliente que reserva)
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Usuario)
                .WithMany(u => u.Reservas)
                .HasForeignKey(r => r.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Relación Actividad -> Reserva
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Actividad)
                .WithMany(a => a.Reservas)
                .HasForeignKey(r => r.IdActividad)
                .OnDelete(DeleteBehavior.Cascade);

            // 4. Relación Usuario -> Reporte (Admin que genera el reporte)
            modelBuilder.Entity<Reporte>()
                .HasOne(r => r.Admin)
                .WithMany(u => u.ReportesGenerados)
                .HasForeignKey(r => r.IdAdmin)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. Relación Usuario -> Notificacion
            modelBuilder.Entity<Notificacion>()
                .HasOne(n => n.Usuario)
                .WithMany(u => u.Notificaciones)
                .HasForeignKey(n => n.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}