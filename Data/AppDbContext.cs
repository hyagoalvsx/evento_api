using eventos_api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace eventos_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Local> Locais { get; set; }
        public DbSet<Artista> Artistas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Ingresso> Ingressos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
                d => d.ToDateTime(TimeOnly.MinValue),
                dt => DateOnly.FromDateTime(dt)
            );

            var timeOnlyConverter = new ValueConverter<TimeOnly, TimeSpan>(
                t => t.ToTimeSpan(),
                ts => TimeOnly.FromTimeSpan(ts)
            );

            modelBuilder.Entity<Evento>()
                .Property(e => e.Data)
                .HasConversion(dateOnlyConverter);

            modelBuilder.Entity<Evento>()
                .Property(e => e.Horario)
                .HasConversion(timeOnlyConverter);

            // Relacionamento N:N entre Evento e Artista (Tabela: Evento_Artista)
            modelBuilder.Entity<Evento>()
                .HasMany(e => e.Artistas)
                .WithMany(a => a.Eventos)
                .UsingEntity<Dictionary<string, object>>(
                    "Evento_Artista",
                    j =>
                    {
                        j.ToTable("Evento_Artista");
                        j.Property<int>("id_evento");
                        j.Property<int>("id_artista");
                        j.HasKey("id_evento", "id_artista");
                        j.HasOne<Evento>()
                            .WithMany()
                            .HasForeignKey("id_evento")
                            .OnDelete(DeleteBehavior.Cascade);
                        j.HasOne<Artista>()
                            .WithMany()
                            .HasForeignKey("id_artista")
                            .OnDelete(DeleteBehavior.Cascade);
                    }
                );

            // Relacionamento N:N entre Evento e Cliente (Tabela: Participacao_Cliente_Evento)
            modelBuilder.Entity<Evento>()
                .HasMany(e => e.ClientesParticipantes)
                .WithMany(c => c.EventosParticipantes)
                .UsingEntity<Dictionary<string, object>>(
                    "Participacao_Cliente_Evento",
                    j =>
                    {
                        j.ToTable("Participacao_Cliente_Evento");
                        j.Property<int>("id_evento");
                        j.Property<int>("id_cliente");
                        j.HasKey("id_evento", "id_cliente");
                        j.HasOne<Evento>()
                            .WithMany()
                            .HasForeignKey("id_evento")
                            .OnDelete(DeleteBehavior.Cascade);
                        j.HasOne<Cliente>()
                            .WithMany()
                            .HasForeignKey("id_cliente")
                            .OnDelete(DeleteBehavior.Cascade);
                    }
                );
        }
    }
}