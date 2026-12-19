using MentorMatch.Data.Models;

namespace MentorMatch.Data.Data
{
    /// <summary>
    /// Fournisseur de données pour les demandes de mentorat
    /// </summary>
    public interface IDemandeDataProvider
    {
        // Dans une interface, les membres sont publics par défaut.
        //  La convention est de ne pas écrire de modificateur d'accès (public, private ou protected)

        /// <summary>
        /// Récupère toutes les demandes avec leurs mentors
        /// </summary>
        List<DemandeMentorat> GetToutesDemandesAvecMentors();

        /// <summary>
        /// Récupère une demande par son identifiant (incluant le mentor)
        /// </summary>
        DemandeMentorat? GetDemandeParId(int id);

        /// <summary>
        /// Ajoute une nouvelle demande
        /// </summary>
        void AjouterDemande(DemandeMentorat demande);

        /// <summary>
        /// Modifie une demande (seulement si elle n'est pas assignée à un mentor)
        /// </summary>
        void ModifierDemande(DemandeMentorat demande);

        /// <summary>
        /// Supprime une demande
        /// </summary>
        void SupprimerDemande(int id);

        /// <summary>
        /// Assigne un mentor à une demande
        /// </summary>
        void AssignerMentor(int demandeId, int mentorId);

        /// <summary>
        /// Retire le mentor d'une demande
        /// </summary>
        void RetirerMentor(int demandeId);

        /// <summary>
        /// Compte le nombre de demandes en cours (actives avec mentor)
        /// </summary>
        int GetNombreDemandesEnCours();

        /// <summary>
        /// Compte le nombre de demandes en attente (actives sans mentor)
        /// </summary>
        int GetNombreDemandesEnAttente();
    }
}
