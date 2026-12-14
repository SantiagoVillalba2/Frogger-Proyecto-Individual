using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frogger.BaseDeDatos
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Jugador> jugadores => Set<Jugador>();
        public DbSet<Partida> partida => Set<Partida>();
        public DbSet<Estadistica> estadisticas => Set<Estadistica>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=localhost;Port=3306;Database=frogger_db;Uid=root;pwd=;";
            var serverVersion = ServerVersion.AutoDetect(connectionString);
            optionsBuilder.UseMySql(connectionString, serverVersion);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // define las pk para cada tabla
            modelBuilder.Entity<Jugador>().HasKey(j => j.id_j);
            modelBuilder.Entity<Partida>().HasKey(p => p.id_partida);
            modelBuilder.Entity<Estadistica>().HasKey(e => e.id_estadistica);
        }
    }
}
