using MentorMatch.Data.Models.TypesEnum;

namespace MentorMatch.Data.Models
{
    public class DemandeMentorat
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }

        /// <summary>
        /// Le numéro de l'étudiant demandeur (aucune relation avec une autre classe)
        /// </summary>
        public string NumeroEtudiant { get; set; }

        public DomaineCompetence Domaine { get; set; }

        public DateOnly DateFin { get; set; }

        public int? EtudiantMentorId { get; set; }
        public EtudiantMentor? EtudiantMentor { get; set; }

        public DemandeMentorat(string titre = "", string description = "", string numeroEtudiant = "",
            DomaineCompetence domaine = DomaineCompetence.LogiqueProg, DateOnly dateFin = new DateOnly())
        {
            Titre = titre;
            Description = description;
            NumeroEtudiant = numeroEtudiant;
            Domaine = domaine;

            if (dateFin > DateOnly.MinValue)
            {
                DateFin = dateFin;
            }
            else
            {
                // Par défaut : une semaine à partir d'aujourd'hui
                DateFin = DateOnly.FromDateTime(DateTime.Now.AddDays(7));
            }
        }

        private DemandeMentorat() { }

    }
}
