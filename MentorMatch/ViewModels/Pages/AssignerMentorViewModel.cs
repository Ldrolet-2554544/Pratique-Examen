using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MentorMatch.ViewModels.Pages
{
    public class AssignerMentorViewModel : BaseViewModel
    {
        private readonly IDemandeDataProvider _demandeDataProvider;
        private readonly IMentorDataProvider _mentorDataProvider;

        public ObservableCollection<ViewModels.MentorViewModel> MentorsDisponibles { get; } = new ObservableCollection<ViewModels.MentorViewModel>();

        private DemandeViewModel? _demande;

        /// <summary>
        /// La demande à laquelle on veut assigner un mentor
        /// </summary>
        public DemandeViewModel? Demande
        {
            get { return _demande; }
            set
            {
                if (_demande != value)
                {
                    _demande = value;
                    RaisePropertyChanged();
                }
            }
        }

        private ViewModels.MentorViewModel? _mentorSelectionne;
        public ViewModels.MentorViewModel? MentorSelectionne
        {
            get { return _mentorSelectionne; }
            set
            {
                if (_mentorSelectionne != value)
                {
                    _mentorSelectionne = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(PeutAssigner));
                }
            }
        }

        public bool PeutAssigner => MentorSelectionne != null;

        public bool AucunMentorDisponible => MentorsDisponibles.Count == 0;

        public AssignerMentorViewModel(IDemandeDataProvider demandeDataProvider, IMentorDataProvider mentorDataProvider)
        {
            _demandeDataProvider = demandeDataProvider;
            _mentorDataProvider = mentorDataProvider;
        }

        /// <summary>
        /// Charge les mentors qui peuvent être assignés à la demande :
        /// même compétence que le domaine de la demande et moins de 2 demandes actives.
        /// </summary>
        /// <param name="demande">La demande à laquelle on veut assigner un mentor</param>
        public void ChargerDonnees(DemandeViewModel demande)
        {
            Demande = demande;

            MentorsDisponibles.Clear();
            List<EtudiantMentor> mentors = _mentorDataProvider.GetMentorsDisponiblesPourDomaine(demande.Domaine);

            foreach (EtudiantMentor mentor in mentors)
            {
                MentorsDisponibles.Add(new ViewModels.MentorViewModel(mentor));
            }

            MentorSelectionne = null;
            RaisePropertyChanged(nameof(AucunMentorDisponible));
        }

        /// <summary>
        /// Assigne le mentor sélectionné à la demande
        /// </summary>
        /// <returns>Vrai si le mentor a été assigné, faux si aucun mentor n'est sélectionné</returns>
        public bool AssignerMentor()
        {
            if (Demande == null || MentorSelectionne == null)
            {
                return false;
            }

            _demandeDataProvider.AssignerMentor(Demande.Id, MentorSelectionne.Id);
            return true;
        }
    }
}
