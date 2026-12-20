using MentorMatch.Data;
using MentorMatch.Data.Data;
using MentorMatch.ViewModels.Pages;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace MentorMatch.Views
{
    public sealed partial class MentorsPage : Page
    {
        private readonly MentorMatchDbContext _context;

        public MentorsViewModel ViewModel { get; }

        public MentorsPage()
        {
            _context = new MentorMatchDbContext();
            ViewModel = new MentorsViewModel(new MentorDataProvider(_context));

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
    }
}