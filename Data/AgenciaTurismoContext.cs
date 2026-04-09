using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data;

public class AgenciaTurismoContext : DbContext
{
    public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options)
        : base(options) { }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<PaisDestino> PaisesDestino { get; set; }
    public DbSet<CidadeDestino> CidadesDestino { get; set; }
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<PacoteTuristico>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<Reserva>().HasQueryFilter(r => !r.IsDeleted);

        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(p => p.Destinos)
            .WithMany(c => c.Pacotes);

        modelBuilder.Entity<CidadeDestino>()
            .HasOne(c => c.PaisDestino)
            .WithMany(p => p.Cidades)
            .HasForeignKey(c => c.PaisDestinoId);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId);


        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico)
            .WithMany(p => p.Reservas)
            .HasForeignKey(r => r.PacoteTuristicoId);

        modelBuilder.Entity<PacoteTuristico>()
            .Property(p => p.Preco)
            .HasColumnType("decimal(18,2)");
    }
}