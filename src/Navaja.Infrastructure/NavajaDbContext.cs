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

    protected override void OnModelCreating(ModelBuilder b)
    {
        
        b.Entity<Servico>(e =>
        {
            e.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            e.Property(x => x.Preco).HasPrecision(10, 2);
        });

        b.Entity<Barbeiro>(e =>
        {
            e.Property(x => x.Nome).HasMaxLength(100).IsRequired();
        });

        b.Entity<BarbeiroServico>(e =>
        {
            e.HasKey(x => new { x.BarbeiroId, x.ServicoId });
        });

        b.Entity<Cliente>(e =>
        {
            e.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            e.Property(x => x.Telefone).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Telefone);
        });

        b.Entity<Agendamento>(e =>
        {
            e.Property(x => x.ValorTotal).HasPrecision(10, 2);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => new { x.BarbeiroId, x.Inicio });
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

    }
}