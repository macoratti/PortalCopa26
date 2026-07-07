using Microsoft.EntityFrameworkCore;
using PortalCopa26.Models;

namespace PortalCopa26.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Grupo> Grupos { get; set; }
    public DbSet<Selecao> Selecoes { get; set; }
    public DbSet<Jogador> Jogadores { get; set; }
    public DbSet<Jogo> Jogos { get; set; }
    public DbSet<EstadioSede> EstadioSedes { get; set; }
    public DbSet<RankingFifa> RankingFifa { get; set; }
    public DbSet<Simulacao> Simulacoes { get; set; }
    public DbSet<SimulacaoJogo> SimulacaoJogos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Grupo>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Nome).IsRequired().HasMaxLength(100);
            entity.Property(g => g.Letra).IsRequired().HasMaxLength(2);
            entity.HasMany(g => g.Selecoes)
                  .WithOne(s => s.Grupo)
                  .HasForeignKey(s => s.GrupoId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(g => g.Jogos)
                  .WithOne(j => j.Grupo)
                  .HasForeignKey(j => j.GrupoId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Selecao>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Nome).IsRequired().HasMaxLength(100);
            entity.Property(s => s.CodigoPais).IsRequired().HasMaxLength(3);
            entity.Property(s => s.FlagUrl).HasMaxLength(500);
            entity.Property(s => s.Confederacao).HasMaxLength(20);
            entity.Property(s => s.Tecnico).HasMaxLength(100);
            entity.HasMany(s => s.Jogadores)
                  .WithOne(j => j.Selecao)
                  .HasForeignKey(j => j.SelecaoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Jogador>(entity =>
        {
            entity.HasKey(j => j.Id);
            entity.Property(j => j.Nome).IsRequired().HasMaxLength(100);
            entity.Property(j => j.Posicao).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<EstadioSede>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Cidade).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Pais).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Jogo>(entity =>
        {
            entity.HasKey(j => j.Id);
            entity.Property(j => j.Estadio).HasMaxLength(200);
            entity.Property(j => j.Cidade).HasMaxLength(100);
            entity.Property(j => j.Fase).HasMaxLength(50);
            // Duas FKs para Selecao — NoAction para evitar ciclos de cascade
            entity.HasOne(j => j.SelecaoMandante)
                  .WithMany(s => s.JogosMandante)
                  .HasForeignKey(j => j.SelecaoMandanteId)
                  .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(j => j.SelecaoVisitante)
                  .WithMany(s => s.JogosVisitante)
                  .HasForeignKey(j => j.SelecaoVisitanteId)
                  .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(j => j.EstadioSede)
                  .WithMany(e => e.Jogos)
                  .HasForeignKey(j => j.EstadioSedeId)
                  .OnDelete(DeleteBehavior.SetNull);
            // FKs auto-referenciadas para bracket eliminatório — WithMany() sem argumento
            entity.HasOne(j => j.JogoOrigemMandante)
                  .WithMany()
                  .HasForeignKey(j => j.JogoOrigemMandanteId)
                  .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(j => j.JogoOrigemVisitante)
                  .WithMany()
                  .HasForeignKey(j => j.JogoOrigemVisitanteId)
                  .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(j => j.Vencedor)
                  .WithMany()
                  .HasForeignKey(j => j.VencedorId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RankingFifa>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Pontuacao).HasPrecision(8, 2);
            entity.HasOne(r => r.Selecao)
                  .WithOne(s => s.RankingFifa)
                  .HasForeignKey<RankingFifa>(r => r.SelecaoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Simulacao>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Nome).HasMaxLength(200);
            entity.HasMany(s => s.SimulacaoJogos)
                  .WithOne(sj => sj.Simulacao)
                  .HasForeignKey(sj => sj.SimulacaoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SimulacaoJogo>(entity =>
        {
            entity.HasKey(sj => sj.Id);
            entity.HasOne(sj => sj.Jogo)
                  .WithMany(j => j.SimulacaoJogos)
                  .HasForeignKey(sj => sj.JogoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
