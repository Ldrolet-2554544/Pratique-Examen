using MentorMatch.Data;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MentorMatch
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            InitialiserDonnees();
            _window = new MainWindow();
            _window.Activate();
        }

        private void InitialiserDonnees()
        {
            // La base de données doit d'abord être créée dans la console du Gestionnaire de package :
            //      Add-Migration <NomMigration>  puis  Update-Database
            // L'application n'applique pas les migrations : elle ajoute seulement les données initiales.

            // using --> Libère automatiquement les ressources quand la variable sort du scope (fin de méthode/bloc).
            //      Sans using : fermer manuellement après l'utilisation du contexte : context.Dispose();
            using MentorMatchDbContext context = new MentorMatchDbContext();

            DataSeeder seeder = new DataSeeder(context);
            seeder.Seed();
        }
    }
}
