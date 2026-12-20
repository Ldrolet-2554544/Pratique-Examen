using MentorMatch.Data;
using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Tests.DataProvidersTests
{
    public class DemandeDataProviderTests
    {
        /// <summary>
        /// Permet de créer un DemandeDataProvider avec un contexte de
        /// base de données en mémoire pour les tests.
        /// </summary>
        /// <param name="context">Le contexte de base de données en mémoire.</param>
        /// <returns>Le fournisseur de données des demandes.</returns>
        private DemandeDataProvider CreerDataProvider(out MentorMatchDbContext context)
        {
            var options = new DbContextOptionsBuilder<MentorMatchDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            context = new MentorMatchDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            DemandeDataProvider demandeDataProvider = new DemandeDataProvider(context);

            return demandeDataProvider;
        }

        /// <summary>
        /// Crée un mentor valide pour les tests.
        /// </summary>
        private EtudiantMentor CreerMentor()
        {
            return new EtudiantMentor
            {
                Nom = "Tremblay",
                Prenom = "Sophie",
                Session = 5,
                Specialite = TypeSpecialite.Programmation,
                CompetencePrincipale = DomaineCompetence.AppWindows
            };
        }
        [Fact]
        public void AssignerMentor_AssigneLeMentorALaDemande()
        {
            // Arrange
            DemandeDataProvider dataProvider = CreerDataProvider(out MentorMatchDbContext context);
            EtudiantMentor mentor = CreerMentor();
            DemandeMentorat demande = new DemandeMentorat("Aide MVVM", "Je ne comprends pas les liaisons", "1234567",
                DomaineCompetence.AppWindows);
            context.EtudiantsMentors.Add(mentor);
            context.DemandesMentorat.Add(demande);
            context.SaveChanges();
            context.ChangeTracker.Clear();

            // Act
            dataProvider.AssignerMentor(demande.Id, mentor.Id);
            context.ChangeTracker.Clear();

            // Assert
            DemandeMentorat? demandeEnBase = context.DemandesMentorat.Find(demande.Id);
            Assert.NotNull(demandeEnBase);
            Assert.Equal(mentor.Id, demandeEnBase.EtudiantMentorId);

            context.Database.CloseConnection();
            context.Dispose();
        }

        [Fact]
        public void GetDemandeParId_RetourneLaDemandeExistante()
        {
            // Arrange
            DemandeDataProvider dataProvider = CreerDataProvider(out MentorMatchDbContext context);
            DateOnly dateFin = DateOnly.FromDateTime(DateTime.Now.AddDays(10));
            DemandeMentorat demande = new DemandeMentorat("Aide SQL", "Les jointures", "7654321",
                DomaineCompetence.BasesDeDonnees, dateFin);
            context.DemandesMentorat.Add(demande);
            context.SaveChanges();
            context.ChangeTracker.Clear();

            // Act
            DemandeMentorat? resultat = dataProvider.GetDemandeParId(demande.Id);

            // Assert
            Assert.NotNull(resultat);
            Assert.Equal(demande.Id, resultat.Id);
            Assert.Equal("Aide SQL", resultat.Titre);
            Assert.Equal("Les jointures", resultat.Description);
            Assert.Equal("7654321", resultat.NumeroEtudiant);
            Assert.Equal(DomaineCompetence.BasesDeDonnees, resultat.Domaine);
            Assert.Equal(dateFin, resultat.DateFin);

            context.Database.CloseConnection();
            context.Dispose();
        }

        [Fact]
        public void SupprimerDemande_SupprimeLaDemandeEtConserveLeMentor()
        {
            // Arrange
            DemandeDataProvider dataProvider = CreerDataProvider(out MentorMatchDbContext context);
            EtudiantMentor mentor = CreerMentor();
            DemandeMentorat demande = new DemandeMentorat("Aide MVVM", "Je ne comprends pas les liaisons", "1234567",
                DomaineCompetence.AppWindows);
            demande.EtudiantMentor = mentor;   // la demande est liée au mentor
            context.DemandesMentorat.Add(demande);
            context.SaveChanges();
            context.ChangeTracker.Clear();

            // Act
            dataProvider.SupprimerDemande(demande.Id);
            context.ChangeTracker.Clear();

            // Assert
            Assert.Empty(context.DemandesMentorat.ToList());
            EtudiantMentor mentorEnBase = Assert.Single(context.EtudiantsMentors.ToList());
            Assert.Equal("Sophie", mentorEnBase.Prenom);
            Assert.Equal("Tremblay", mentorEnBase.Nom);

            context.Database.CloseConnection();
            context.Dispose();
        }
    }
}