using GestionCompte.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionCompte.Data
{
    public class GestionCompteDbContext : DbContext
    {
        public GestionCompteDbContext(DbContextOptions<GestionCompteDbContext> options)
            : base(options)
        {
        }

        public DbSet<Compte> Comptes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Compte>()
                .HasIndex(c => c.Numero)
                .IsUnique();

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Compte)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CompteId);
        }
    }
}
