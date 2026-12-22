using Microsoft.EntityFrameworkCore;
using TranslateToSql.Api.AuthentificationDeBase.Models;

namespace TranslateToSql.Api.AuthentificationDeBase.Data;

public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

    public DbSet<BdAdmin> BdAdmins => Set<BdAdmin>();
    public DbSet<DbUtilisateur> DbUtilisateurs => Set<DbUtilisateur>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BdAdmin>().ToTable("BD_admins");
        modelBuilder.Entity<DbUtilisateur>().ToTable("db_utiisateurs");

        modelBuilder.Entity<BdAdmin>().Property(e => e.MotDePasseHash).HasColumnName("mot_de_passe_hash");
        modelBuilder.Entity<BdAdmin>().Property(e => e.DateCreation).HasColumnName("date_creation");
        modelBuilder.Entity<DbUtilisateur>().Property(e => e.MotDePasseHash).HasColumnName("mot_de_passe_hash");
        modelBuilder.Entity<DbUtilisateur>().Property(e => e.DateCreation).HasColumnName("date_creation");
    }
}