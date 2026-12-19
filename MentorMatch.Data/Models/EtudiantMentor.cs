using MentorMatch.Data.Models.TypesEnum;

namespace MentorMatch.Data.Models
{
    public class EtudiantMentor
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public int Session { get; set; }
        public TypeSpecialite Specialite { get; set; }

        public DomaineCompetence CompetencePrincipale { get; set; }

        public List<DemandeMentorat> Demandes { get; set; } = new List<DemandeMentorat>();

    }
}
