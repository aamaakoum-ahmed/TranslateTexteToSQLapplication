using Microsoft.EntityFrameworkCore;
using TranslateToSql.Api.Translate.Models;

namespace TranslateToSql.Api.Translate.Data;

public class PropositionsDbContext : DbContext
{
    public PropositionsDbContext(DbContextOptions<PropositionsDbContext> options) : base(options) { }

    public DbSet<Proposition> Propositions => Set<Proposition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Proposition>().ToTable("BD_propositions");
        modelBuilder.Entity<Proposition>().HasKey(p => p.Id);
        modelBuilder.Entity<Proposition>().Property(p => p.Id).HasColumnName("id").HasMaxLength(36);
        modelBuilder.Entity<Proposition>().Property(p => p.Question).HasColumnName("question");
        modelBuilder.Entity<Proposition>().Property(p => p.ProposalText).HasColumnName("proposal_text");
        modelBuilder.Entity<Proposition>().Property(p => p.SqlGenerated).HasColumnName("sql_generated");
        modelBuilder.Entity<Proposition>().Property(p => p.Intent).HasColumnName("intent").HasMaxLength(20);
        modelBuilder.Entity<Proposition>().Property(p => p.Statut).HasColumnName("statut").HasMaxLength(20);
        modelBuilder.Entity<Proposition>().Property(p => p.DateCreation).HasColumnName("date_creation");
        modelBuilder.Entity<Proposition>().Property(p => p.DateExpiration).HasColumnName("date_expiration");
        modelBuilder.Entity<Proposition>().Property(p => p.DateDecision).HasColumnName("date_decision");
    }
}