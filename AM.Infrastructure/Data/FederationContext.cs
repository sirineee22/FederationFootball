using AM.ApplicationCore.Domain;
using Microsoft.EntityFrameworkCore;

namespace AM.Infrastructure.Data
{
    public class FederationContext : DbContext
    {
        public DbSet<Membre> Membres { get; set; }
        public DbSet<Joueur> Joueurs { get; set; }
        public DbSet<Entraineur> Entraineurs { get; set; }
        public DbSet<Equipe> Equipes { get; set; }
        public DbSet<Trophee> Trophees { get; set; }
        public DbSet<Contrat> Contrats { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;Initial Catalog=FederationFootballDB;Integrated Security=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure inheritance for Membre
            modelBuilder.Entity<Membre>()
                .HasKey(m => m.MembreId);

            modelBuilder.Entity<Joueur>()
                .HasBaseType<Membre>();

            modelBuilder.Entity<Entraineur>()
                .HasBaseType<Membre>();

            // Configure relationships
            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Joueur)
                .WithMany(j => j.Contrats)
                .HasForeignKey(c => c.JoueurId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Equipe)
                .WithMany(e => e.Contrats)
                .HasForeignKey(c => c.EquipeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Equipe>()
                .HasOne(e => e.Entraineur)
                .WithMany(en => en.Equipes)
                .HasForeignKey(e => e.EntraineurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Trophee>()
                .HasOne(t => t.Joueur)
                .WithMany(j => j.Trophees)
                .HasForeignKey(t => t.JoueurId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Trophee>()
                .HasOne(t => t.Equipe)
                .WithMany(e => e.Trophees)
                .HasForeignKey(t => t.EquipeId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

