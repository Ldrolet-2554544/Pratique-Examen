using MentorMatch.Data;
using MentorMatch.Data.Data;
using MentorMatch.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MentorMatch.Views
{
    public sealed partial class GestionDemandesPage : Page
    {
        private readonly MentorMatchDbContext _context;

        public GestionDemandesViewModel ViewModel { get; }

        public GestionDemandesPage()
        {
            _context = new MentorMatchDbContext();
            ViewModel = new GestionDemandesViewModel(new DemandeDataProvider(_context));

            InitializeComponent();
        }

        // Appelée à chaque arrivée sur la page, y compris au retour du formulaire ou de l'assignation
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.ChargerDonnees();
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(FormulaireDemandePage));
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (!ViewModel.PeutModifier)
            {
                return;
            }

            Frame.Navigate(typeof(FormulaireDemandePage), ViewModel.DemandeSelectionnee);
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.DemandeSelectionnee is null)
            {
                return;
            }

            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer la demande",
                Content = $"Voulez-vous vraiment supprimer la demande « {ViewModel.DemandeSelectionnee.Titre} » ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                ViewModel.SupprimerDemande();
            }
        }

        private async void btnAssignerOuRetirerMentor_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.PeutAssignerMentor)
            {
                // L'assignation se fait dans une page séparée
                Frame.Navigate(typeof(AssignerMentorPage), ViewModel.DemandeSelectionnee);
            }
            else if (ViewModel.PeutRetirerMentor)
            {
                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Retirer le mentor",
                    Content = $"Voulez-vous vraiment retirer {ViewModel.DemandeSelectionnee!.NomCompletMentor} de la demande « {ViewModel.DemandeSelectionnee.Titre} » ?",
                    PrimaryButtonText = "Retirer",
                    CloseButtonText = "Annuler",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = this.XamlRoot
                };


                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat == ContentDialogResult.Primary)
                {
                    ViewModel.RetirerMentor();
                    ViewModel.ChargerDonnees();

                }
            }
        }
    }
}
