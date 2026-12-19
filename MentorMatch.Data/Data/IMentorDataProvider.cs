using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;

namespace MentorMatch.Data.Data
{
    /// <summary>
    /// Fournisseur de données pour les étudiants mentors
    /// </summary>
    public interface IMentorDataProvider
    {
        /// <summary>
        /// Récupère tous les mentors avec leurs demandes, par ordre croissant des prénoms
        /// </summary>
        List<EtudiantMentor> GetTousMentorsAvecDemandes();

        /// <summary>
        /// Retourne le nombre total de mentors
        /// </summary>
        int GetNombreTotalMentors();

        /// <summary>
        /// Récupère les mentors qui peuvent être assignés à une demande du domaine donné.
        /// Un mentor est disponible si :
        ///   - sa compétence principale correspond au domaine de la demande;
        ///   - il a moins de 2 demandes actives. Une demande est active si sa date de fin
        ///     n'est pas encore dépassée (aujourd'hui inclus).
        /// Les demandes de chaque mentor doivent être chargées avec le mentor, puisque l'affichage
        /// de sa disponibilité (ex. : Disponible (1/2)) en a besoin.
        /// </summary>
        /// <param name="domaine">Le domaine de compétence de la demande</param>
        /// <returns>La liste des mentors disponibles, vide si aucun mentor n'est disponible</returns>
        List<EtudiantMentor> GetMentorsDisponiblesPourDomaine(DomaineCompetence domaine);
    }
}
