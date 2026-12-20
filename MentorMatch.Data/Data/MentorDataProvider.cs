using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Data.Data
{
    public class MentorDataProvider : IMentorDataProvider
    {
        // Nombre maximal de demandes actives par mentor
        private const int MaxDemandesActives = 2;

        private readonly MentorMatchDbContext _context;

        public MentorDataProvider(MentorMatchDbContext context)
        {
            _context = context;
        }

        public List<EtudiantMentor> GetTousMentorsAvecDemandes()
        {
            return _context.EtudiantsMentors
                .Include(m => m.Demandes)
                .OrderBy(m => m.Prenom)
                .ToList();
        }

        public int GetNombreTotalMentors()
        {
            // TODO: Retirer return 0 et compléter (voir l'interface pour la description de la méthode)
            return _context.EtudiantsMentors.Count();
        }

        public List<EtudiantMentor> GetMentorsDisponiblesPourDomaine(DomaineCompetence domaine)
        {
            DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);

            // TODO: Retirer return new List<EtudiantMentor>(); et compléter selon la description de la méthode (voir l'interface)

            return _context.EtudiantsMentors
                .Where(m => m.CompetencePrincipale == domaine)
                .ToList();

        }
    }
}
