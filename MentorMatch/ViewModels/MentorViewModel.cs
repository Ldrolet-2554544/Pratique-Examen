using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System;
using System.Linq;

namespace MentorMatch.ViewModels
{
    public class MentorViewModel : BaseViewModel
    {
        private readonly EtudiantMentor _mentor;

        public MentorViewModel(EtudiantMentor mentor)
        {
            _mentor = mentor;
        }

        public int Id => _mentor.Id;

        public string Nom
        {
            get => _mentor.Nom;
            set
            {
                if (_mentor.Nom != value)
                {
                    _mentor.Nom = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(NomComplet));
                }
            }
        }

        public string Prenom
        {
            get => _mentor.Prenom;
            set
            {
                if (_mentor.Prenom != value)
                {
                    _mentor.Prenom = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(NomComplet));
                }
            }
        }

        public DomaineCompetence CompetencePrincipale
        {
            get => _mentor.CompetencePrincipale;
            set
            {
                if (_mentor.CompetencePrincipale != value)
                {
                    _mentor.CompetencePrincipale = value;
                    RaisePropertyChanged();
                }
            }
        }

        public int Session
        {
            get => _mentor.Session;
            set
            {
                if (_mentor.Session != value)
                {
                    _mentor.Session = value;
                    RaisePropertyChanged();
                }
            }
        }

        public TypeSpecialite Specialite
        {
            get => _mentor.Specialite;
            set
            {
                if (_mentor.Specialite != value)
                {
                    _mentor.Specialite = value;
                    RaisePropertyChanged();
                }
            }
        }

        // Propriétés calculées (affichage seulement, elles ne sont pas dans la base de données)

        public string NomComplet => $"{_mentor.Prenom} {_mentor.Nom}";

        // Navigation : remplie seulement avec Include(m => m.Demandes)
        public int NombreDemandesActives
        {
            get
            {
                DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);

                return _mentor.Demandes.Count(d => aujourdhui <= d.DateFin);
            }
        }

        // TODO: Créer la propriété calculée Courriel (format : prenom.nom@cegepoutaouais.qc.ca)

        public string StatutDisponibilite
        {
            get
            {
                // TODO: Selon NombreDemandesActives
                //  0 => Afficher Disponible (0/2)
                //  1 => Afficher Disponible (1/2)
                //  2 ou plus => Afficher Complet (2/2)
                return "";
            }
        }
    }
}
