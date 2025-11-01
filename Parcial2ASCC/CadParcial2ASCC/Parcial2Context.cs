using CadParcial2ASCC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadParcial2ASCC
{
    public class Parcial2Context : DbContext
    {
        // Constructor que se usara para conecta la bd
        public Parcial2Context(DbContextOptions<Parcial2Context> options) : base(options)
        {
        }

        // Tablas de la BD
        public DbSet<Canal> Canales { get; set; }
        public DbSet<Programa> Programas { get; set; }

        // Configuración de las tablas
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tabla Canal
            modelBuilder.Entity<Canal>(entity =>
            {
                entity.ToTable("Canal");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Frecuencia).HasMaxLength(20);
                entity.Property(e => e.Estado);
            });

            // Tabla Programa
            modelBuilder.Entity<Programa>(entity =>
            {
                entity.ToTable("Programa");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Descripcion).HasMaxLength(250);
                entity.Property(e => e.Duracion);
                entity.Property(e => e.Productor).HasMaxLength(100);
                entity.Property(e => e.FechaEstreno).HasColumnType("date");
                entity.Property(e => e.Estado);

                // Relación con Canal
                entity.HasOne(p => p.Canal)
                      .WithMany()
                      .HasForeignKey(p => p.IdCanal)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_Programa_Canal");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}

