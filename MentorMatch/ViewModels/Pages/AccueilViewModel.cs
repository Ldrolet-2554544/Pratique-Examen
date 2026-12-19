using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MentorMatch.ViewModels.Pages
{
    /// <summary>
    /// ViewModel pour la page d'accueil (tableau de bord)
    /// </summary>
    public class AccueilViewModel : BaseViewModel
    {
        private readonly IMentorDataProvider _mentorProvider;
        private readonly IDemandeDataProvider _demandeProvider;


        public ObservableCollection<DemandeViewModel> Demandes { get; }

        private int _nombreTotalMentors;
        public int NombreTotalMentors
        {
            get => _nombreTotalMentors;
            set
            {
                if (_nombreTotalMentors != value)
                {
                    _nombreTotalMentors = value;
                    RaisePropertyChanged();
                }
            }
        }

        private int _nombreDemandesEnCours;
        public int NombreDemandesEnCours
        {
            get => _nombreDemandesEnCours;
            set
            {
                if (_nombreDemandesEnCours != value)
                {
                    _nombreDemandesEnCours = value;
                    RaisePropertyChanged();
                }
            }
        }

        private int _nombreDemandesEnAttente;
        public int NombreDemandesEnAttente
        {
            get => _nombreDemandesEnAttente;
            set
            {
                if (_nombreDemandesEnAttente != value)
                {
                    _nombreDemandesEnAttente = value;
                    RaisePropertyChanged();
                }
            }
        }

        public AccueilViewModel(IMentorDataProvider mentorProvider, IDemandeDataProvider demandeProvider)
        {
            _mentorProvider = mentorProvider;
            _demandeProvider = demandeProvider;

            Demandes = new ObservableCollection<DemandeViewModel>();
        }

        public void ChargerDonnees()
        {
            ChargerDemandes();
            CalculerStatistiques();
        }

        private void ChargerDemandes()
        {
            Demandes.Clear();
            List<DemandeMentorat> demandesData = _demandeProvider.GetToutesDemandesAvecMentors();

            foreach (DemandeMentorat demande in demandesData)
            {
                Demandes.Add(new DemandeViewModel(demande));
            }
        }

        private void CalculerStatistiques()
        {
            NombreTotalMentors = _mentorProvider.GetNombreTotalMentors();
            NombreDemandesEnCours = _demandeProvider.GetNombreDemandesEnCours();
            NombreDemandesEnAttente = _demandeProvider.GetNombreDemandesEnAttente();
        }
    }
}
