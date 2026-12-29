using System;
using Microsoft.EntityFrameworkCore;
using TranslateToSql.Api.AuthentificationDeBase.Models;

namespace TranslateToSql.Api.AuthentificationDeBase.Data;

public class LogDbContext : DbContext
{
    public LogDbContext(DbContextOptions<LogDbContext> options) : base(options) { }

    public DbSet<LogConnexion> LogsConnexion => Set<LogConnexion>();
    public DbSet<LogTentativeEchouee> LogsTentativesEchouees => Set<LogTentativeEchouee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LogConnexion>().ToTable("BD_LogConnexion");
        modelBuilder.Entity<LogConnexion>().Property(e => e.DateConnexion).HasColumnName("date_connexion");
        modelBuilder.Entity<LogConnexion>().Property(e => e.NbConnexion24h).HasColumnName("nb_connexion_24h");
        modelBuilder.Entity<LogConnexion>().Property(e => e.IpSource).HasColumnName("ip_source");
        modelBuilder.Entity<LogConnexion>().Property(e => e.UserAgent).HasColumnName("user_agent");

        modelBuilder.Entity<LogTentativeEchouee>().ToTable("BD_LogTentativesEchouees");
        modelBuilder.Entity<LogTentativeEchouee>().Property(e => e.EmailSaisi).HasColumnName("email_saisi");
        modelBuilder.Entity<LogTentativeEchouee>().Property(e => e.DateTentative).HasColumnName("date_tentative");
        modelBuilder.Entity<LogTentativeEchouee>().Property(e => e.IpSource).HasColumnName("ip_source");
        modelBuilder.Entity<LogTentativeEchouee>().Property(e => e.UserAgent).HasColumnName("user_agent");
    }
}
