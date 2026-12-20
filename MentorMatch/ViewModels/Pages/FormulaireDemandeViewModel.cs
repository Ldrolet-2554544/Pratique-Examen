using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MentorMatch.ViewModels.Pages
{
    public class FormulaireDemandeViewModel : BaseViewModel
    {
        private readonly IDemandeDataProvider _demandeDataProvider;

        // Valeurs de l'enum pour le ComboBox
        public List<DomaineCompetence> DomaineOptions { get; } =
            Enum.GetValues(typeof(DomaineCompetence)).Cast<DomaineCompetence>().ToList();

        private DemandeViewModel _demandeEdit;

        /// <summary>
        /// La demande affichée dans le formulaire.
        /// En modification, c'est une copie : si l'utilisateur annule, la demande affichée dans la liste n'est pas modifiée.
        /// </summary>
        public DemandeViewModel DemandeEdit
        {
            get { return _demandeEdit; }
            set
            {
                if (_demandeEdit != value)
                {
                    _demandeEdit = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TitrePage));
                }
            }
        }

        // Un Id à 0 signifie une nouvelle demande, sinon c'est une modification
        public string TitrePage
        {
            get
            {
                if (DemandeEdit.Id == 0)
                {
                    return "Ajouter une demande";
                }
                else
                {
                    return "Modifier une demande";
                }
            }
        }

        // Ajout : formulaire vide
        public FormulaireDemandeViewModel(IDemandeDataProvider demandeDataProvider)
        {
            _demandeDataProvider = demandeDataProvider;
            _demandeEdit = new DemandeViewModel(new DemandeMentorat());
        }
        /// <summary>
        /// Enregistre la demande. Si c'est une nouvelle demande, elle est ajoutée à la base de données. Sinon, la demande existante est modifiée.
        /// </summary>
        /// <returns> Vrai si l'enregistrement a réussi, faux sinon</returns>
        public bool Enregistrer()
        {
            DemandeViewModel demande = DemandeEdit;

            if (!demande.ValiderTout())
            {
                return false;
            }

            if (DemandeEdit.Id == 0)
            {
                _demandeDataProvider.AjouterDemande(new DemandeMentorat(demande.Titre, demande.Description,
                    demande.NumeroEtudiant, demande.Domaine, demande.DateFin));

            }
            else
            {

                _demandeDataProvider.ModifierDemande(new DemandeMentorat(demande.Titre, demande.Description,
                    demande.NumeroEtudiant, demande.Domaine, demande.DateFin)
                {
                    Id = demande.Id
                });
            }

            return true;
        }
    }
}
