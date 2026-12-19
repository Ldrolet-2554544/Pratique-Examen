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

        // TODO : Écrire les trois tests demandés
        //  - AssignerMentor : vérifier qu'un mentor a bien été assigné à une demande
        //  - GetDemandeParId : vérifier qu'une demande existante est bien retournée
        //  - SupprimerDemande : vérifier que la demande est supprimée et que son mentor est conservé
    }
}
