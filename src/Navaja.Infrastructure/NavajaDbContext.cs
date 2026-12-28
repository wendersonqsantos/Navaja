using Microsoft.EntityFrameworkCore;
using Navaja.Domain;

namespace Navaja.Infrastructure;

public class NavajaDbContext(DbContextOptions<NavajaDbContext> options) : DbContext(options)
{
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<Barbeiro> Barbeiros => Set<Barbeiro>();
    public DbSet<BarbeiroServico> BarbeiroServicos => Set<BarbeiroServico>();
    public DbSet<HorarioTrabalho> HorariosTrabalho => Set<HorarioTrabalho>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<CodigoVerificacao> CodigosVerificacao
    => Set<CodigoVerificacao>();
    public DbSet<Barbearia> Barbearias => Set<Barbearia>();
    public DbSet<Vinculo> Vinculos => Set<Vinculo>();
    public DbSet<HistoricoVinculo> HistoricosVinculos => Set<HistoricoVinculo>();
    public DbSet<BloqueioHorario> BloqueiosHorario => Set<BloqueioHorario>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Barbeiro>(e =>
        {
            e.Property(x => x.Nome).HasMaxLength(100).IsRequired();

            e.HasOne(x => x.Barbearia)
                .WithMany(x => x.Barbeiros)
                .HasForeignKey(x => x.BarbeariaId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Servico>(e =>
        {
            e.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            e.Property(x => x.Preco).HasPrecision(10, 2);

            e.HasOne(x => x.Barbearia)
                .WithMany(x => x.Servicos)
                .HasForeignKey(x => x.BarbeariaId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<BarbeiroServico>(e =>
        {
            e.HasKey(x => new { x.BarbeiroId, x.ServicoId });
        });
        b.Entity<HorarioTrabalho>(e =>
        {
            e.HasKey(x => x.Id);

            e.HasOne(x => x.Barbeiro)
                .WithMany(x => x.Horarios)
                .HasForeignKey(x => x.BarbeiroId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.Property(x => x.DiaSemana)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.Inicio).IsRequired();
            e.Property(x => x.Fim).IsRequired();

            e.HasIndex(x => new { x.BarbeiroId, x.DiaSemana });
        });
        b.Entity<Vinculo>(e =>
        {
            e.HasKey(x => x.Id);

            e.HasOne(x => x.Cliente)
                .WithMany()
                .HasForeignKey(x => x.ClienteId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Barbearia)
                .WithMany()
                .HasForeignKey(x => x.BarbeariaId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.ClienteId, x.BarbeariaId })
                .IsUnique();

            e.Property(x => x.DataVinculo).IsRequired();
        });
        b.Entity<HistoricoVinculo>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.TipoEvento)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.DataEvento).IsRequired();

            e.Property(x => x.Motivo)
                .HasMaxLength(500);

            e.HasOne(x => x.Vinculo)
                .WithMany(x => x.Historicos)
                .HasForeignKey(x => x.VinculoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.VinculoId, x.DataEvento });
        });

        b.Entity<Cliente>(e =>
        {
            e.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            e.Property(x => x.Telefone).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Telefone);
        });

        b.Entity<Agendamento>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.ValorTotal)
                .HasPrecision(10, 2)
                .IsRequired();

            e.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.Inicio).IsRequired();
            e.Property(x => x.Fim).IsRequired();
            e.Property(x => x.CriadoEm).IsRequired();

            e.HasOne(x => x.Vinculo)
                .WithMany()
                .HasForeignKey(x => x.VinculoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Barbeiro)
                .WithMany()
                .HasForeignKey(x => x.BarbeiroId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Servico)
                .WithMany()
                .HasForeignKey(x => x.ServicoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.BarbeiroId, x.Inicio });

            e.HasIndex(x => new { x.VinculoId, x.Inicio });
        });

        b.Entity<Pagamento>(e =>
        {
            e.Property(x => x.Valor).HasPrecision(10, 2);
            e.Property(x => x.Tipo).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Metodo).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.MercadoPagoId);
        });
        b.Entity<CodigoVerificacao>(e =>
        {
            e.Property(x => x.Telefone)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.CodigoHash)
                .HasMaxLength(512)
                .IsRequired();

            e.Property(x => x.Canal)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.CriadoEm).IsRequired();
            e.Property(x => x.ExpiraEm).IsRequired();

            e.HasOne(x => x.Cliente)
                .WithMany()
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.ClienteId, x.CriadoEm });

            e.HasIndex(x => x.Telefone);
        });
        b.Entity<BloqueioHorario>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Inicio).IsRequired();
            e.Property(x => x.Fim).IsRequired();

            e.Property(x => x.Motivo)
                .HasMaxLength(200)
                .IsRequired();

            e.Property(x => x.CriadoEm).IsRequired();

            e.HasOne(x => x.Barbearia)
                .WithMany()
                .HasForeignKey(x => x.BarbeariaId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Barbeiro)
                .WithMany()
                .HasForeignKey(x => x.BarbeiroId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.BarbeariaId, x.Inicio });

            e.HasIndex(x => new { x.BarbeiroId, x.Inicio });
        });
    }
}