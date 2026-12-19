using MentorMatch.Data;
using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.ViewModels;
using MentorMatch.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MentorMatch.Views
{
    public sealed partial class FormulaireDemandePage : Page
    {
        private readonly MentorMatchDbContext _context;

        public FormulaireDemandeViewModel ViewModel { get; }

        public FormulaireDemandePage()
        {
            _context = new MentorMatchDbContext();
            ViewModel = new FormulaireDemandeViewModel(new DemandeDataProvider(_context));

            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is DemandeViewModel demandeAModifier)
            {
                // On travaille sur une copie : si l'utilisateur annule,
                // la demande affichée dans la liste n'est pas modifiée.
                DemandeMentorat copie = new DemandeMentorat(demandeAModifier.Titre, demandeAModifier.Description,
                    demandeAModifier.NumeroEtudiant, demandeAModifier.Domaine, demandeAModifier.DateFin)
                {
                    Id = demandeAModifier.Id
                };

                ViewModel.DemandeEdit = new DemandeViewModel(copie);
            }

            // Le CalendarDatePicker utilise un DateTimeOffset : on l'initialise ici plutôt qu'avec une liaison
            calendarDateFin.Date = new DateTimeOffset(ViewModel.DemandeEdit.DateFin.ToDateTime(TimeOnly.MinValue));
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void calendarDateFin_DateChanged(CalendarDatePicker sender, CalendarDatePickerDateChangedEventArgs args)
        {
            if (args.NewDate != null)
            {
                ViewModel.DemandeEdit.DateFin = DateOnly.FromDateTime(args.NewDate.Value.DateTime);
            }
        }

        private void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            // Les erreurs de validation sont affichées sous les champs : on reste sur la page si le formulaire est invalide
            if (ViewModel.Enregistrer())
            {
                Frame.GoBack();
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
