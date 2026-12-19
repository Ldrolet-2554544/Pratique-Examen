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
    public sealed partial class AccueilPage : Page
    {
        private readonly MentorMatchDbContext _context;

        public AccueilViewModel ViewModel { get; }

        public AccueilPage()
        {
            _context = new MentorMatchDbContext();
            ViewModel = new AccueilViewModel(new MentorDataProvider(_context), new DemandeDataProvider(_context));


            InitializeComponent();
        }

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

        private void btnAfficherMentors_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Naviguer vers la page d'affichage des mentors
            Frame.Navigate(typeof(AssignerMentorPage));
        }

        private void btnGererDemandes_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Naviguer vers la page de gestion des demandes
            Frame.Navigate(typeof(GestionDemandesPage));
        }
    }
}
