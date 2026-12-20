using MentorMatch.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Data.Data
{
    public class DemandeDataProvider : IDemandeDataProvider
    {
        private readonly MentorMatchDbContext _context;

        public DemandeDataProvider(MentorMatchDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retourne la liste des demandes avec leur mentor,
        /// de la date de fin la plus proche à la plus éloignée.
        /// </summary>
        public List<DemandeMentorat> GetToutesDemandesAvecMentors()
        {
            return _context.DemandesMentorat
                .Include(d => d.EtudiantMentor)
                .OrderBy(d => d.DateFin)
                .ToList();
        }

        public DemandeMentorat? GetDemandeParId(int id)
        {
            return _context.DemandesMentorat
                .Include(d => d.EtudiantMentor)
                .FirstOrDefault(d => d.Id == id);
        }

        public void AjouterDemande(DemandeMentorat demande)
        {
            _context.DemandesMentorat.Add(demande);
        }

        /// <summary>
        /// Modifie une demande. Si la demande n'existe pas ou si elle est assignée à un mentor, on ne fait rien.
        /// </summary>
        /// <param name="demande">La demande contenant les nouvelles valeurs (et l'identifiant de la demande à modifier)</param>
        public void ModifierDemande(DemandeMentorat demande)
        {
            if (demande.EtudiantMentor != null)
            {
                return;
            }
            else
            {
                DemandeMentorat? demandeExistante = _context.DemandesMentorat.Find(demande.Id);
                if (demandeExistante != null)
                {
                    demandeExistante.Titre = demande.Titre;
                    demandeExistante.Description = demande.Description;
                    demandeExistante.NumeroEtudiant = demande.NumeroEtudiant;
                    demandeExistante.Domaine = demande.Domaine;
                    demandeExistante.DateFin = demande.DateFin;
                    _context.SaveChanges();
                }
            }
        }

        public void SupprimerDemande(int id)
        {
            DemandeMentorat? demande = _context.DemandesMentorat.Find(id);
            if (demande != null)
            {
                _context.DemandesMentorat.Remove(demande);
                _context.SaveChanges();
            }
        }

        public void AssignerMentor(int demandeId, int mentorId)
        {
            DemandeMentorat? demande = _context.DemandesMentorat.Find(demandeId);

            if (demande != null)
            {
                // Lier avec l'identifiant : le mentor existe déjà dans la base de données
                demande.EtudiantMentorId = mentorId;
                _context.SaveChanges();
            }
        }
        /// <summary>
        /// Permet de retirer le mentor d'une demande. Si la demande n'existe pas, on ne fait rien.
        /// </summary>
        /// <param name="demandeId">C'est le id de la demande qu'il faut supprimer</param>
        public void RetirerMentor(int demandeId)
        {
            _context.DemandesMentorat
                .Where(d => d.Id == demandeId).FirstOrDefault()?.EtudiantMentorId = null;
            _context.SaveChanges();
        }

        public int GetNombreDemandesEnCours()
        {
            DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);

            return _context.DemandesMentorat
                .Count(d => aujourdhui <= d.DateFin && d.EtudiantMentorId != null);
        }

        public int GetNombreDemandesEnAttente()
        {
            DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);

            // TODO: Retirer return 0; et compléter
            return _context.DemandesMentorat.Count(d => d.DateFin >= aujourdhui && d.EtudiantMentorId == null);
        }
    }
}
