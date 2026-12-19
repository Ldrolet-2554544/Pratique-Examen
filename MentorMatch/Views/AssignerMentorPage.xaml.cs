using MentorMatch.Data;
using MentorMatch.Data.Data;
using MentorMatch.ViewModels;
using MentorMatch.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MentorMatch.Views
{
    public sealed partial class AssignerMentorPage : Page
    {
        private readonly MentorMatchDbContext _context;

        public AssignerMentorViewModel ViewModel { get; }

        public AssignerMentorPage()
        {
            _context = new MentorMatchDbContext();
            ViewModel = new AssignerMentorViewModel(new DemandeDataProvider(_context), new MentorDataProvider(_context));

            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // La demande sélectionnée dans la page de gestion des demandes
            if (e.Parameter is DemandeViewModel demande)
            {
                ViewModel.ChargerDonnees(demande);
            }
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }

        private void btnAssigner_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.AssignerMentor())
            {
                // Retour à la page de gestion des demandes, qui recharge les demandes
                Frame.GoBack();
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
