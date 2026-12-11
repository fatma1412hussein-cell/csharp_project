using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using KTSMS.App.Data;
using KTSMS.App.Data.Repositories;
using KTSMS.App.Interfaces;
using KTSMS.App.Services;
using KTSMS.App.Views;

namespace KTSMS.App
{
    /// <summary>
    /// Application entry point. It sets the British English culture, installs a last-resort error
    /// handler and wires the three layers together before showing the main window.
    /// </summary>
    public partial class App : Application
    {
        //=========================================================
        // APP METHODS
        //=========================================================
        /// <summary>
        /// Runs when the application starts.
        /// </summary>
        /// <param name="e">The start-up arguments.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Dates are shown as dd/MM/yyyy and messages use British conventions
            CultureInfo britishCulture = new CultureInfo("en-GB");
            CultureInfo.DefaultThreadCurrentCulture = britishCulture;
            CultureInfo.DefaultThreadCurrentUICulture = britishCulture;
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(britishCulture.IetfLanguageTag)));

            // If an error is ever missed by a screen, show a friendly message instead of crashing
            this.DispatcherUnhandledException += this.App_DispatcherUnhandledException;

            // Create the data access objects and pass them to the services
            DbConnectionFactory connectionFactory = new DbConnectionFactory();
            ISaccoRepository saccoRepository = new SqlServerSaccoRepository(connectionFactory);
            IVehicleRepository vehicleRepository = new SqlServerVehicleRepository(connectionFactory);
            ICrewRepository crewRepository = new SqlServerCrewRepository(connectionFactory);
            IDashboardRepository dashboardRepository = new SqlServerDashboardRepository(connectionFactory);

            MainWindow mainWindow = new MainWindow(
                new DashboardService(dashboardRepository),
                new SaccoService(saccoRepository),
                new VehicleService(vehicleRepository, saccoRepository),
                new CrewService(crewRepository, saccoRepository, vehicleRepository));

            this.MainWindow = mainWindow;
            mainWindow.Show();
        }

        /// <summary>
        /// Last-resort handler for any exception that a screen did not catch. The technical details go to
        /// the Debug output only; the user sees a friendly message and the application keeps running.
        /// </summary>
        /// <param name="sender">The dispatcher that raised the event.</param>
        /// <param name="e">Details of the unhandled exception.</param>
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Debug.WriteLine($"[KTSMS] Unhandled exception: {e.Exception}");
            MessageBox.Show(
                "The system could not complete the request. Please try again or contact the administrator.",
                "KTSMS", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
