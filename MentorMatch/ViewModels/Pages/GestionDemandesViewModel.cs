using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MentorMatch.ViewModels.Pages
{
    public class GestionDemandesViewModel : BaseViewModel
    {
        private readonly IDemandeDataProvider _demandeDataProvider;

        public ObservableCollection<DemandeViewModel> Demandes { get; } = new ObservableCollection<DemandeViewModel>();

        private DemandeViewModel? _demandeSelectionnee;

        public DemandeViewModel? DemandeSelectionnee
        {
            get => _demandeSelectionnee;
            set
            {
                if (_demandeSelectionnee != value)
                {
                    _demandeSelectionnee = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(EstDemandeSelectionnee));
                    RaisePropertyChanged(nameof(PeutModifier));
                    RaisePropertyChanged(nameof(PeutAssignerMentor));
                    RaisePropertyChanged(nameof(PeutRetirerMentor));
                    RaisePropertyChanged(nameof(PeutGererMentor));
                    RaisePropertyChanged(nameof(TexteBoutonMentor));
                }
            }
        }

        // Propriétés calculées pour activer ou désactiver les boutons

        public bool EstDemandeSelectionnee => DemandeSelectionnee != null;

        /// <summary>
        /// Une demande assignée à un mentor ne peut pas être modifiée
        /// </summary>
        public bool PeutModifier => DemandeSelectionnee != null && !DemandeSelectionnee.EstAssignee;

        public bool PeutAssignerMentor => DemandeSelectionnee != null && DemandeSelectionnee.EstActive && !DemandeSelectionnee.EstAssignee;

        public bool PeutRetirerMentor => DemandeSelectionnee != null && DemandeSelectionnee.EstActive && DemandeSelectionnee.EstAssignee;

        public bool PeutGererMentor => PeutAssignerMentor || PeutRetirerMentor;

        public string TexteBoutonMentor
        {
            get
            {
                if (PeutRetirerMentor)
                {
                    return "Retirer le mentor";
                }
                else
                {
                    return "Assigner un mentor";
                }
            }
        }

        public GestionDemandesViewModel(IDemandeDataProvider demandeDataProvider)
        {
            _demandeDataProvider = demandeDataProvider;
        }

        public void ChargerDonnees()
        {
            Demandes.Clear();
            List<DemandeMentorat> demandes = _demandeDataProvider.GetToutesDemandesAvecMentors();

            foreach (DemandeMentorat demande in demandes)
            {
                Demandes.Add(new DemandeViewModel(demande));
            }

            DemandeSelectionnee = null;
        }

        public void SupprimerDemande()
        {
            if (DemandeSelectionnee == null)
            {
                return;
            }

            _demandeDataProvider.SupprimerDemande(DemandeSelectionnee.Id);
            ChargerDonnees();
        }

        public void RetirerMentor()
        {
            if (DemandeSelectionnee == null)
            {
                return;
            }

            _demandeDataProvider.RetirerMentor(DemandeSelectionnee.Id);
            ChargerDonnees();
        }
    }
}
