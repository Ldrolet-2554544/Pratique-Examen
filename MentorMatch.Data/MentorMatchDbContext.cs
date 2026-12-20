using MentorMatch.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Data
{
    public class MentorMatchDbContext : DbContext
    {
        public MentorMatchDbContext(DbContextOptions<MentorMatchDbContext> options) : base(options)
        {
        }

        public MentorMatchDbContext() : base()
        {
        }

        public DbSet<EtudiantMentor> EtudiantsMentors { get; set; }
        public DbSet<DemandeMentorat> DemandesMentorat { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Chemin : C:\Users\<nom>\MentorMatch\mentormatch.db
                //      Le même fichier est utilisé par la console (Update-Database)
                //      et par l'application empaquetée.
                string dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "MentorMatch", "mentormatch.db");

                // Crée le dossier si nécessaire
                Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

                // Configure SQLite avec le chemin
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation 1:N EtudiantMentor – DemandeMentorat
            //      SetNull : supprimer un mentor met à null la clé étrangère (EtudiantMentorId)
            //      dans ses demandes. Les demandes restent dans la base de données.
            //      Possible uniquement car EtudiantMentorId est nullable (int?).
            modelBuilder.Entity<EtudiantMentor>()
                .HasMany(e => e.Demandes)
                .WithOne(d => d.EtudiantMentor)
                .HasForeignKey(d => d.EtudiantMentorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.DemandeMentorat)
                .WithMany(d => d.Evaluations)
                .HasForeignKey(e => e.DemandeMentoratId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
